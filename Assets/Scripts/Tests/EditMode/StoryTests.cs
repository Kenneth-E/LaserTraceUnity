using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class GridTextTests
    {
        [Test]
        public void EveryToken_RoundTrips()
        {
            foreach (string token in GridText.AllTokens)
            {
                Cell cell;
                Assert.IsTrue(GridText.TryParseToken(token, out cell), token);
                Assert.AreEqual(token, GridText.Token(cell), "round trip of " + token);
            }
        }

        [Test]
        public void Parse_And_Format_AreInverses()
        {
            string[] rows =
            {
                ". E . . .",
                ". t1 Dtl \\ .",
                ". R # S> .",
                ". Tbr - t1 .",
                ". . X . ."
            };
            PuzzleGrid grid = GridText.Parse(rows);
            CollectionAssert.AreEqual(rows, GridText.Format(grid));
            Assert.AreEqual(CellType.Teleporter, grid[1, 1].Type);
            Assert.AreEqual(1, grid[1, 1].TeleporterIndex);
            Assert.AreEqual(Orientation.SplitterRight, grid[2, 3].Orientation);
            Assert.AreEqual(CellType.Exit, grid[4, 2].Type);
        }

        [Test]
        public void Parse_ToleratesExtraSpacing()
        {
            PuzzleGrid grid = GridText.Parse(new[] { "  .  E   . ", ".\t.\t.", ". . ." });
            Assert.AreEqual(new Pos(0, 1), grid.Entry);
        }

        [Test]
        public void Parse_ReportsProblemsClearly()
        {
            FormatException ex = Assert.Throws<FormatException>(() => GridText.Parse(new[] { ". E .", ". ? .", ". . ." }));
            StringAssert.Contains("Row 1, column 1", ex.Message);
            StringAssert.Contains("?", ex.Message);
            Assert.Throws<FormatException>(() => GridText.Parse(new[] { ". E .", ". .", ". . ." }), "ragged");
            Assert.Throws<FormatException>(() => GridText.Parse(new string[0]));
            Assert.Throws<FormatException>(() => GridText.Parse(null));
        }

        [Test]
        public void Blank_HasAnEntryAtTheTop()
        {
            string[] rows = GridText.Blank(6);
            Assert.AreEqual(6, rows.Length);
            PuzzleGrid grid = GridText.Parse(rows);
            Assert.AreEqual(new Pos(0, 3), grid.Entry);
            Assert.AreEqual(0, grid.CountObjects());
            Assert.Throws<ArgumentOutOfRangeException>(() => GridText.Blank(2));
        }
    }

    public class RouteSolverTests
    {
        [Test]
        public void FindsTheFewestTaps()
        {
            // Two bumpers, both one tap from right; the corner piece needs three clockwise taps (one anticlockwise turn).
            PuzzleGrid start = GridText.Parse(new[]
            {
                ". E . . .",
                ". . . . .",
                ". / . . X",
                ". . . . .",
                ". . . . ."
            });
            RouteSolution s = RouteSolver.Solve(start, new[] { new Pos(2, 4) });
            Assert.IsNotNull(s);
            Assert.AreEqual(1, s.Taps);
            CollectionAssert.AreEqual(new[] { new Pos(2, 1) }, s.Changed);
            Assert.AreEqual(Orientation.DownRight, s.Grid[2, 1].Orientation);
        }

        [Test]
        public void CornerPieces_CountClockwiseTaps()
        {
            // Directional bumper must end up bottom-left (Down -> Right). From top-left that is three clockwise taps.
            PuzzleGrid start = GridText.Parse(new[]
            {
                ". E . . .",
                ". . . . .",
                ". Dtl . . X",
                ". . . . .",
                ". . . . ."
            });
            RouteSolution s = RouteSolver.Solve(start, new[] { new Pos(2, 4) });
            Assert.IsNotNull(s);
            Assert.AreEqual(Orientation.BottomLeft, s.Grid[2, 1].Orientation);
            Assert.AreEqual(3, s.Taps);
        }

        [Test]
        public void PrefersTheCheapestOfSeveralSolutions()
        {
            // Target (2,4): flipping the first mirror alone works (1 tap). Leaving it and fixing two later pieces would cost more.
            PuzzleGrid start = GridText.Parse(new[]
            {
                ". E . . . .",
                ". . . . . .",
                ". / . . . X",
                ". . . . . .",
                ". . . . . .",
                ". . . . . ."
            });
            RouteSolution s = RouteSolver.Solve(start, new[] { new Pos(2, 5) });
            Assert.AreEqual(1, s.Taps);
        }

        [Test]
        public void ReturnsNullWhenUnsolvable()
        {
            PuzzleGrid start = GridText.Parse(new[]
            {
                ". E . . .",
                ". . . . .",
                ". / . . .",
                ". . . . .",
                ". . . . X"
            });
            Assert.IsNull(RouteSolver.Solve(start, new[] { new Pos(4, 4) }), "a corner is never reachable");
            Assert.IsNull(RouteSolver.Solve(start, new[] { new Pos(0, 3) }), "nothing can send the laser back up there");
        }

        [Test]
        public void AlreadySolved_IsZeroTaps()
        {
            PuzzleGrid start = GridText.Parse(new[] { ". E . . .", ". . . . .", ". \\ . . .", ". . . . .", ". . . . ." });
            RouteSolution s = RouteSolver.Solve(start, new[] { new Pos(2, 4) });
            Assert.AreEqual(0, s.Taps);
            Assert.IsEmpty(s.Changed);
        }

        [Test]
        public void RefusesHugeSearchSpaces()
        {
            PuzzleGrid start = GridText.Parse(new[]
            {
                ". E . . . .",
                ". Dtl Dtl Dtl Dtl .",
                ". Dtl Dtl Dtl Dtl .",
                ". Dtl Dtl Dtl Dtl .",
                ". Dtl Dtl Dtl Dtl .",
                ". . . . . ."
            });
            Assert.AreEqual(1L << 32, RouteSolver.CountArrangements(start));
            Assert.Throws<InvalidOperationException>(() => RouteSolver.Solve(start, new[] { new Pos(5, 2) }));
        }

        [Test]
        public void Guards()
        {
            PuzzleGrid g = GridText.Parse(new[] { ". E .", ". . .", ". . ." });
            Assert.Throws<ArgumentNullException>(() => RouteSolver.Solve(null, new[] { new Pos(2, 1) }));
            Assert.Throws<ArgumentException>(() => RouteSolver.Solve(g, new Pos[0]));
        }
    }

    public class StoryPanelSpecTests
    {
        private static StoryPanelSpec Spec(StoryPanelKind kind, params string[] rows)
        {
            return new StoryPanelSpec(kind, rows);
        }

        [Test]
        public void Predict_ReportsTheExitAndTrace()
        {
            StoryPanelValidation v = Spec(StoryPanelKind.Predict, ". E . . .", ". . . . .", ". \\ . . .", ". . . . .", ". . . . .").Validate();
            Assert.IsTrue(v.IsValid, v.ToString());
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, v.Exits);
            Assert.IsNotNull(v.Trace);
            Assert.AreEqual(0, v.Par);
        }

        [Test]
        public void Predict_WarnsAboutUselessX_AndStripsIt()
        {
            StoryPanelSpec spec = Spec(StoryPanelKind.Predict, ". E . . .", ". . . . .", ". . . . .", ". . . . .", ". X . . .");
            StoryPanelValidation v = spec.Validate();
            Assert.IsTrue(v.IsValid);
            Assert.AreEqual(1, v.Warnings.Count);
            Puzzle puzzle = spec.CreatePredict();
            Assert.AreEqual(0, puzzle.Grid.Count(CellType.Exit), "markers never reach the player");
            CollectionAssert.AreEqual(new[] { new Pos(4, 1) }, puzzle.Exits);
        }

        [Test]
        public void Predict_RejectsBrokenBoards()
        {
            Assert.IsFalse(Spec(StoryPanelKind.Predict, ". E . . .", ". . . . .", ". - . . .", ". . . . .", ". . . . .").Validate().IsValid, "laser returns to the entry");
            Assert.IsFalse(Spec(StoryPanelKind.Predict, ". . . . .", ". . . . .", ". . . . .", ". . . . .", ". . . . .").Validate().IsValid, "no entry");
            Assert.IsFalse(Spec(StoryPanelKind.Predict, ". E . . .", ". t0 . . .", ". . . . .", ". . . . .", ". . . . .").Validate().IsValid, "unpaired teleporter");
            Assert.IsFalse(Spec(StoryPanelKind.Predict, ". E . .", ". . .").Validate().IsValid, "malformed rows");
            Assert.IsFalse(Spec(StoryPanelKind.Predict, ". E . . .", ". . . . .", ". . . . /", ". . . . .", ". . . . .").Validate().IsValid, "object on the edge");
        }

        [Test]
        public void Route_ComputesParAndTheSolution()
        {
            StoryPanelSpec spec = Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . / . X", ". . . . .", ". . . . .");
            StoryPanelValidation v = spec.Validate();
            Assert.IsTrue(v.IsValid, v.ToString());
            Assert.AreEqual(1, v.Par);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, v.Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 2) }, v.PiecesToTurn);

            RoutePuzzle puzzle = spec.CreateRoute();
            Assert.AreEqual(1, puzzle.Par);
            var round = new RouteRound(puzzle);
            round.Rotate(new Pos(2, 2));
            round.Fire();
            Assert.IsTrue(round.IsSolved);
            Assert.AreEqual(3, round.Stars);
        }

        [Test]
        public void Route_RejectsMissingTargetsUnsolvableAndAlreadySolved()
        {
            Assert.IsFalse(Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . / . .", ". . . . .", ". . . . .").Validate().IsValid, "no X");
            Assert.IsFalse(Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . . . X", ". . . . .", ". . . . .").Validate().IsValid, "nothing to rotate");
            Assert.IsFalse(Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . / . .", ". . . . .", ". X . . .").Validate().IsValid, "unreachable target");
            Assert.IsFalse(Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . \\ . X", ". . . . .", ". . . . .").Validate().IsValid, "already solved");
            Assert.IsFalse(Spec(StoryPanelKind.Route, ". . E . .", ". . . . .", ". . / . .", ". . . . .", ". . . . X").Validate().IsValid, "X in a corner");
        }

        [Test]
        public void CreatingTheWrongKind_Throws()
        {
            StoryPanelSpec predict = Spec(StoryPanelKind.Predict, ". E . . .", ". . . . .", ". . . . .", ". . . . .", ". . . . .");
            Assert.Throws<InvalidOperationException>(() => predict.CreateRoute());
            StoryPanelSpec broken = Spec(StoryPanelKind.Predict, ". . . . .", ". . . . .", ". . . . .", ". . . . .", ". . . . .");
            Assert.Throws<InvalidOperationException>(() => broken.CreatePredict());
        }

        [Test]
        public void StarterContent_IsValid_WithUniqueIds_AndTheIntendedDifficulty()
        {
            var ids = new HashSet<string>();
            foreach (StoryStarterPanel panel in StoryStarter.Panels)
            {
                Assert.IsTrue(ids.Add(panel.Id), "duplicate id " + panel.Id);
                StoryPanelValidation v = panel.ToSpec().Validate();
                Assert.IsTrue(v.IsValid, panel.Id + ": " + v);
                Assert.IsEmpty(v.Warnings, panel.Id + " warnings");
                if (panel.Kind != StoryPanelKind.Predict) Assert.Greater(v.Par, 0, panel.Id);
            }

            // The designed answers.
            Func<string, StoryPanelValidation> check = id =>
            {
                foreach (StoryStarterPanel p in StoryStarter.Panels) if (p.Id == id) return p.ToSpec().Validate();
                throw new ArgumentException(id);
            };
            CollectionAssert.AreEqual(new[] { new Pos(4, 2) }, check("E1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 2) }, check("M1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3) }, check("M2").Exits);
            Assert.AreEqual(1, check("M3").Par);
            Assert.AreEqual(2, check("M4").Par);
            CollectionAssert.AreEqual(new[] { new Pos(4, 0) }, check("M5").Exits);
            Assert.AreEqual(3, check("M6").Par);

            // The Relay, Clockwork and Prism Tower arcs (hand-traced by the level ideator, checked here against the real engine).
            CollectionAssert.AreEqual(new[] { new Pos(3, 4) }, check("R1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("R2").Exits);
            Assert.AreEqual(2, check("R3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(3, 0) }, check("R4").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(3, 0) }, check("C1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3) }, check("C2").Exits);
            Assert.AreEqual(2, check("C3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, check("C4").Exits);
            StoryPanelValidation f1 = check("F1");
            CollectionAssert.AreEqual(new[] { new Pos(0, 3), new Pos(3, 0), new Pos(4, 5), new Pos(5, 1) }, f1.Exits);
            Assert.AreEqual(1, f1.Par);

            // Prism Tower arc (ideas PM1-PM4; F1 above is PM5).
            CollectionAssert.AreEqual(new[] { new Pos(4, 0) }, check("P1").Exits);
            Assert.AreEqual(1, check("P2").Par);
            CollectionAssert.AreEqual(new[] { new Pos(0, 2) }, check("P2").Exits);
            Assert.AreEqual(1, check("P3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(1, 0) }, check("P3").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 2) }, check("P4").Exits);

            // Tutorial Annex (ideas BA1-BC3).
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("T1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3) }, check("T2").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(4, 1) }, check("T3").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("T4").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("T5").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 1) }, check("T6").Exits);
            Assert.AreEqual(1, check("T7").Par);
            Assert.AreEqual(1, check("T8").Par);
            Assert.AreEqual(2, check("T9").Par);

            // Vault II (ideas VB1-VB4).
            CollectionAssert.AreEqual(new[] { new Pos(6, 3) }, check("W1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(5, 0) }, check("W2").Exits);
            Assert.AreEqual(1, check("W3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(0, 5) }, check("W4").Exits);

            // Branch ramp (ideas BN1, BN2): exits in reading order, one tap each.
            StoryPanelValidation b1 = check("B1");
            CollectionAssert.AreEqual(new[] { new Pos(1, 4), new Pos(4, 1) }, b1.Exits);   // right edge (east door), bottom edge (south door)
            Assert.AreEqual(1, b1.Par);
            StoryPanelValidation b2 = check("B2");
            CollectionAssert.AreEqual(new[] { new Pos(1, 5), new Pos(4, 5) }, b2.Exits);   // upper right (Relay door above), lower right (Clockwork door below)
            Assert.AreEqual(1, b2.Par);

            // Annex wing: Sleepers (AS1-AS4), One-Way Glass (DW1-DW5), Echoes (EC1-EC5), Cog and Wedge (CR1-CR4), Mirror Garden (MG1-MG4).
            CollectionAssert.AreEqual(new[] { new Pos(4, 2) }, check("S1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, check("S2").Exits);
            Assert.AreEqual(1, check("S3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(3, 0) }, check("S4").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("D1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 2) }, check("D2").Exits);
            Assert.AreEqual(3, check("D3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(3, 0) }, check("D4").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 2) }, check("D5").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(1, 4) }, check("K1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(1, 0) }, check("K2").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3) }, check("K3").Exits);
            Assert.AreEqual(1, check("K4").Par);
            CollectionAssert.AreEqual(new[] { new Pos(4, 3) }, check("K5").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, check("Q1").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("Q2").Exits);
            Assert.AreEqual(1, check("Q3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(4, 3) }, check("Q4").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(5, 2) }, check("G1").Exits);
            Assert.AreEqual(1, check("G2").Par);
            Assert.AreEqual(2, check("G3").Par);
            StoryPanelValidation g4 = check("G4");
            CollectionAssert.AreEqual(new[] { new Pos(1, 0), new Pos(4, 5), new Pos(5, 1) }, g4.Exits);
            Assert.AreEqual(1, g4.Par);

            // The Hub's branch panel: three exits in reading order, cheapest answer is one tap.
            StoryPanelValidation h1 = check("H1");
            CollectionAssert.AreEqual(new[] { new Pos(2, 5), new Pos(4, 0), new Pos(5, 3) }, h1.Exits);   // east (right edge), west (left edge), vault (bottom edge)
            Assert.AreEqual(1, h1.Par);

            // Progression micro-primers (Hub onboarding, Wall/Sleeper falsifier, Pipe pass, Wedge/Counter-Cog, Splitter & Non-Convex Cutouts).
            CollectionAssert.AreEqual(new[] { new Pos(1, 3) }, check("HB1").Exits);
            Assert.AreEqual(1, check("HB2").Par);
            StoryPanelValidation hb3 = check("HB3");
            CollectionAssert.AreEqual(new[] { new Pos(1, 3), new Pos(2, 0) }, hb3.Exits);
            Assert.AreEqual(1, hb3.Par);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, check("C0").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(4, 2) }, check("S1B").Exits);
            Assert.AreEqual(1, check("K0").Par);
            Assert.AreEqual(1, check("TW1").Par);
            CollectionAssert.AreEqual(new[] { new Pos(1, 4) }, check("TW2").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, check("CR0").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(2, 0), new Pos(2, 4) }, check("SP1").Exits);
            Assert.AreEqual(1, check("SP2").Par);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3), new Pos(4, 1) }, check("SP2").Exits);
            Assert.AreEqual(1, check("SP3").Par);
            CollectionAssert.AreEqual(new[] { new Pos(0, 3), new Pos(2, 0) }, check("SP3").Exits);
            CollectionAssert.AreEqual(new[] { new Pos(1, 3) }, check("NC1").Exits);
            Assert.AreEqual(1, check("NC2").Par);
            CollectionAssert.AreEqual(new[] { new Pos(3, 2) }, check("NC2").Exits);
        }

        [Test]
        public void TutorialPrimers_FalsifyNaiveGuesses_AndIsolateEachMechanic()
        {
            Func<string, StoryPanelSpec> specOf = id =>
            {
                foreach (StoryStarterPanel p in StoryStarter.Panels) if (p.Id == id) return p.ToSpec();
                throw new ArgumentException("Unknown starter panel: " + id);
            };

            // 1. HB3 (4x4 pure-mirror Branch intro): 0 taps misses all exits; exit 0 and exit 1 are each reachable in 1 tap.
            RoutePuzzle hb3 = specOf("HB3").CreateRoute();
            Assert.IsTrue(hb3.AnyTarget, "HB3 is a Branch (OR) puzzle");
            CollectionAssert.AreEqual(new[] { new Pos(1, 3), new Pos(2, 0) }, hb3.Targets);

            var hb3Zero = new RouteRound(hb3);
            SimulationResult hb3ZeroShot = hb3Zero.Fire();
            Assert.IsTrue(hb3ZeroShot.IsValid);
            Assert.IsFalse(hb3Zero.IsSolved, "HB3 at 0 taps exits through unmarked (0,1)");
            Assert.AreEqual(-1, hb3Zero.ChosenTarget);

            var hb3ToExit0 = new RouteRound(hb3);
            Assert.IsTrue(hb3ToExit0.Rotate(new Pos(1, 2)));
            hb3ToExit0.Fire();
            Assert.IsTrue(hb3ToExit0.IsSolved, "HB3 reaches exit 0 in 1 tap");
            Assert.AreEqual(1, hb3ToExit0.Moves);
            Assert.AreEqual(0, hb3ToExit0.ChosenTarget);

            var hb3ToExit1 = new RouteRound(hb3);
            Assert.IsTrue(hb3ToExit1.Rotate(new Pos(1, 1)));
            hb3ToExit1.Fire();
            Assert.IsTrue(hb3ToExit1.IsSolved, "HB3 reaches exit 1 in 1 tap");
            Assert.AreEqual(1, hb3ToExit1.Moves);
            Assert.AreEqual(1, hb3ToExit1.ChosenTarget);

            // 2. K0 (Echoes tunnel primer): 0 taps bounces 180 deg off flat side of '-' back into entry; 1 tap turns '-' -> '|' to glide through.
            var k0 = new RouteRound(specOf("K0").CreateRoute());
            SimulationResult k0Zero = k0.Fire();
            Assert.IsFalse(k0Zero.IsValid, "K0 at 0 taps must fail by returning to entry");
            Assert.IsFalse(k0.IsSolved);
            Assert.AreEqual(1, k0Zero.LeafBeams.Count);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, k0Zero.LeafBeams[0].End);
            Assert.IsTrue(k0.Rotate(new Pos(1, 1)));
            SimulationResult k0Solved = k0.Fire();
            Assert.IsTrue(k0Solved.IsValid);
            Assert.IsTrue(k0.IsSolved, "K0 solves in 1 tap once tunnel aligns axially");

            // 3. TW1 (TriangleBumper flat vs diagonal primer): 0 taps bounces 180 deg off flat bottom of Tbl back into entry; 1 tap -> Ttl diagonal.
            var tw1 = new RouteRound(specOf("TW1").CreateRoute());
            SimulationResult tw1Zero = tw1.Fire();
            Assert.IsFalse(tw1Zero.IsValid, "TW1 at 0 taps must fail by bouncing 180 deg off flat wedge face back into entry");
            Assert.IsFalse(tw1.IsSolved);
            Assert.AreEqual(1, tw1Zero.LeafBeams.Count);
            Assert.AreEqual(BeamEnd.ReturnedToEntry, tw1Zero.LeafBeams[0].End);
            Assert.IsTrue(tw1.Rotate(new Pos(1, 1)));
            SimulationResult tw1Solved = tw1.Fire();
            Assert.IsTrue(tw1Solved.IsValid);
            Assert.IsTrue(tw1.IsSolved, "TW1 solves in 1 tap on Ttl diagonal");

            // 4. SP2 (Splitter dual-target AND Route primer): 0 taps is a valid split that hits ONLY 1 of 2 X targets (and therefore fails!).
            var sp2 = new RouteRound(specOf("SP2").CreateRoute());
            Assert.IsFalse(sp2.Puzzle.AnyTarget, "SP2 is a Route (AND) puzzle requiring both X targets");
            Assert.AreEqual(2, sp2.Puzzle.Targets.Count);
            SimulationResult sp2Zero = sp2.Fire();
            Assert.IsTrue(sp2Zero.IsValid, "SP2 at 0 taps exits cleanly without overloading");
            Assert.AreEqual(2, sp2Zero.Exits.Count);
            int sp2ZeroTargetHits = 0;
            foreach (Pos exit in sp2Zero.Exits)
                for (int i = 0; i < sp2.Puzzle.Targets.Count; i++)
                    if (sp2.Puzzle.Targets[i] == exit) sp2ZeroTargetHits++;
            Assert.AreEqual(1, sp2ZeroTargetHits, "SP2 at 0 taps hits exactly 1 of the 2 required X targets");
            Assert.IsFalse(sp2.IsSolved, "hitting 1 of 2 targets must NOT solve a Route panel");
            Assert.IsTrue(sp2.Rotate(new Pos(2, 3)));
            sp2.Fire();
            Assert.IsTrue(sp2.IsSolved, "SP2 solves in 1 tap when both branches hit their X targets simultaneously");

            // 5. SP3 (Splitter overload primer): 0 taps loops the right branch back into S^ and triggers BeamEnd.SplitterReused.
            var sp3 = new RouteRound(specOf("SP3").CreateRoute());
            SimulationResult sp3Zero = sp3.Fire();
            Assert.IsFalse(sp3Zero.IsValid, "SP3 at 0 taps must fail due to splitter reuse");
            Assert.IsFalse(sp3.IsSolved);
            bool sawSplitterReused = false;
            foreach (Beam leaf in sp3Zero.LeafBeams)
                if (leaf.End == BeamEnd.SplitterReused) sawSplitterReused = true;
            Assert.IsTrue(sawSplitterReused, "SP3 at 0 taps must report BeamEnd.SplitterReused");
            Assert.IsTrue(sp3.Rotate(new Pos(2, 3)));
            sp3.Fire();
            Assert.IsTrue(sp3.IsSolved, "SP3 solves in 1 tap once the loop back into S^ is broken");

            // 6. Predict micro-primers falsify naive mental models (C0 rotator, S1B wall+sleeper wake, TW2 glass vs steel, CR0 counter-cog, NC1/NC2 inner edges).
            Puzzle c0 = specOf("C0").CreatePredict();
            Assert.AreEqual(1, c0.Solution.Rotations, "C0 triggers clockwise rotator before hitting mirror");
            CollectionAssert.AreEqual(new[] { new Pos(2, 0) }, c0.Exits, "C0 exits left (falsifies unrotated '\\' exiting right)");

            Puzzle s1b = specOf("S1B").CreatePredict();
            CollectionAssert.AreEqual(new[] { new Pos(4, 2) }, s1b.Exits, "S1B bounces 180 deg off '#' and deflects Down off newly woken 'a/'");

            Puzzle tw2 = specOf("TW2").CreatePredict();
            CollectionAssert.AreEqual(new[] { new Pos(1, 4) }, tw2.Exits, "TW2 contrasts Dtl window pass-through with Ttl flat 180 deg bounce");

            Puzzle cr0 = specOf("CR0").CreatePredict();
            Assert.AreEqual(-1, cr0.Solution.Rotations, "CR0 triggers counter-clockwise rotator (-1 quarter turn)");
            CollectionAssert.AreEqual(new[] { new Pos(2, 4) }, cr0.Exits, "CR0 turns Dtl -> Dbl -> Right (contrasting clockwise R -> Dtr -> straight Down)");

            Puzzle nc1 = specOf("NC1").CreatePredict();
            Assert.IsTrue(nc1.Grid.IsEdge(new Pos(1, 3)) && !nc1.Grid.IsCorner(new Pos(1, 3)), "NC1 void notch creates selectable inner edge at (1,3)");
            RoutePuzzle nc2 = specOf("NC2").CreateRoute();
            Assert.IsTrue(nc2.Start.IsEdge(new Pos(3, 2)) && !nc2.Start.IsCorner(new Pos(3, 2)), "NC2 center void creates inner courtyard-rim target at (3,2)");
        }
    }

    public class BranchPanelTests
    {
        private static StoryPanelSpec H1()
        {
            foreach (StoryStarterPanel p in StoryStarter.Panels) if (p.Id == "H1") return p.ToSpec();
            throw new ArgumentException("H1");
        }

        private static StoryPanelSpec Spec(params string[] rows)
        {
            return new StoryPanelSpec(StoryPanelKind.Branch, rows);
        }

        [Test]
        public void AnyOneExitSolves_AndTheChosenOneIsReported()
        {
            RoutePuzzle puzzle = H1().CreateRoute();
            Assert.IsTrue(puzzle.AnyTarget);

            var toEast = new RouteRound(puzzle);
            toEast.Rotate(new Pos(2, 2));
            toEast.Fire();
            Assert.IsTrue(toEast.IsSolved);
            Assert.AreEqual(0, toEast.ChosenTarget);

            var toVault = new RouteRound(puzzle);
            toVault.Rotate(new Pos(2, 1));
            toVault.Fire();
            Assert.IsTrue(toVault.IsSolved);
            Assert.AreEqual(2, toVault.ChosenTarget);

            var toWest = new RouteRound(puzzle);
            toWest.Rotate(new Pos(2, 1));
            toWest.Rotate(new Pos(4, 1));
            toWest.Fire();
            Assert.IsTrue(toWest.IsSolved);
            Assert.AreEqual(1, toWest.ChosenTarget);
        }

        [Test]
        public void MissingEveryExit_DoesNotSolve()
        {
            var round = new RouteRound(H1().CreateRoute());
            round.Fire(); // as authored the beam leaves through an unmarked edge cell
            Assert.IsFalse(round.IsSolved);
            Assert.AreEqual(-1, round.ChosenTarget);
        }

        [Test]
        public void RouteStillNeedsEveryTarget()
        {
            RoutePuzzle route = new StoryPanelSpec(StoryPanelKind.Route, new[] { ". . E . .", ". . . . .", ". . / . X", ". . . . .", ". . . . ." }).CreateRoute();
            Assert.IsFalse(route.AnyTarget);
        }

        [Test]
        public void Validation_RejectsBadBranchPanels()
        {
            Assert.IsFalse(Spec(". . E . .", ". . . . .", ". . / . X", ". . . . .", ". . . . .").Validate().IsValid, "only one X");
            Assert.IsFalse(Spec(". . E . .", ". . . . .", ". . / . X", "X . . . .", ". . . . .").Validate().IsValid, "second X cannot be reached");
            Assert.IsFalse(Spec(". . E . .", ". . . . .", ". . \\ . X", ". . . . .", ". X . . .").Validate().IsValid, "already solved (or unreachable)");
            Assert.IsFalse(Spec(". . E . .", ". . . . .", ". . . . .", ". . . . .", ". . . . .").Validate().IsValid, "nothing to turn");
        }

        [Test]
        public void ChoicesBestAndVisitedRooms_PersistAndReset()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            progress.StartNewStory();
            Assert.AreEqual(-1, progress.GetStoryChoice("H1"));
            progress.SolveStoryPanel("H1");
            progress.SetStoryChoice("H1", 2);
            Assert.IsTrue(progress.RecordStoryBest("E1", 3));
            Assert.IsFalse(progress.RecordStoryBest("E1", 3), "not an improvement");
            Assert.IsTrue(progress.RecordStoryBest("E1", 1));
            Assert.IsFalse(progress.RecordStoryBest("E1", 0), "zero is ignored");
            Assert.IsTrue(progress.VisitStoryRoom("hub"));
            Assert.IsFalse(progress.VisitStoryRoom("hub"));

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.AreEqual(2, reloaded.GetStoryChoice("H1"));
            Assert.AreEqual(1, reloaded.GetStoryBest("E1"));
            Assert.IsTrue(reloaded.HasVisitedStoryRoom("hub"));
            Assert.IsFalse(reloaded.HasVisitedStoryRoom("vault"));
            Assert.AreEqual(1, reloaded.StorySolvedCount);

            reloaded.StartNewStory();
            Assert.AreEqual(-1, reloaded.GetStoryChoice("H1"));
            Assert.AreEqual(0, reloaded.GetStoryBest("E1"));
            Assert.IsFalse(reloaded.HasVisitedStoryRoom("hub"));
        }

        [Test]
        public void StoryJson_IgnoresGarbageChoices()
        {
            ProgressData data = ProgressData.FromJson("{\"story\": {\"choices\": {\"A\": 1, \"B\": \"x\", \"C\": -2}, \"best\": {\"A\": 0, \"B\": 4}, \"visited\": [\"hub\", 7, \"\"]}}");
            Assert.AreEqual(1, data.StoryChoices["A"]);
            Assert.AreEqual(1, data.StoryChoices.Count);
            Assert.AreEqual(4, data.StoryBest["B"]);
            Assert.AreEqual(1, data.StoryBest.Count);
            CollectionAssert.AreEquivalent(new[] { "hub" }, data.StoryVisited);
        }
    }

    public class StoryProgressTests
    {
        [Test]
        public void SolvingAndPosition_PersistAndReset()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            Assert.IsFalse(progress.HasStory);
            Assert.IsFalse(progress.IsStorySolved("E1"));

            progress.StartNewStory();
            Assert.IsTrue(progress.HasStory);
            Assert.IsTrue(progress.SolveStoryPanel("E1"));
            Assert.IsFalse(progress.SolveStoryPanel("E1"), "already solved");
            progress.SolveStoryPanel("M1");
            progress.SaveStoryPosition(12.5, -3.25);

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.IsTrue(reloaded.HasStory);
            Assert.IsTrue(reloaded.IsStorySolved("E1"));
            Assert.IsTrue(reloaded.IsStorySolved("M1"));
            Assert.IsFalse(reloaded.IsStorySolved("M2"));
            Assert.IsTrue(reloaded.Data.StoryHasPosition);
            Assert.AreEqual(12.5, reloaded.Data.StoryX, 1e-9);
            Assert.AreEqual(-3.25, reloaded.Data.StoryY, 1e-9);

            reloaded.RecordRouteResult(1, 3);
            reloaded.StartNewStory();
            Assert.IsFalse(reloaded.IsStorySolved("E1"));
            Assert.IsFalse(reloaded.Data.StoryHasPosition);
            Assert.AreEqual(3, reloaded.GetRouteStars(1), "a new story keeps other progress");
        }

        [Test]
        public void StoryJson_IgnoresGarbage()
        {
            ProgressData data = ProgressData.FromJson("{\"story\": {\"started\": true, \"solved\": [\"A\", 3, \"\", \"B\"], \"x\": \"far\"}}");
            Assert.IsTrue(data.StoryStarted);
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, data.StorySolved);
            Assert.IsFalse(data.StoryHasPosition);
        }

        [Test]
        public void Guards()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            Assert.Throws<ArgumentException>(() => progress.SolveStoryPanel(""));
            Assert.Throws<ArgumentException>(() => progress.SolveStoryPanel(null));
            Assert.IsFalse(progress.IsStorySolved(null));
        }
    }

    public class ShardProgressTests
    {
        [Test]
        public void FoundShards_PersistReset_AndIgnoreGarbage()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            progress.StartNewStory();
            Assert.AreEqual(0, progress.FoundShardCount);
            Assert.IsFalse(progress.HasFoundShard("S01"));
            Assert.IsTrue(progress.FindStoryShard("S01"));
            Assert.IsFalse(progress.FindStoryShard("S01"), "a shard can only be found once");
            progress.FindStoryShard("S07");
            Assert.AreEqual(2, progress.FoundShardCount);

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.IsTrue(reloaded.HasFoundShard("S01"));
            Assert.IsTrue(reloaded.HasFoundShard("S07"));
            Assert.IsFalse(reloaded.HasFoundShard("S02"));

            reloaded.StartNewStory();
            Assert.AreEqual(0, reloaded.FoundShardCount, "a new story forgets the shards");

            ProgressData data = ProgressData.FromJson("{\"story\": {\"found\": [\"A\", 7, \"\", \"B\"]}}");
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, data.StoryFound);
            Assert.Throws<ArgumentException>(() => reloaded.FindStoryShard(""));
        }
    }}
