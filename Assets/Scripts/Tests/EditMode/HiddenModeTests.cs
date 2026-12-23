using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class HiddenModeTests
    {
        // ------------------------------------------------------------------ helpers

        private static List<Cell> Palette()
        {
            return new List<Cell>
            {
                Cell.Empty,
                new Cell(CellType.Bumper, Orientation.UpRight),
                new Cell(CellType.Bumper, Orientation.DownRight),
                new Cell(CellType.Tunnel, Orientation.Horizontal),
                new Cell(CellType.Tunnel, Orientation.Vertical)
            };
        }

        // Entry (0,1) heading down. A '\' at (2,1) throws the laser right, so it leaves at (2,4).
        private static HiddenPuzzle OneBumper()
        {
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". \\ . . .",
                ". . . . .",
                ". . . . .");
            return new HiddenPuzzle(grid, new[] { new Pos(2, 1) }, Palette());
        }

        private static void GuessAll(HiddenRound round, params int[] paletteIndexes)
        {
            for (int i = 0; i < paletteIndexes.Length; i++)
            {
                Pos p = round.Puzzle.HiddenCells[i];
                int guard = 0;
                while (round.GuessAt(p) == null || round.Puzzle.IndexInPalette(round.GuessAt(p).Value) != paletteIndexes[i])
                {
                    Assert.IsTrue(round.CycleGuess(p));
                    Assert.Less(++guard, 20, "cycling should reach every palette entry");
                }
            }
        }

        // ------------------------------------------------------------------ the puzzle

        [Test]
        public void StartsAreTheNonCornerEdgeCells()
        {
            HiddenPuzzle puzzle = OneBumper();
            Assert.AreEqual(4 * 3, puzzle.Starts.Count);
            foreach (Pos p in puzzle.Starts)
            {
                Assert.IsTrue(puzzle.Truth.IsEdge(p));
                Assert.IsFalse(puzzle.Truth.IsCorner(p));
            }
            Assert.IsTrue(puzzle.IsStart(new Pos(0, 1)));
            Assert.IsFalse(puzzle.IsStart(new Pos(0, 0)));
            Assert.IsFalse(puzzle.IsStart(new Pos(2, 2)));
        }

        [Test]
        public void MovingTheStartMovesTheEntryAndNothingElse()
        {
            PuzzleGrid grid = OneBumper().Truth;
            PuzzleGrid moved = HiddenPuzzle.WithStart(grid, new Pos(4, 3));
            Assert.AreEqual(new Pos(4, 3), moved.Entry);
            Assert.AreEqual(Direction.Up, moved.EntryDirection);
            Assert.AreEqual(CellType.Empty, moved[0, 1].Type);
            Assert.AreEqual(CellType.Bumper, moved[2, 1].Type);
            Assert.AreSame(grid, HiddenPuzzle.WithStart(grid, grid.Entry));
        }

        [Test]
        public void ShootingFromAnotherCellRunsTheRealBoard()
        {
            HiddenPuzzle puzzle = OneBumper();
            Assert.AreEqual(new[] { new Pos(2, 4) }, new List<Pos>(puzzle.Shoot(new Pos(0, 1)).Exits));
            // From the left edge heading right, the '\' sends the laser down, out of the bottom.
            Assert.AreEqual(new[] { new Pos(4, 1) }, new List<Pos>(puzzle.Shoot(new Pos(2, 0)).Exits));
        }

        [Test]
        public void ParCoversEveryObjectThatCanBeSeen()
        {
            HiddenPuzzle puzzle = OneBumper();
            Assert.AreEqual(1, puzzle.HiddenObjectCount);
            Assert.AreEqual(1, puzzle.ObjectsThatMatter);
            Assert.AreEqual(2, puzzle.Par);
        }

        [Test]
        public void HiddenCellsMustBeInteriorAndUnique()
        {
            PuzzleGrid grid = OneBumper().Truth;
            Assert.Throws<System.ArgumentException>(() => new HiddenPuzzle(grid, new[] { new Pos(0, 2) }, Palette()));
            Assert.Throws<System.ArgumentException>(() => new HiddenPuzzle(grid, new[] { new Pos(2, 1), new Pos(2, 1) }, Palette()));
            Assert.Throws<System.ArgumentException>(() => new HiddenPuzzle(grid, new Pos[0], Palette()));
        }

        // ------------------------------------------------------------------ the round

        [Test]
        public void TestsAreLoggedWithTheirResult()
        {
            var round = new HiddenRound(OneBumper());
            Assert.AreEqual(new Pos(0, 1), round.Start);

            SimulationResult shot = round.Test(new Pos(2, 0));
            Assert.IsTrue(shot.IsValid);
            Assert.AreEqual(1, round.Tests.Count);
            Assert.AreEqual(new Pos(2, 0), round.Tests[0].Start);
            Assert.AreEqual(new Pos(4, 1), round.Tests[0].Exits[0]);
            Assert.AreEqual(new Pos(2, 0), round.Start);
        }

        [Test]
        public void CornersAndInteriorCellsCannotBeFiredFrom()
        {
            var round = new HiddenRound(OneBumper());
            Assert.IsFalse(round.CanTest(new Pos(0, 0)));
            Assert.IsFalse(round.CanTest(new Pos(2, 2)));
            Assert.Throws<System.ArgumentException>(() => round.Test(new Pos(0, 0)));
        }

        [Test]
        public void GuessesCycleFromNothingThroughThePalette()
        {
            var round = new HiddenRound(OneBumper());
            Pos p = new Pos(2, 1);
            Assert.IsNull(round.GuessAt(p));
            Assert.IsFalse(round.CanSubmit);

            Assert.IsTrue(round.CycleGuess(p));
            Assert.AreEqual(CellType.Empty, round.GuessAt(p).Value.Type);
            Assert.IsTrue(round.CanSubmit);

            for (int i = 1; i < round.Puzzle.Palette.Count; i++)
            {
                round.CycleGuess(p);
                Assert.AreEqual(round.Puzzle.Palette[i].Type, round.GuessAt(p).Value.Type);
            }
            round.CycleGuess(p); // wraps back to empty, never to "unset"
            Assert.AreEqual(CellType.Empty, round.GuessAt(p).Value.Type);

            Assert.IsFalse(round.CycleGuess(new Pos(1, 1)), "an uncovered cell cannot be guessed");
        }

        [Test]
        public void ClearingForgetsEveryGuess()
        {
            var round = new HiddenRound(OneBumper());
            round.CycleGuess(new Pos(2, 1));
            round.ClearGuesses();
            Assert.IsNull(round.GuessAt(new Pos(2, 1)));
            Assert.AreEqual(0, round.GuessedCount);
        }

        [Test]
        public void SubmittingNeedsEveryCellGuessed()
        {
            var round = new HiddenRound(OneBumper());
            Assert.Throws<System.InvalidOperationException>(() => round.Submit());
        }

        [Test]
        public void ARightGuessSolvesAndLocksTheRound()
        {
            var round = new HiddenRound(OneBumper());
            GuessAll(round, 2); // DownRight == '\'
            Assert.IsTrue(round.Submit());
            Assert.IsTrue(round.IsSolved);
            Assert.AreEqual(0, round.LastMismatches);
            Assert.AreEqual(1, round.Submissions);
            Assert.IsFalse(round.CanTest(new Pos(2, 0)));
            Assert.IsFalse(round.CycleGuess(new Pos(2, 1)));
        }

        [Test]
        public void AWrongGuessCountsTheStartsItGetsWrong()
        {
            var round = new HiddenRound(OneBumper());
            GuessAll(round, 0); // nothing there
            Assert.IsFalse(round.Submit());
            Assert.IsFalse(round.IsSolved);
            Assert.Greater(round.LastMismatches, 0);
            Assert.AreEqual(1, round.Submissions);

            GuessAll(round, 1); // '/' is wrong too
            Assert.IsFalse(round.Submit());
            GuessAll(round, 2);
            Assert.IsTrue(round.Submit());
            Assert.AreEqual(3, round.Submissions);
        }

        [Test]
        public void AGuessThatBehavesTheSameIsAccepted()
        {
            // Nothing is hidden under the cover, and nothing could ever be observed there, so guessing "nothing" is right.
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .");
            var puzzle = new HiddenPuzzle(grid, new[] { new Pos(2, 2) }, Palette());
            Assert.AreEqual(0, puzzle.ObjectsThatMatter);
            var round = new HiddenRound(puzzle);
            GuessAll(round, 0);
            Assert.IsTrue(round.Submit());
        }

        [Test]
        public void ViewGridShowsGuessesAndTheChosenStart()
        {
            var round = new HiddenRound(OneBumper());
            round.Test(new Pos(2, 0));
            round.CycleGuess(new Pos(2, 1)); // empty
            round.CycleGuess(new Pos(2, 1)); // '/'

            PuzzleGrid view = round.ViewGrid;
            Assert.AreEqual(new Pos(2, 0), view.Entry);
            Assert.AreEqual(CellType.Bumper, view[2, 1].Type);
            Assert.AreEqual(Orientation.UpRight, view[2, 1].Orientation);
            Assert.AreEqual(CellType.Bumper, round.RevealedGrid[2, 1].Type);
            Assert.AreEqual(Orientation.DownRight, round.RevealedGrid[2, 1].Orientation);
        }

        [Test]
        public void StarsRewardFewShotsAndFewGuesses()
        {
            Assert.AreEqual(0, HiddenScoring.Stars(false, 1, 1, 2));
            Assert.AreEqual(3, HiddenScoring.Stars(true, 2, 1, 2));
            Assert.AreEqual(2, HiddenScoring.Stars(true, 5, 1, 2), "too many shots for three stars");
            Assert.AreEqual(2, HiddenScoring.Stars(true, 1, 2, 2));
            Assert.AreEqual(1, HiddenScoring.Stars(true, 1, 3, 2));
        }

        // ------------------------------------------------------------------ generator and catalog

        [Test]
        public void EveryDeduceLevelBuildsAWellFormedPuzzle()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreEqual(30, catalog.HiddenLevelCount);
            for (int level = 1; level <= catalog.HiddenLevelCount; level++)
            {
                HiddenPuzzle puzzle = HiddenGenerator.ForLevel(catalog, level);
                string label = "deduce level " + level;
                HiddenTier tier = catalog.GetHiddenTier(level);

                Assert.AreEqual(tier.Parameters.Size, puzzle.Truth.Size, label);
                Assert.IsTrue(puzzle.Truth.Validate().Count == 0, label);
                Assert.IsTrue(LaserSimulator.Simulate(puzzle.Truth).IsValid, label + ": the default start must work");

                int area = System.Math.Min(tier.BlockRows, tier.Parameters.Size - 2) * System.Math.Min(tier.BlockCols, tier.Parameters.Size - 2);
                Assert.AreEqual(area, puzzle.HiddenCells.Count, label);
                Assert.GreaterOrEqual(puzzle.HiddenObjectCount, 1, label);
                Assert.GreaterOrEqual(puzzle.ObjectsThatMatter, 1, label);
                Assert.GreaterOrEqual(puzzle.Par, 2, label);

                foreach (Pos p in puzzle.HiddenCells)
                {
                    Cell cell = puzzle.Truth[p];
                    if (cell.Type == CellType.Empty) continue;
                    Assert.GreaterOrEqual(puzzle.IndexInPalette(cell), 0, label + ": " + cell + " at " + p + " must be guessable");
                }

                // The real contents must be accepted as a guess.
                var truth = new List<Cell>();
                foreach (Pos p in puzzle.HiddenCells) truth.Add(puzzle.Truth[p]);
                Assert.AreEqual(0, puzzle.CountMismatches(truth), label);
            }
        }

        [Test]
        public void TheSameLevelAlwaysGivesTheSamePuzzle()
        {
            HiddenPuzzle a = HiddenGenerator.ForLevel(TestUtil.Catalog, 12);
            HiddenPuzzle b = HiddenGenerator.ForLevel(TestUtil.Catalog, 12);
            Assert.AreEqual(a.Truth.ToString(), b.Truth.ToString());
            Assert.AreEqual(TestUtil.Describe(a.HiddenCells), TestUtil.Describe(b.HiddenCells));
        }

        [Test]
        public void PlayingEveryStartAndReadingTheLogIsEnoughToSolveAnEasyLevel()
        {
            // Brute force "player": try every candidate for the (single) hidden cell, keep the one whose behaviour matches every logged test.
            HiddenPuzzle puzzle = HiddenGenerator.ForLevel(TestUtil.Catalog, 1);
            Assert.AreEqual(1, puzzle.HiddenCells.Count);
            var round = new HiddenRound(puzzle);
            foreach (Pos start in puzzle.Starts) round.Test(start);

            bool solved = false;
            for (int i = 0; i < puzzle.Palette.Count && !solved; i++)
            {
                if (puzzle.CountMismatches(new[] { puzzle.Palette[i] }) != 0) continue;
                GuessAll(round, i);
                solved = round.Submit();
            }
            Assert.IsTrue(solved);
            Assert.AreEqual(puzzle.Starts.Count, round.Tests.Count);
        }

        [Test]
        public void CatalogParsesDeduceModeAndRejectsGaps()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.IsTrue(catalog.HasHiddenLevel(1));
            Assert.IsTrue(catalog.HasHiddenLevel(30));
            Assert.IsFalse(catalog.HasHiddenLevel(0));
            Assert.IsFalse(catalog.HasHiddenLevel(31));
            Assert.AreEqual(6, catalog.HiddenTiers.Count);
            Assert.AreEqual(1, catalog.GetHiddenTier(1).BlockRows);
            Assert.AreEqual(3, catalog.GetHiddenTier(30).BlockCols);
            Assert.AreEqual(catalog.GetHiddenTier(30), catalog.GetHiddenTier(99), "levels past the end keep the hardest tier");

            string json = System.IO.File.ReadAllText(TestUtil.GridsJsonPath());
            string broken = json.Replace("\"levelRange\": [6, 10],  \"gridSize\": 6, \"minObjects\": 3, \"maxObjects\": 4,  \"blockSize\"",
                                         "\"levelRange\": [7, 10],  \"gridSize\": 6, \"minObjects\": 3, \"maxObjects\": 4,  \"blockSize\"");
            Assert.AreNotEqual(json, broken);
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(broken));
        }

        // ------------------------------------------------------------------ progress

        [Test]
        public void DeduceProgressUnlocksOneLevelAtATimeAndSurvivesSaving()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            Assert.IsTrue(progress.IsHiddenLevelUnlocked(1));
            Assert.IsFalse(progress.IsHiddenLevelUnlocked(2));
            Assert.IsFalse(progress.IsHiddenLevelUnlocked(31));

            Assert.IsTrue(progress.RecordHiddenResult(1, 2));
            Assert.IsFalse(progress.RecordHiddenResult(1, 1), "a worse result does not replace the record");
            Assert.IsTrue(progress.RecordHiddenResult(1, 3));
            Assert.IsFalse(progress.RecordHiddenResult(2, 0));
            Assert.IsTrue(progress.IsHiddenLevelUnlocked(2));
            Assert.AreEqual(3, progress.GetHiddenStars(1));
            Assert.AreEqual(3, progress.GetHiddenStarsForSet(0));

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.AreEqual(3, reloaded.GetHiddenStars(1));
            Assert.AreEqual(6, reloaded.HiddenSetCount);
            Assert.AreEqual(5, reloaded.HiddenLevelsInSet(0).Count);
        }
    }
}
