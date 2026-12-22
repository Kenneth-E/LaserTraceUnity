using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class PuzzleGridTests
    {
        [Test]
        public void EntryDirection_PointsInwardFromEachSide()
        {
            Assert.AreEqual(Direction.Down, PuzzleGrid.DirectionFromEdge(new Pos(0, 2), 5));
            Assert.AreEqual(Direction.Up, PuzzleGrid.DirectionFromEdge(new Pos(4, 2), 5));
            Assert.AreEqual(Direction.Right, PuzzleGrid.DirectionFromEdge(new Pos(2, 0), 5));
            Assert.AreEqual(Direction.Left, PuzzleGrid.DirectionFromEdge(new Pos(2, 4), 5));
        }

        [Test]
        public void Constructor_FindsEntryAndDirection()
        {
            PuzzleGrid g = TestUtil.Grid(
                ". . . . .",
                ". . . . .",
                "E . . . .",
                ". . . . .",
                ". . . . .");
            Assert.AreEqual(5, g.Size);
            Assert.AreEqual(new Pos(2, 0), g.Entry);
            Assert.AreEqual(Direction.Right, g.EntryDirection);
        }

        [Test]
        public void Constructor_RejectsMalformedBoards()
        {
            Assert.Throws<ArgumentNullException>(() => new PuzzleGrid(null));
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(new Cell[3, 4]), "non-square");
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(new Cell[2, 2]), "too small");

            var noEntry = new Cell[5, 5];
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(noEntry), "no entry");

            var twoEntries = new Cell[5, 5];
            twoEntries[0, 1] = new Cell(CellType.Entry);
            twoEntries[0, 3] = new Cell(CellType.Entry);
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(twoEntries), "two entries");

            var corner = new Cell[5, 5];
            corner[0, 0] = new Cell(CellType.Entry);
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(corner), "corner entry");

            var interior = new Cell[5, 5];
            interior[2, 2] = new Cell(CellType.Entry);
            Assert.Throws<ArgumentException>(() => new PuzzleGrid(interior), "interior entry");
        }

        [Test]
        public void Geometry_EdgesCornersInterior()
        {
            PuzzleGrid g = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .");
            Assert.IsTrue(g.IsEdge(new Pos(0, 3)));
            Assert.IsTrue(g.IsEdge(new Pos(4, 4)));
            Assert.IsFalse(g.IsEdge(new Pos(1, 1)));
            Assert.IsTrue(g.IsCorner(new Pos(0, 0)));
            Assert.IsTrue(g.IsCorner(new Pos(4, 0)));
            Assert.IsFalse(g.IsCorner(new Pos(0, 2)));
            Assert.IsTrue(g.IsInterior(new Pos(3, 3)));
            Assert.IsFalse(g.IsInterior(new Pos(4, 3)));
            Assert.IsFalse(g.InBounds(new Pos(5, 0)));
            Assert.IsFalse(g.InBounds(new Pos(-1, 2)));
        }

        [Test]
        public void TeleporterPartners_AreLinkedByIndex()
        {
            PuzzleGrid g = TestUtil.Grid(
                ". E . . .",
                ". t0 . . .",
                ". . . t1 .",
                ". t1 . t0 .",
                ". . . . .");
            Pos partner;
            Assert.IsTrue(g.TryGetTeleporterPartner(new Pos(1, 1), out partner));
            Assert.AreEqual(new Pos(3, 3), partner);
            Assert.IsTrue(g.TryGetTeleporterPartner(new Pos(3, 3), out partner));
            Assert.AreEqual(new Pos(1, 1), partner);
            Assert.IsTrue(g.TryGetTeleporterPartner(new Pos(2, 3), out partner));
            Assert.AreEqual(new Pos(3, 1), partner);
            Assert.IsEmpty(g.Validate());
        }

        [Test]
        public void Validate_ReportsUnpairedTeleportersAndEdgeObjects()
        {
            PuzzleGrid unpaired = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". t0 . . .",
                ". . . . .",
                ". . . . .");
            Assert.AreEqual(1, unpaired.Validate().Count);

            var cells = new Cell[5, 5];
            cells[0, 2] = new Cell(CellType.Entry);
            cells[4, 1] = new Cell(CellType.Bumper, Orientation.UpRight);
            Assert.AreEqual(1, new PuzzleGrid(cells).Validate().Count);
        }

        [Test]
        public void Grid_IsImmutableCopy()
        {
            var cells = new Cell[5, 5];
            cells[0, 2] = new Cell(CellType.Entry);
            var g = new PuzzleGrid(cells);
            cells[2, 2] = new Cell(CellType.Wall);
            Assert.AreEqual(CellType.Empty, g[2, 2].Type);

            Cell[,] copy = g.ToArray();
            copy[2, 2] = new Cell(CellType.Wall);
            Assert.AreEqual(CellType.Empty, g[2, 2].Type);
        }

        [Test]
        public void Counting_Helpers()
        {
            PuzzleGrid g = TestUtil.Grid(
                ". E . . .",
                ". / . . .",
                ". . # . .",
                ". . . / .",
                ". . . . .");
            Assert.AreEqual(3, g.CountObjects());
            Assert.AreEqual(2, g.Count(CellType.Bumper));
            Assert.IsTrue(g.Contains(CellType.Wall));
            Assert.IsFalse(g.Contains(CellType.Splitter));
        }
    }

    public class LaserSimulatorTests
    {
        private static void AssertExits(SimulationResult result, params Pos[] expected)
        {
            Assert.IsTrue(result.IsValid, "simulation should be valid but: " + result.Failure);
            CollectionAssert.AreEqual(expected, new List<Pos>(result.Exits), "exits were " + TestUtil.Describe(result.Exits));
        }

        [Test]
        public void StraightLine_ExitsOppositeEdge()
        {
            SimulationResult r = TestUtil.Run(
                ". E . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(4, 1));
            Assert.AreEqual(1, r.Beams.Count);
            CollectionAssert.AreEqual(
                new[] { new Pos(0, 1), new Pos(1, 1), new Pos(2, 1), new Pos(3, 1), new Pos(4, 1) },
                TestUtil.Positions(r.Beams[0].Steps));
            Assert.AreEqual(StepEvent.Entry, r.Beams[0].Steps[0].Event);
            Assert.AreEqual(StepEvent.ReachedEdge, r.Beams[0].Steps[4].Event);
            Assert.IsFalse(r.HasSplit);
        }

        [TestCase("\\", 2, 4)]
        [TestCase("/", 2, 0)]
        public void Bumper_TurnsTheBeam(string mirror, int exitRow, int exitCol)
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . " + mirror + " . .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(exitRow, exitCol));
        }

        [Test]
        public void Tunnel_PassesAlongItsAxis()
        {
            AssertExits(TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . | . .",
                ". . . . .",
                ". . . . ."), new Pos(4, 2));

            AssertExits(TestUtil.Run(
                ". . . . .",
                ". . . . .",
                "E . - . .",
                ". . . . .",
                ". . . . ."), new Pos(2, 4));
        }

        [Test]
        public void Tunnel_ReflectsABeamHittingItsSide_BackOutTheEntry()
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . - . .",
                ". . . . .",
                ". . . . .");
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, r.Beams[0].End);
            Assert.IsEmpty(r.Exits);
            StringAssert.Contains("entry", r.Failure);
        }

        [Test]
        public void Wall_SendsTheBeamBack()
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . # . .",
                ". . . . .",
                ". . . . .");
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, r.Beams[0].End);
        }

        [Test]
        public void Wall_OnTheEdge_IsJustAnExit()
        {
            // Anything on an edge cell is simply where the beam leaves; objects only act in the interior.
            AssertExits(TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . \\ . #",
                ". . . . .",
                ". . . . ."), new Pos(2, 4));
        }

        [Test]
        public void Wall_ReflectedBeamRetracesThroughMirrors()
        {
            // '\' turns Down->Right, the wall at (2,3) reverses to Left, '\' turns Left->Up,
            // and the beam climbs back out through the entry.
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . \\ # .",
                ". . . . .",
                ". . . . .");
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, r.Beams[0].End);
        }

        [Test]
        public void Teleporter_JumpsToItsPartnerAndKeepsHeading()
        {
            SimulationResult r = TestUtil.Run(
                ". E . . .",
                ". . . . .",
                ". t0 . t0 .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(4, 3));
            List<BeamStep> steps = new List<BeamStep>(r.Beams[0].Steps);
            CollectionAssert.AreEqual(
                new[] { new Pos(0, 1), new Pos(1, 1), new Pos(2, 1), new Pos(2, 3), new Pos(3, 3), new Pos(4, 3) },
                TestUtil.Positions(steps));
            Assert.AreEqual(StepEvent.TeleportDeparture, steps[2].Event);
            Assert.AreEqual(StepEvent.TeleportArrival, steps[3].Event);
            Assert.AreEqual(Direction.Down, steps[3].Outgoing);
        }

        [Test]
        public void Teleporter_WorksInBothDirections()
        {
            // Entering the second teleporter jumps to the first.
            SimulationResult r = TestUtil.Run(
                ". . . E .",
                ". . . . .",
                ". t0 . t0 .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(4, 1));
        }

        [Test]
        public void UnpairedTeleporter_BehavesLikeAnEmptyCell()
        {
            SimulationResult r = TestUtil.Run(
                ". E . . .",
                ". . . . .",
                ". t0 . . .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(4, 1));
        }

        [Test]
        public void ActivatedBumper_LetsTheFirstBeamThroughThenActsAsAMirror()
        {
            SimulationResult r = TestUtil.Run(
                ". . . . . .",
                ". . . . . .",
                ". . . . . .",
                "E . a/ # . .",
                ". . . . . .",
                ". . . . . .");
            // Pass through (3,2), bounce off the wall at (3,3), come back and get deflected down by the now-active '/'.
            AssertExits(r, new Pos(5, 2));
            List<BeamStep> steps = new List<BeamStep>(r.Beams[0].Steps);
            Assert.AreEqual(StepEvent.ActivatedBumperPassed, steps[2].Event);
            Assert.AreEqual(Direction.Right, steps[2].Outgoing);
            Assert.AreEqual(Direction.Down, steps[4].Outgoing);
        }

        [Test]
        public void ActivatedBumper_IsAPlainBumperOnceActive_ComparedWithARegularBumper()
        {
            SimulationResult regular = TestUtil.Run(
                ". . . . . .",
                ". . . . . .",
                ". . . . . .",
                "E . / # . .",
                ". . . . . .",
                ". . . . . .");
            // A regular '/' turns the first beam up immediately.
            AssertExits(regular, new Pos(0, 2));
        }

        [Test]
        public void Rotator_TurnsRotatableObjectsClockwise_ForTheRestOfTheRun()
        {
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". R . . .",
                ". / . . .",
                ". . . . .",
                ". . . . .");
            SimulationResult r = LaserSimulator.Simulate(grid);
            // The rotator turns '/' into '\' before the beam arrives, so Down -> Right instead of Down -> Left.
            AssertExits(r, new Pos(2, 4));
            Assert.AreEqual(1, r.Rotations);

            BeamStep atBumper = r.Beams[0].Steps[2];
            Assert.AreEqual(new Pos(2, 1), atBumper.Position);
            Assert.AreEqual(Orientation.DownRight, atBumper.Orientation);
            Assert.AreEqual(1, atBumper.RotationsBefore);

            // The board the player sees is untouched by simulation.
            Assert.AreEqual(Orientation.UpRight, grid[2, 1].Orientation);
        }

        [Test]
        public void CounterRotator_TurnsRotatableObjectsTheOtherWay()
        {
            // A counter-clockwise turn of '/' gives '\' too (bumpers just toggle), so corner objects tell the directions apart.
            var engine = new LaserEngine(TestUtil.Grid(
                ". E . . . .",
                ". r . . . .",
                ". . - Dtl a/ .",
                ". . . . . .",
                ". . . Ttl S^ .",
                ". . . . . ."));
            engine.StepRound();
            Assert.AreEqual(-1, engine.Rotations);
            Assert.AreEqual(Orientation.Vertical, engine.CurrentOrientation(new Pos(2, 2)));
            Assert.AreEqual(Orientation.BottomLeft, engine.CurrentOrientation(new Pos(2, 3)), "top-left turned counter-clockwise is bottom-left");
            Assert.AreEqual(Orientation.DownRight, engine.CurrentOrientation(new Pos(2, 4)));
            Assert.AreEqual(Orientation.BottomLeft, engine.CurrentOrientation(new Pos(4, 3)));
            Assert.AreEqual(Orientation.SplitterLeft, engine.CurrentOrientation(new Pos(4, 4)), "splitter up turned counter-clockwise faces left");
        }

        [Test]
        public void CounterRotator_ChangesWhereTheBeamGoes()
        {
            // Directional bumper top-left: heading down it passes straight. After one counter-clockwise turn it is
            // bottom-left, which deflects a beam heading down to the right.
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". r . . .",
                ". Dtl . . .",
                ". . . . .",
                ". . . . .");
            SimulationResult r = LaserSimulator.Simulate(grid);
            AssertExits(r, new Pos(2, 4));
            Assert.AreEqual(-1, r.Rotations);
            BeamStep atBumper = r.Beams[0].Steps[2];
            Assert.AreEqual(Orientation.BottomLeft, atBumper.Orientation);
            Assert.AreEqual(-1, atBumper.RotationsBefore);
            Assert.AreEqual(StepEvent.CounterRotatorTriggered, r.Beams[0].Steps[1].Event);
            Assert.AreEqual(Orientation.TopLeft, grid[2, 1].Orientation, "the grid the player sees is untouched");
        }

        [Test]
        public void ClockwiseThenCounterClockwise_CancelOut()
        {
            // Net zero, so a directional bumper keeps its starting orientation and the beam passes straight through it.
            SimulationResult r = TestUtil.Run(
                ". E . . .",
                ". R . . .",
                ". r . . .",
                ". Dtl . . .",
                ". . . . .");
            AssertExits(r, new Pos(4, 1));
            Assert.AreEqual(0, r.Rotations);
        }

        [Test]
        public void Rotator_RotatesEveryRotatableType()
        {
            var engine = new LaserEngine(TestUtil.Grid(
                ". E . . . .",
                ". R . . . .",
                ". . - Dtl a/ .",
                ". . . . . .",
                ". . . Ttl S^ .",
                ". . . . . ."));
            // Rotation happens when the beam reaches the rotator.
            engine.StepRound(); // -> (1,1) rotator
            Assert.AreEqual(1, engine.Rotations);
            Assert.AreEqual(Orientation.Vertical, engine.CurrentOrientation(new Pos(2, 2)));
            Assert.AreEqual(Orientation.TopRight, engine.CurrentOrientation(new Pos(2, 3)));
            Assert.AreEqual(Orientation.DownRight, engine.CurrentOrientation(new Pos(2, 4)));
            Assert.AreEqual(Orientation.TopRight, engine.CurrentOrientation(new Pos(4, 3)));
            Assert.AreEqual(Orientation.SplitterRight, engine.CurrentOrientation(new Pos(4, 4)));
        }

        [Test]
        public void Rotator_LeavesNonRotatableObjectsAlone()
        {
            var engine = new LaserEngine(TestUtil.Grid(
                ". E . . .",
                ". R . . .",
                ". # t0 . .",
                ". . . t0 .",
                ". . . . ."));
            engine.StepRound();
            Assert.AreEqual(Orientation.None, engine.CurrentOrientation(new Pos(2, 1)));
            Assert.AreEqual(Orientation.None, engine.CurrentOrientation(new Pos(2, 2)));
        }

        [Test]
        public void Splitter_CreatesTwoBeamsWithTwoExits()
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . S^ . .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(2, 0), new Pos(2, 4));
            Assert.IsTrue(r.HasSplit);
            Assert.AreEqual(3, r.Beams.Count);
            Assert.AreEqual(2, r.LeafBeams.Count);
            Assert.AreEqual(BeamEnd.Split, r.Beams[0].End);
            Assert.AreEqual(0, r.Beams[1].ParentId);
            Assert.AreEqual(0, r.Beams[2].ParentId);

            List<List<Pos>> paths = r.GetFullPositionPaths();
            CollectionAssert.AreEqual(
                new[] { new Pos(0, 2), new Pos(1, 2), new Pos(2, 2), new Pos(2, 1), new Pos(2, 0) }, paths[0]);
            CollectionAssert.AreEqual(
                new[] { new Pos(0, 2), new Pos(1, 2), new Pos(2, 2), new Pos(2, 3), new Pos(2, 4) }, paths[1]);
        }

        [Test]
        public void Splitter_HorizontalArrivalSplitsUpAndDown()
        {
            SimulationResult r = TestUtil.Run(
                ". . . . .",
                ". . . . .",
                "E . S> . .",
                ". . . . .",
                ". . . . .");
            AssertExits(r, new Pos(0, 2), new Pos(4, 2));
        }

        [Test]
        public void Splitter_HitTwice_IsInvalid()
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". / S^ . .",
                ". \\ / . .",
                ". . . . .");
            Assert.IsFalse(r.IsValid);
            StringAssert.Contains("splitter", r.Failure);
            Assert.AreEqual(BeamEnd.SplitterReused, r.Beams[1].End);
            Assert.AreEqual(BeamEnd.ReachedEdge, r.Beams[2].End);
        }

        [Test]
        public void Splitter_BeamsTakeTurns_PrimaryFirst()
        {
            // Both beams hit a rotator on their first step. The primary beam acts first, so it sees 0 prior
            // rotations and the secondary sees 1.
            SimulationResult r = TestUtil.Run(
                ". . . E . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . R S^ R . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .");
            AssertExits(r, new Pos(3, 0), new Pos(3, 6));
            Assert.AreEqual(2, r.Rotations);
            Assert.AreEqual(0, r.Beams[1].Steps[0].RotationsBefore);
            Assert.AreEqual(1, r.Beams[2].Steps[0].RotationsBefore);
        }

        [Test]
        public void TriangleBumper_DeflectsOrBouncesBack()
        {
            // Top-left triangle: a beam moving up hits the diagonal and turns right.
            AssertExits(TestUtil.Run(
                ". . . . .",
                ". . . . .",
                ". . Ttl . .",
                ". . . . .",
                ". . E . ."), new Pos(2, 4));

            // A beam moving down hits the flat top side and bounces straight back out the entry.
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . Ttl . .",
                ". . . . .",
                ". . . . .");
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, r.Beams[0].End);
        }

        [Test]
        public void DirectionalBumper_PassesOneWayAndDeflectsTheOther()
        {
            AssertExits(TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . Dtl . .",
                ". . . . .",
                ". . . . ."), new Pos(4, 2));

            AssertExits(TestUtil.Run(
                ". . . . .",
                ". . . . .",
                ". . Dtl . .",
                ". . . . .",
                ". . E . ."), new Pos(2, 4));
        }

        [Test]
        public void Looping_IsCaughtByTheStepLimit()
        {
            // A directional bumper lets the beam join a cycle it can never leave.
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". Dtl . \\ .",
                ". . . . .",
                ". \\ . / .",
                ". . . . .");
            SimulationResult r = LaserSimulator.Simulate(grid, 200);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual(BeamEnd.StepLimit, r.Beams[0].End);
            StringAssert.Contains("loop", r.Failure);
        }

        [Test]
        public void Simulation_IsDeterministicAndDoesNotMutateTheGrid()
        {
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . . .",
                ". R . . . .",
                ". a/ . . . .",
                ". . . . \\ .",
                ". . . . . .",
                ". . . . . .");
            string before = grid.ToString();
            SimulationResult a = LaserSimulator.Simulate(grid);
            SimulationResult b = LaserSimulator.Simulate(grid);
            Assert.AreEqual(before, grid.ToString());
            Assert.AreEqual(a.ToString(), b.ToString());
            CollectionAssert.AreEqual(TestUtil.Positions(a.Beams[0].Steps), TestUtil.Positions(b.Beams[0].Steps));
        }

        [Test]
        public void Engine_StepByStep_MatchesRunToCompletion()
        {
            PuzzleGrid grid = TestUtil.Grid(
                ". . E . .",
                ". . . . .",
                ". . S^ . .",
                ". . . . .",
                ". . . . .");
            var engine = new LaserEngine(grid);
            int rounds = 0;
            while (!engine.IsFinished)
            {
                engine.StepRound();
                rounds++;
                Assert.Less(rounds, 50);
            }
            SimulationResult stepped = engine.GetResult();
            SimulationResult direct = LaserSimulator.Simulate(grid);
            Assert.AreEqual(direct.ToString(), stepped.ToString());
        }

        [Test]
        public void Engine_RejectsSteppingAnEndedBeam_AndBadLimits()
        {
            var engine = new LaserEngine(TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . ."));
            SimulationResult r = engine.RunToCompletion();
            Assert.IsTrue(r.IsValid);
            Assert.Throws<InvalidOperationException>(() => engine.Step(engine.Beams[0]));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LaserEngine(TestUtil.Grid(
                ". E . . .", ". . . . .", ". . . . .", ". . . . .", ". . . . ."), 0));
            Assert.Throws<ArgumentNullException>(() => LaserSimulator.Simulate(null));
        }

        [Test]
        public void ObjectHits_CountsOnlyObjects()
        {
            SimulationResult r = TestUtil.Run(
                ". . E . .",
                ". . . . .",
                ". . \\ . .",
                ". . . . .",
                ". . . . .");
            Assert.AreEqual(1, r.Beams[0].ObjectHits);
        }
    }
}
