using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class GenerationParametersTests
    {
        private static readonly CellType[] Bumper = { CellType.Bumper };

        [Test]
        public void ValidParameters_AreAccepted()
        {
            var p = new GenerationParameters(5, 2, 4, Bumper);
            Assert.AreEqual(5, p.Size);
            Assert.AreEqual(2, p.MinObjects);
            Assert.AreEqual(4, p.MaxObjects);
            CollectionAssert.AreEqual(Bumper, p.ObjectTypes);
        }

        [Test]
        public void Invalid_Size_Counts_AndTypes_AreRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GenerationParameters(2, 0, 1, Bumper));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GenerationParameters(5, -1, 1, Bumper));
            Assert.Throws<ArgumentException>(() => new GenerationParameters(5, 4, 3, Bumper), "max < min");
            Assert.Throws<ArgumentException>(() => new GenerationParameters(5, 10, 12, Bumper), "min > interior cells (9)");
            Assert.Throws<ArgumentException>(() => new GenerationParameters(5, 1, 2, new CellType[0]), "no types");
            Assert.Throws<ArgumentNullException>(() => new GenerationParameters(5, 1, 2, null));
        }

        [TestCase(CellType.Entry)]
        [TestCase(CellType.Exit)]
        [TestCase(CellType.InBallPath)]
        public void StructuralCellTypes_AreNotPlaceableObjects(CellType type)
        {
            Assert.Throws<ArgumentException>(() => new GenerationParameters(5, 1, 2, new[] { CellType.Bumper, type }));
        }

        [Test]
        public void EmptyEntries_AreIgnored_LikeTheOriginal()
        {
            var p = new GenerationParameters(5, 1, 2, new[] { CellType.Empty, CellType.Bumper });
            CollectionAssert.AreEqual(Bumper, p.ObjectTypes);
            Assert.Throws<ArgumentException>(() => new GenerationParameters(5, 1, 2, new[] { CellType.Empty }), "only empty = no types");
        }

        [Test]
        public void FromCodes_UsesTheLevelFileIntegers()
        {
            var p = GenerationParameters.FromCodes(6, 2, 3, new[] { 4, 6, 12 });
            CollectionAssert.AreEqual(new[] { CellType.Bumper, CellType.Teleporter, CellType.TriangleBumper }, p.ObjectTypes);
            Assert.Throws<ArgumentException>(() => GenerationParameters.FromCodes(6, 2, 3, new[] { 99 }));
        }
    }

    public class GridGeneratorTests
    {
        private const int SeedsPerConfig = 15;

        // ------------------------------------------------------------------ the invariant checker

        private static readonly Orientation[] Corners =
        {
            Orientation.TopLeft, Orientation.TopRight, Orientation.BottomLeft, Orientation.BottomRight
        };

        private static readonly Orientation[] SplitterOrientations =
        {
            Orientation.SplitterUp, Orientation.SplitterRight, Orientation.SplitterDown, Orientation.SplitterLeft
        };

        /// <summary>Everything a generated puzzle must satisfy, independent of how it was produced.</summary>
        internal static void AssertValidPuzzle(Puzzle puzzle, GenerationParameters p, string label)
        {
            PuzzleGrid g = puzzle.Grid;
            string ctx = label + "\n" + g;

            Assert.AreEqual(p.Size, g.Size, ctx);

            // Entry: on a non-corner edge cell, laser heads inward.
            Assert.IsTrue(g.IsEdge(g.Entry) && !g.IsCorner(g.Entry), "entry " + g.Entry + " must be a non-corner edge cell\n" + ctx);
            Assert.AreEqual(CellType.Entry, g[g.Entry].Type, ctx);
            Assert.IsTrue(g.IsInterior(g.Entry.Step(g.EntryDirection)), "entry direction must point into the board\n" + ctx);

            // Structure.
            Assert.IsEmpty(g.Validate(), ctx);

            // Solution agrees with a fresh simulation, and is valid.
            SimulationResult fresh = LaserSimulator.Simulate(g);
            Assert.IsTrue(fresh.IsValid, fresh.Failure + "\n" + ctx);
            Assert.AreEqual(fresh.ToString(), puzzle.Solution.ToString(), ctx);

            // Exits: distinct non-corner edge cells, never the entry, marked as Exit, and nothing else is.
            bool hasSplitter = g.Contains(CellType.Splitter);
            Assert.AreEqual(hasSplitter ? 2 : 1, puzzle.ExitCount, "exit count\n" + ctx);
            Assert.AreEqual(puzzle.ExitCount, g.Count(CellType.Exit), "Exit-marked cells\n" + ctx);
            foreach (Pos exit in puzzle.Exits)
            {
                Assert.IsTrue(g.IsEdge(exit) && !g.IsCorner(exit), "exit " + exit + "\n" + ctx);
                Assert.AreNotEqual(g.Entry, exit, ctx);
                Assert.AreEqual(CellType.Exit, g[exit].Type, ctx);
            }
            Assert.AreEqual(hasSplitter, puzzle.HasSplitter, ctx);
            Assert.LessOrEqual(g.Count(CellType.Splitter), 1, "at most one splitter\n" + ctx);

            // Object count and variety.
            int objects = g.CountObjects();
            Assert.GreaterOrEqual(objects, p.MinObjects, "too few objects\n" + ctx);
            Assert.LessOrEqual(objects, p.MaxObjects, "too many objects\n" + ctx);

            var requested = new HashSet<CellType>(p.ObjectTypes);
            foreach (CellType t in requested)
                Assert.IsTrue(g.Contains(t), "missing requested type " + t + "\n" + ctx);
            foreach (CellType t in Enum.GetValues(typeof(CellType)))
                if (t.IsPlaceableObject() && !requested.Contains(t))
                    Assert.IsFalse(g.Contains(t), "unrequested type " + t + " on the board\n" + ctx);

            // Orientations are legal for each type; teleporter pairs are complete.
            var teleporters = new Dictionary<int, int>();
            for (int r = 0; r < g.Size; r++)
            {
                for (int c = 0; c < g.Size; c++)
                {
                    Cell cell = g[r, c];
                    string at = "at (" + r + "," + c + ")\n" + ctx;
                    switch (cell.Type)
                    {
                        case CellType.Bumper:
                        case CellType.ActivatedBumper:
                            CollectionAssert.Contains(new[] { Orientation.UpRight, Orientation.DownRight }, cell.Orientation, cell.Type + " " + at);
                            break;
                        case CellType.Tunnel:
                            CollectionAssert.Contains(new[] { Orientation.Horizontal, Orientation.Vertical }, cell.Orientation, "tunnel " + at);
                            break;
                        case CellType.DirectionalBumper:
                        case CellType.TriangleBumper:
                            CollectionAssert.Contains(Corners, cell.Orientation, cell.Type + " " + at);
                            break;
                        case CellType.Splitter:
                            CollectionAssert.Contains(SplitterOrientations, cell.Orientation, "splitter " + at);
                            break;
                        case CellType.Teleporter:
                            Assert.AreEqual(Orientation.None, cell.Orientation, at);
                            Assert.That(cell.TeleporterIndex, Is.InRange(0, 3), "teleporter index " + at);
                            int n;
                            teleporters.TryGetValue(cell.TeleporterIndex, out n);
                            teleporters[cell.TeleporterIndex] = n + 1;
                            Pos partner;
                            Assert.IsTrue(g.TryGetTeleporterPartner(new Pos(r, c), out partner), "partner " + at);
                            Assert.AreEqual(cell.TeleporterIndex, g[partner].TeleporterIndex, at);
                            break;
                        case CellType.Wall:
                        case CellType.RotatorButton:
                        case CellType.CounterRotatorButton:
                            Assert.AreEqual(Orientation.None, cell.Orientation, cell.Type + " " + at);
                            break;
                    }
                }
            }
            foreach (KeyValuePair<int, int> kv in teleporters)
                Assert.AreEqual(2, kv.Value, "teleporter index " + kv.Key + " must appear exactly twice\n" + ctx);

            // Path markers: every interior cell the laser crossed is marked InBallPath (unless it holds an object),
            // and nothing the laser never touched is.
            var visited = new HashSet<Pos>();
            foreach (Beam beam in puzzle.Solution.Beams)
                foreach (BeamStep step in beam.Steps) visited.Add(step.Position);
            for (int r = 1; r < g.Size - 1; r++)
            {
                for (int c = 1; c < g.Size - 1; c++)
                {
                    var pos = new Pos(r, c);
                    CellType t = g[pos].Type;
                    if (!g.IsInterior(pos))
                    {
                        Assert.AreNotEqual(CellType.InBallPath, t, "non-interior cell " + pos + " must not be InBallPath\n" + ctx);
                        continue;
                    }
                    if (visited.Contains(pos) && !t.IsPlaceableObject())
                        Assert.AreEqual(CellType.InBallPath, t, "visited empty cell " + pos + " should be InBallPath\n" + ctx);
                    if (!visited.Contains(pos))
                        Assert.AreNotEqual(CellType.InBallPath, t, "untouched cell " + pos + " must not be InBallPath\n" + ctx);
                }
            }

            // Splitter rules.
            if (hasSplitter)
            {
                foreach (Beam leaf in puzzle.Solution.LeafBeams)
                    Assert.GreaterOrEqual(leaf.ObjectHits, 1, "every branch must hit an object\n" + ctx);

                BeamStep split = default(BeamStep);
                bool found = false;
                foreach (BeamStep step in puzzle.Solution.Beams[0].Steps)
                    if (step.Event == StepEvent.Split) { split = step; found = true; }
                Assert.IsTrue(found, ctx);
                Assert.AreEqual(OrientationExtensions.SplitterFacing(split.Incoming), split.Orientation,
                    "splitter must face the beam it receives when hit\n" + ctx);
            }
        }

        // ------------------------------------------------------------------ whole-catalog checks

        [Test]
        public void EveryLevelConfig_ProducesValidPuzzles_WithNoInconsistentAttempts()
        {
            foreach (KeyValuePair<string, GenerationParameters> config in TestUtil.AllGenerationConfigs())
            {
                for (int seed = 0; seed < SeedsPerConfig; seed++)
                {
                    string label = config.Key + " [" + config.Value + "] seed " + seed;
                    GenerationStats stats;
                    Puzzle puzzle = new GridGenerator(seed).Generate(config.Value, out stats);
                    AssertValidPuzzle(puzzle, config.Value, label);
                    Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent),
                        label + ": the verifier disagreed with the generator (" + stats + ")");
                }
            }
        }

        [Test]
        public void EveryLevelConfig_GeneratesQuicklyEnough()
        {
            // Regression guard on attempts needed, not wall time: the hardest level averages a few hundred.
            foreach (KeyValuePair<string, GenerationParameters> config in TestUtil.AllGenerationConfigs())
            {
                long attempts = 0;
                for (int seed = 0; seed < SeedsPerConfig; seed++)
                {
                    GenerationStats stats;
                    new GridGenerator(1000 + seed).Generate(config.Value, out stats);
                    attempts += stats.Attempts;
                }
                double average = attempts / (double)SeedsPerConfig;
                Assert.Less(average, 3000, config.Key + " [" + config.Value + "] averaged " + average + " attempts");
            }
        }

        [Test, Category("Slow")]
        public void Stress_EveryLevelConfig_ManySeeds()
        {
            foreach (KeyValuePair<string, GenerationParameters> config in TestUtil.AllGenerationConfigs())
            {
                for (int seed = 0; seed < 300; seed++)
                {
                    GenerationStats stats;
                    Puzzle puzzle = new GridGenerator(50000 + seed).Generate(config.Value, out stats);
                    AssertValidPuzzle(puzzle, config.Value, config.Key + " seed " + (50000 + seed));
                    Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent), config.Key + " " + stats);
                }
            }
        }

        // ------------------------------------------------------------------ determinism

        [Test]
        public void SameSeed_GivesTheSamePuzzle()
        {
            GenerationParameters p = TestUtil.Catalog.GetChallengeParameters(15);
            for (int seed = 0; seed < 10; seed++)
            {
                Puzzle a = GridGenerator.Generate(p, seed);
                Puzzle b = GridGenerator.Generate(p, seed);
                Assert.AreEqual(a.Grid.ToString(), b.Grid.ToString(), "seed " + seed);
                Assert.AreEqual(a.Solution.ToString(), b.Solution.ToString(), "seed " + seed);
            }
        }

        [Test]
        public void SuccessiveCallsOnOneGenerator_FormADeterministicSequence()
        {
            GenerationParameters p = TestUtil.Catalog.GetChallengeParameters(8);
            var one = new GridGenerator(77);
            var two = new GridGenerator(77);
            for (int i = 0; i < 8; i++)
                Assert.AreEqual(one.Generate(p).Grid.ToString(), two.Generate(p).Grid.ToString(), "puzzle #" + i);
        }

        [Test]
        public void DifferentSeeds_GiveVariety()
        {
            GenerationParameters p = new GenerationParameters(7, 5, 8, new[] { CellType.Bumper, CellType.Tunnel });
            var distinct = new HashSet<string>();
            for (int seed = 0; seed < 30; seed++) distinct.Add(GridGenerator.Generate(p, seed).Grid.ToString());
            Assert.GreaterOrEqual(distinct.Count, 25, "30 seeds should give (nearly) 30 different boards");
        }

        [Test]
        public void EntrySide_VariesAcrossSeeds()
        {
            GenerationParameters p = new GenerationParameters(6, 2, 3, new[] { CellType.Bumper });
            var directions = new HashSet<Direction>();
            for (int seed = 0; seed < 60; seed++) directions.Add(GridGenerator.Generate(p, seed).Grid.EntryDirection);
            Assert.AreEqual(4, directions.Count, "all four entry sides should occur");
        }

        // ------------------------------------------------------------------ failure handling

        [Test]
        public void ImpossibleParameters_FailGracefully()
        {
            // A teleporter pair is two objects, so max 1 can never be met.
            var impossible = new GenerationParameters(5, 1, 1, new[] { CellType.Bumper, CellType.Teleporter });
            var generator = new GridGenerator(1, new GeneratorSettings { MaxAttempts = 40 });

            Puzzle puzzle;
            GenerationStats stats;
            Assert.IsFalse(generator.TryGenerate(impossible, out puzzle, out stats));
            Assert.IsNull(puzzle);
            Assert.AreEqual(40, stats.Attempts);

            PuzzleGenerationException ex = Assert.Throws<PuzzleGenerationException>(() => generator.Generate(impossible));
            Assert.AreEqual(40, ex.Stats.Attempts);
            StringAssert.Contains("40 attempts", ex.Message);
        }

        [Test]
        public void NullParameters_Throw()
        {
            Puzzle p;
            GenerationStats s;
            Assert.Throws<ArgumentNullException>(() => new GridGenerator(1).TryGenerate(null, out p, out s));
        }

        // ------------------------------------------------------------------ per-feature behaviour

        [TestCase(CellType.Tunnel)]
        [TestCase(CellType.Teleporter)]
        [TestCase(CellType.ActivatedBumper)]
        [TestCase(CellType.DirectionalBumper)]
        [TestCase(CellType.RotatorButton)]
        [TestCase(CellType.CounterRotatorButton)]
        [TestCase(CellType.Splitter)]
        [TestCase(CellType.Wall)]
        [TestCase(CellType.TriangleBumper)]
        public void EveryObjectType_CanBeGenerated(CellType type)
        {
            var p = new GenerationParameters(7, 3, 8, new[] { type, CellType.Bumper });
            for (int seed = 0; seed < 20; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                AssertValidPuzzle(puzzle, p, type + " seed " + seed);
                Assert.IsTrue(puzzle.Grid.Contains(type));
            }
        }

        [Test]
        public void TriangleBumpers_GetOrientations_AndActuallyDeflect()
        {
            // The original assigned triangle bumpers no orientation, so they never redirected the laser.
            var p = new GenerationParameters(7, 4, 8, new[] { CellType.TriangleBumper, CellType.Bumper });
            int deflections = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                foreach (Beam beam in puzzle.Solution.Beams)
                {
                    foreach (BeamStep step in beam.Steps)
                    {
                        if (step.CellType != CellType.TriangleBumper) continue;
                        Assert.AreNotEqual(Orientation.None, step.Orientation);
                        if (step.Outgoing != step.Incoming && step.Outgoing != step.Incoming.Opposite()) deflections++;
                    }
                }
            }
            Assert.Greater(deflections, 0, "triangle bumpers should deflect the laser sometimes");
        }

        [Test]
        public void Splitter_Puzzles_HaveTwoExitsAndTwoWorkingBranches()
        {
            var p = new GenerationParameters(7, 4, 9, new[] { CellType.Splitter, CellType.Bumper });
            for (int seed = 0; seed < 40; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                Assert.AreEqual(2, puzzle.ExitCount);
                Assert.AreEqual(2, puzzle.Solution.LeafBeams.Count);
                Assert.AreNotEqual(puzzle.Exits[0], puzzle.Exits[1]);
            }
        }

        [Test]
        public void Rotator_Puzzles_RotateThingsAndStayConsistent()
        {
            var p = new GenerationParameters(6, 5, 6, new[] { CellType.RotatorButton, CellType.DirectionalBumper, CellType.Bumper });
            int withRotation = 0;
            for (int seed = 0; seed < 40; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                if (puzzle.Solution.Rotations > 0) withRotation++;
            }
            // A rotator is required on every board but may be a decoy the laser never reaches, so not all 40 rotate.
            Assert.Greater(withRotation, 20, "the laser should usually reach the rotator");
        }

        [Test]
        public void CounterRotator_Puzzles_TurnThingsTheOtherWayAndStayConsistent()
        {
            var p = new GenerationParameters(6, 5, 6, new[] { CellType.CounterRotatorButton, CellType.DirectionalBumper, CellType.Bumper });
            int turned = 0;
            for (int seed = 0; seed < 40; seed++)
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(seed).Generate(p, out stats);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent));
                Assert.LessOrEqual(puzzle.Solution.Rotations, 0, "only counter-clockwise rotators exist, so the net turn can never be clockwise");
                if (puzzle.Solution.Rotations < 0) turned++;
            }
            Assert.Greater(turned, 20, "the laser should usually reach the rotator");
        }

        [Test]
        public void MixedRotators_Puzzles_KeepStartOrientationsConsistent()
        {
            // Clockwise and counter-clockwise rotators together exercise the signed compensation of start orientations.
            var p = new GenerationParameters(7, 6, 8, new[]
            {
                CellType.RotatorButton, CellType.CounterRotatorButton, CellType.DirectionalBumper, CellType.TriangleBumper, CellType.Tunnel, CellType.Bumper
            });
            int mixed = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(seed).Generate(p, out stats);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent), "seed " + seed);

                bool cw = false, ccw = false;
                foreach (Beam beam in puzzle.Solution.Beams)
                    foreach (BeamStep step in beam.Steps)
                    {
                        if (step.Event == StepEvent.RotatorTriggered) cw = true;
                        if (step.Event == StepEvent.CounterRotatorTriggered) ccw = true;
                    }
                if (cw && ccw) mixed++;
            }
            Assert.Greater(mixed, 3, "some puzzles should hit both kinds of rotator");
        }

        [Test]
        public void ActivatedBumper_Puzzles_UseTheFirstPassThrough()
        {
            var p = new GenerationParameters(7, 4, 8, new[] { CellType.ActivatedBumper, CellType.Bumper });
            int passes = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                foreach (Beam beam in puzzle.Solution.Beams)
                    foreach (BeamStep step in beam.Steps)
                        if (step.Event == StepEvent.ActivatedBumperPassed) passes++;
            }
            Assert.Greater(passes, 0);
        }

        [Test]
        public void Teleporter_Puzzles_JumpTheLaser()
        {
            var p = new GenerationParameters(7, 4, 8, new[] { CellType.Teleporter, CellType.Bumper });
            int jumps = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                Puzzle puzzle = GridGenerator.Generate(p, seed);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                foreach (Beam beam in puzzle.Solution.Beams)
                    foreach (BeamStep step in beam.Steps)
                        if (step.Event == StepEvent.TeleportDeparture) jumps++;
            }
            Assert.Greater(jumps, 0);
        }

        [Test]
        public void UniformPickingMode_StillGeneratesValidPuzzles()
        {
            // MissingTypeBias = 0 is the original's plain uniform picking: slower on hard levels, but correct.
            var settings = new GeneratorSettings { MissingTypeBias = 0 };
            var p = new GenerationParameters(6, 4, 6, new[] { CellType.Bumper, CellType.Tunnel, CellType.Teleporter });
            for (int seed = 0; seed < 20; seed++)
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(seed, settings).Generate(p, out stats);
                AssertValidPuzzle(puzzle, p, "seed " + seed);
                Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent));
            }
        }

        [Test]
        public void GeneratedPuzzle_AnswerCheck_AcceptsOnlyTheExits()
        {
            var p = new GenerationParameters(7, 4, 9, new[] { CellType.Splitter, CellType.Bumper });
            Puzzle puzzle = GridGenerator.Generate(p, 5);
            Assert.IsTrue(puzzle.IsCorrectAnswer(puzzle.Exits));
            Assert.IsFalse(puzzle.IsCorrectAnswer(new[] { puzzle.Exits[0] }), "one of two exits is not enough");
            Assert.IsFalse(puzzle.IsCorrectAnswer(new List<Pos>()));
            Assert.IsFalse(puzzle.IsCorrectAnswer(null));
            var extra = new List<Pos>(puzzle.Exits) { new Pos(0, 0) };
            Assert.IsFalse(puzzle.IsCorrectAnswer(extra), "extra cells make the answer wrong");
        }
    }
}
