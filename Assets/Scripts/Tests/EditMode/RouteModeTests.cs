using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class RouteModeTests
    {
        // ------------------------------------------------------------------ helpers

        /// <summary>Taps every scrambled piece back to its solution orientation; returns the taps used.</summary>
        private static int Restore(RouteRound round)
        {
            int taps = 0;
            foreach (Pos p in round.Puzzle.Scrambled)
            {
                int guard = 0;
                while (round.Grid[p].Orientation != round.Puzzle.Solution[p].Orientation)
                {
                    Assert.IsTrue(round.Rotate(p), "scrambled piece " + p + " must be tappable");
                    taps++;
                    Assert.Less(++guard, 4, "restoring " + p + " should take at most three taps");
                }
            }
            return taps;
        }

        private static RoutePuzzle Hand(string[] start, string[] solution, int par, params Pos[] scrambled)
        {
            PuzzleGrid solved = TestUtil.Grid(solution);
            SimulationResult sim = LaserSimulator.Simulate(solved);
            return new RoutePuzzle(TestUtil.Grid(start), solved, new List<Pos>(sim.Exits), scrambled, par);
        }

        // A bumper the player must flip: entry (0,1) heading down; '\' sends the laser right to (2,4), '/' sends it left to (2,0).
        private static RoutePuzzle FlipOne()
        {
            return Hand(
                new[] { ". E . . .", ". . . . .", ". / . . .", ". . . . .", ". . . . ." },
                new[] { ". E . . .", ". . . . .", ". \\ . . .", ". . . . .", ". . . . ." },
                1, new Pos(2, 1));
        }

        // ------------------------------------------------------------------ pieces and scoring

        [Test]
        public void OnlyMirrorsTunnelsAndCornerPiecesCanBeTapped()
        {
            var tappable = new HashSet<CellType>
            {
                CellType.Bumper, CellType.ActivatedBumper, CellType.Tunnel, CellType.DirectionalBumper, CellType.TriangleBumper
            };
            foreach (CellType t in Enum.GetValues(typeof(CellType)))
                Assert.AreEqual(tappable.Contains(t), RoutePuzzle.IsTappable(t), t.ToString());

            Assert.AreEqual(2, RoutePuzzle.OrientationCount(CellType.Bumper));
            Assert.AreEqual(2, RoutePuzzle.OrientationCount(CellType.Tunnel));
            Assert.AreEqual(4, RoutePuzzle.OrientationCount(CellType.DirectionalBumper));
            Assert.AreEqual(4, RoutePuzzle.OrientationCount(CellType.TriangleBumper));
        }

        [TestCase(false, 1, 0, 2, 0)]
        [TestCase(true, 1, 2, 2, 3)]
        [TestCase(true, 1, 1, 2, 3)]
        [TestCase(true, 1, 3, 2, 2)]   // first shot but over par
        [TestCase(true, 2, 2, 2, 2)]
        [TestCase(true, 3, 9, 2, 2)]
        [TestCase(true, 4, 2, 2, 1)]
        [TestCase(true, 20, 40, 2, 1)]
        public void Stars_RewardFewShotsAndFewTaps(bool solved, int fires, int moves, int par, int expected)
        {
            Assert.AreEqual(expected, RouteScoring.Stars(solved, fires, moves, par));
        }

        // ------------------------------------------------------------------ the round

        [Test]
        public void Round_FlippingTheRightPieceSolvesIt_FirstShotInParIsThreeStars()
        {
            var round = new RouteRound(FlipOne());
            Assert.IsFalse(round.IsSolved);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, round.Puzzle.Targets);

            Assert.IsTrue(round.Rotate(new Pos(2, 1)));
            Assert.AreEqual(1, round.Moves);
            SimulationResult shot = round.Fire();
            Assert.IsTrue(round.IsSolved);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, shot.Exits);
            Assert.AreEqual(1, round.Fires);
            Assert.AreEqual(3, round.Stars);
            Assert.AreSame(shot, round.LastShot);
        }

        [Test]
        public void Round_AMissCountsAsAShot_AndLeavesTheBoardAsItWas()
        {
            var round = new RouteRound(FlipOne());
            SimulationResult miss = round.Fire();
            Assert.IsFalse(round.IsSolved);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, miss.Exits, "the scrambled bumper sends it the wrong way");
            Assert.AreEqual(1, round.Fires);
            Assert.AreEqual(0, round.Moves);

            round.Rotate(new Pos(2, 1));
            round.Fire();
            Assert.IsTrue(round.IsSolved);
            Assert.AreEqual(2, round.Stars, "second shot");
        }

        [Test]
        public void Round_OnlyInteriorTappablePiecesRotate()
        {
            var round = new RouteRound(Hand(
                new[] { ". E . . .", ". t0 . . .", ". / # t0 .", ". R . . .", ". . . . ." },
                new[] { ". E . . .", ". t0 . . .", ". \\ # t0 .", ". R . . .", ". . . . ." },
                1, new Pos(2, 1)));
            Assert.IsFalse(round.Rotate(new Pos(1, 1)), "teleporter");
            Assert.IsFalse(round.Rotate(new Pos(2, 2)), "wall");
            Assert.IsFalse(round.Rotate(new Pos(3, 1)), "rotator button");
            Assert.IsFalse(round.Rotate(new Pos(2, 0)), "edge cell");
            Assert.IsFalse(round.Rotate(new Pos(0, 1)), "entry");
            Assert.IsFalse(round.Rotate(new Pos(3, 3)), "empty floor");
            Assert.IsFalse(round.Rotate(new Pos(9, 9)), "off the board");
            Assert.AreEqual(0, round.Moves);
            Assert.IsTrue(round.CanRotate(new Pos(2, 1)));
        }

        [Test]
        public void Round_CornerPiecesCycleThroughFourOrientations()
        {
            var round = new RouteRound(Hand(
                new[] { ". E . . .", ". . . . .", ". Ttl . . .", ". . . . .", ". . . . ." },
                new[] { ". E . . .", ". . . . .", ". Tbl . . .", ". . . . .", ". . . . ." },
                3, new Pos(2, 1)));
            var seen = new List<Orientation>();
            for (int i = 0; i < 4; i++)
            {
                seen.Add(round.Grid[2, 1].Orientation);
                round.Rotate(new Pos(2, 1));
            }
            CollectionAssert.AreEqual(new[] { Orientation.TopLeft, Orientation.TopRight, Orientation.BottomRight, Orientation.BottomLeft }, seen);
            Assert.AreEqual(Orientation.TopLeft, round.Grid[2, 1].Orientation, "four taps come back round");
        }

        [Test]
        public void Round_ResetRestoresTheStart_AndRestartsTheTapCountButNotTheShots()
        {
            var round = new RouteRound(FlipOne());
            round.Fire();
            round.Rotate(new Pos(2, 1));
            round.Rotate(new Pos(2, 1));
            round.Rotate(new Pos(2, 1));
            Assert.AreEqual(3, round.Moves);

            round.Reset();
            Assert.AreEqual(0, round.Moves);
            Assert.AreEqual(1, round.Fires);
            Assert.AreEqual(round.Puzzle.Start.ToString(), round.Grid.ToString());
        }

        [Test]
        public void Round_IsLockedOnceSolved()
        {
            var round = new RouteRound(FlipOne());
            round.Rotate(new Pos(2, 1));
            round.Fire();
            Assert.IsFalse(round.CanRotate(new Pos(2, 1)));
            Assert.IsFalse(round.Rotate(new Pos(2, 1)));
            Assert.Throws<InvalidOperationException>(() => round.Fire());
            string before = round.Grid.ToString();
            round.Reset();
            Assert.AreEqual(before, round.Grid.ToString(), "reset does nothing after solving");
        }

        [Test]
        public void Round_ALoopingOrReturningLaserIsAMiss_NotACrash()
        {
            // The scrambled tunnel sends the laser straight back out of the entry.
            var round = new RouteRound(Hand(
                new[] { ". E . . .", ". . . . .", ". - . . .", ". . . . .", ". . . . ." },
                new[] { ". E . . .", ". . . . .", ". | . . .", ". . . . .", ". . . . ." },
                1, new Pos(2, 1)));
            SimulationResult miss = round.Fire();
            Assert.IsFalse(miss.IsValid);
            Assert.IsFalse(round.IsSolved);
            round.Rotate(new Pos(2, 1));
            round.Fire();
            Assert.IsTrue(round.IsSolved);
        }

        [Test]
        public void SplitterPuzzles_NeedBothTargets()
        {
            // Splitter at (2,2): the left branch must be turned by the bumper at (2,1).
            RoutePuzzle puzzle = Hand(
                new[] { ". . E . . .", ". . . . . .", ". \\ S^ . . .", ". . . . . .", ". . . . . .", ". . . . . ." },
                new[] { ". . E . . .", ". . . . . .", ". / S^ . . .", ". . . . . .", ". . . . . .", ". . . . . ." },
                1, new Pos(2, 1));
            Assert.AreEqual(2, puzzle.Targets.Count);
            var round = new RouteRound(puzzle);
            SimulationResult miss = round.Fire();
            Assert.AreEqual(2, miss.Exits.Count);
            Assert.IsFalse(round.IsSolved, "one branch right is not enough");
            round.Rotate(new Pos(2, 1));
            round.Fire();
            Assert.IsTrue(round.IsSolved);
        }

        [Test]
        public void Constructor_Guards()
        {
            PuzzleGrid g = TestUtil.Grid(". E . . .", ". . . . .", ". . . . .", ". . . . .", ". . . . .");
            Assert.Throws<ArgumentNullException>(() => new RoutePuzzle(null, g, new[] { new Pos(4, 1) }, null, 0));
            Assert.Throws<ArgumentNullException>(() => new RoutePuzzle(g, null, new[] { new Pos(4, 1) }, null, 0));
            Assert.Throws<ArgumentException>(() => new RoutePuzzle(g, g, new Pos[0], null, 0));
            Assert.Throws<ArgumentNullException>(() => new RouteRound(null));
        }

        // ------------------------------------------------------------------ generation

        private static void AssertValidRoutePuzzle(RoutePuzzle puzzle, int scramble, string label)
        {
            string ctx = label + "\nstart:\n" + puzzle.Start + "solution:\n" + puzzle.Solution;

            // The untouched board solves it; the starting board does not.
            Assert.IsTrue(puzzle.IsSolvedBy(LaserSimulator.Simulate(puzzle.Solution)), "solution must solve\n" + ctx);
            Assert.IsFalse(puzzle.IsSolvedBy(LaserSimulator.Simulate(puzzle.Start, RouteRound.MaxStepsPerBeam)), "start must not already be solved\n" + ctx);

            // Only the scrambled cells differ, and only in orientation.
            var scrambled = new HashSet<Pos>(puzzle.Scrambled);
            Assert.That(puzzle.Scrambled.Count, Is.InRange(1, scramble), ctx);
            for (int r = 0; r < puzzle.Start.Size; r++)
            {
                for (int c = 0; c < puzzle.Start.Size; c++)
                {
                    Cell a = puzzle.Start[r, c], b = puzzle.Solution[r, c];
                    Assert.AreEqual(b.Type, a.Type, ctx);
                    Assert.AreEqual(b.TeleporterIndex, a.TeleporterIndex, ctx);
                    var p = new Pos(r, c);
                    if (scrambled.Contains(p))
                    {
                        Assert.IsTrue(RoutePuzzle.IsTappable(a.Type), "scrambled " + p + " must be tappable\n" + ctx);
                        Assert.AreNotEqual(b.Orientation, a.Orientation, "scrambled " + p + " must actually change\n" + ctx);
                    }
                    else
                    {
                        Assert.AreEqual(b.Orientation, a.Orientation, "unscrambled " + p + " must not change\n" + ctx);
                    }
                }
            }

            // Targets are the solution's exits on non-corner edges.
            foreach (Pos t in puzzle.Targets)
                Assert.IsTrue(puzzle.Start.IsEdge(t) && !puzzle.Start.IsCorner(t) && t != puzzle.Start.Entry, ctx);

            // Restoring the scramble takes exactly par taps and wins three stars.
            var round = new RouteRound(puzzle);
            int taps = Restore(round);
            Assert.AreEqual(puzzle.Par, taps, "par\n" + ctx);
            round.Fire();
            Assert.IsTrue(round.IsSolved, ctx);
            Assert.AreEqual(3, round.Stars, ctx);
        }

        [Test]
        public void EveryRouteLevel_IsValidAndSolvableInPar()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreEqual(30, catalog.RouteLevelCount);
            for (int level = 1; level <= catalog.RouteLevelCount; level++)
            {
                RoutePuzzle puzzle = RouteGenerator.ForLevel(catalog, level);
                RouteTier tier = catalog.GetRouteTier(level);
                Assert.AreEqual(tier.Parameters.Size, puzzle.Start.Size, "level " + level);
                AssertValidRoutePuzzle(puzzle, tier.Scramble, "route level " + level);
            }
        }

        [Test]
        public void RouteLevels_AreTheSamePuzzleEveryTime()
        {
            for (int level = 1; level <= 30; level += 7)
            {
                RoutePuzzle a = RouteGenerator.ForLevel(TestUtil.Catalog, level);
                RoutePuzzle b = RouteGenerator.ForLevel(TestUtil.Catalog, level);
                Assert.AreEqual(a.Start.ToString(), b.Start.ToString(), "level " + level);
                Assert.AreEqual(a.Par, b.Par);
            }
            Assert.AreNotEqual(RouteGenerator.ForLevel(TestUtil.Catalog, 2).Start.ToString(),
                RouteGenerator.ForLevel(TestUtil.Catalog, 3).Start.ToString(), "different levels are different puzzles");
        }

        [Test]
        public void Generator_ManySeedsAcrossEveryTier()
        {
            foreach (RouteTier tier in TestUtil.Catalog.RouteTiers)
                for (int seed = 0; seed < 25; seed++)
                    AssertValidRoutePuzzle(RouteGenerator.Generate(tier.Parameters, tier.Scramble, 9000 + seed), tier.Scramble,
                        "tier " + tier.FirstLevel + " seed " + seed);
        }

        [Test]
        public void Generator_Guards()
        {
            var p = new GenerationParameters(5, 1, 2, new[] { CellType.Bumper });
            Assert.Throws<ArgumentNullException>(() => RouteGenerator.Generate(null, 1, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => RouteGenerator.Generate(p, 0, 1));
            Assert.Throws<ArgumentNullException>(() => RouteGenerator.ForLevel(null, 1));

            // Walls only: nothing on the path can ever be rotated.
            var impossible = new GenerationParameters(5, 1, 2, new[] { CellType.Wall });
            Assert.Throws<PuzzleGenerationException>(() => RouteGenerator.Generate(impossible, 1, 1, 5));
        }

        // ------------------------------------------------------------------ catalog and progress

        [Test]
        public void Catalog_RouteTiersCoverEveryLevelInOrder()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreEqual(6, catalog.RouteTiers.Count);
            int next = 1;
            foreach (RouteTier tier in catalog.RouteTiers)
            {
                Assert.AreEqual(next, tier.FirstLevel);
                next = tier.LastLevel + 1;
            }
            Assert.AreEqual(31, next);
            Assert.AreEqual(1, catalog.GetRouteTier(1).Scramble);
            Assert.AreEqual(4, catalog.GetRouteTier(30).Scramble);
            Assert.AreSame(catalog.GetRouteTier(30), catalog.GetRouteTier(99), "past the end keeps the hardest tier");
            Assert.IsTrue(catalog.HasRouteLevel(30));
            Assert.IsFalse(catalog.HasRouteLevel(31));
            Assert.IsFalse(catalog.HasRouteLevel(0));
        }

        [Test]
        public void Catalog_RouteModeIsOptional_AndValidated()
        {
            const string cells = "\"cellTypes\": {\"empty\": [0,-1], \"entry\": [1,-1]}, \"levels\": {\"1\": {\"subLevels\": {\"1\": " +
                "{\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}}}}";
            LevelCatalog none = LevelCatalog.Parse("{" + cells + "}");
            Assert.AreEqual(0, none.RouteLevelCount);
            Assert.Throws<InvalidOperationException>(() => none.GetRouteTier(1));

            string tier = "{\"levelRange\": [1, 3], \"gridSize\": 5, \"minObjects\": 2, \"maxObjects\": 3, \"scramble\": 1, \"objectTypes\": [4]}";
            LevelCatalog ok = LevelCatalog.Parse("{" + cells + ", \"routeMode\": {\"levelCount\": 3, \"difficultyProgression\": [" + tier + "]}}");
            Assert.AreEqual(3, ok.RouteLevelCount);

            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("{" + cells + ", \"routeMode\": {\"levelCount\": 5, \"difficultyProgression\": [" + tier + "]}}"),
                "tiers must reach levelCount");
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("{" + cells + ", \"routeMode\": {\"levelCount\": 3, \"difficultyProgression\": [" +
                tier.Replace("[1, 3]", "[2, 3]") + "]}}"), "tiers must start at 1");
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("{" + cells + ", \"routeMode\": {\"levelCount\": 3, \"difficultyProgression\": [" +
                tier.Replace("\"scramble\": 1", "\"scramble\": 0") + "]}}"), "scramble must be positive");
        }

        [Test]
        public void Progress_RouteLevelsUnlockOneByOne_AndKeepTheBestStars()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            Assert.AreEqual(6, progress.RouteSetCount);
            CollectionAssert.AreEqual(new[] { 6, 7, 8, 9, 10 }, progress.RouteLevelsInSet(1));

            Assert.IsTrue(progress.IsRouteLevelUnlocked(1));
            Assert.IsFalse(progress.IsRouteLevelUnlocked(2));
            Assert.IsFalse(progress.IsRouteLevelUnlocked(31));

            Assert.IsTrue(progress.RecordRouteResult(1, 2));
            Assert.IsTrue(progress.IsRouteLevelUnlocked(2));
            Assert.IsFalse(progress.RecordRouteResult(1, 1), "worse result keeps the record");
            Assert.AreEqual(2, progress.GetRouteStars(1));
            Assert.IsTrue(progress.RecordRouteResult(1, 3));
            Assert.IsFalse(progress.RecordRouteResult(2, 0), "unsolved records nothing");
            Assert.IsFalse(progress.IsRouteLevelUnlocked(3));
            Assert.AreEqual(3, progress.GetRouteStarsForSet(0));

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.AreEqual(3, reloaded.GetRouteStars(1));
            Assert.IsTrue(reloaded.IsRouteLevelUnlocked(2));

            reloaded.UnlockAllLevels = true;
            Assert.IsTrue(reloaded.IsRouteLevelUnlocked(30));
        }

        [Test]
        public void Progress_RouteStarsSurviveJson_AndBadEntriesAreIgnored()
        {
            ProgressData data = ProgressData.FromJson("{\"route\": {\"1\": 3, \"2\": 9, \"3\": 0, \"x\": 2, \"4\": \"two\"}, \"challengeBestStreak\": 7}");
            Assert.AreEqual(3, data.RouteStars[1]);
            Assert.AreEqual(3, data.RouteStars[2], "clamped to 3");
            Assert.IsFalse(data.RouteStars.ContainsKey(3));
            Assert.AreEqual(2, data.RouteStars.Count);
            Assert.AreEqual(7, data.ChallengeBestStreak);

            ProgressData back = ProgressData.FromJson(data.ToJson());
            Assert.AreEqual(3, back.RouteStars[2]);
            Assert.AreEqual(7, back.ChallengeBestStreak);
        }
    }
}
