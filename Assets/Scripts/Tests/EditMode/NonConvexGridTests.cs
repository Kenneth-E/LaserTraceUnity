using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class NonConvexGridTests
    {
        // ------------------------------------------------------------------ CellType.Void & GridText

        [Test]
        public void VoidCellType_HasCode14_AndIsStructural()
        {
            Assert.AreEqual(14, (int)CellType.Void);
            Assert.IsFalse(CellType.Void.IsPlaceableObject());
            Assert.IsFalse(CellType.Void.IsRotatable());
            Assert.IsFalse(RoutePuzzle.IsTappable(CellType.Void));

            Cell parsed;
            Assert.IsTrue(GridText.TryParseToken("_", out parsed));
            Assert.AreEqual(CellType.Void, parsed.Type);
            Assert.AreEqual("_", GridText.Token(Cell.Void));
            CollectionAssert.Contains(GridText.AllTokens, "_");
        }

        [Test]
        public void GridText_RoundTripsNonConvexBoard_AndToStringUsesUnderscore()
        {
            string[] rows =
            {
                ". E . _ _ _",
                ". \\ . . _ _",
                ". . . . _ _",
                ". . . / . .",
                ". . . . . .",
                ". . . X . ."
            };
            PuzzleGrid grid = GridText.Parse(rows);
            CollectionAssert.AreEqual(rows, GridText.Format(grid));
            StringAssert.Contains("_", grid.ToString());
            Assert.AreEqual(7, grid.Count(CellType.Void));
            Assert.AreEqual(2, grid.CountObjects());
        }

        // ------------------------------------------------------------------ Generalized Topology

        [Test]
        public void SquareBoard_TopologyMatchesLegacyPredicates()
        {
            PuzzleGrid grid = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . .");

            for (int r = 0; r < grid.Size; r++)
            {
                for (int c = 0; c < grid.Size; c++)
                {
                    var p = new Pos(r, c);
                    bool expectedInterior = r > 0 && r < 4 && c > 0 && c < 4;
                    bool expectedCorner = (r == 0 || r == 4) && (c == 0 || c == 4);
                    bool expectedEdge = !expectedInterior;

                    Assert.IsFalse(grid.IsVoid(p));
                    Assert.IsTrue(grid.InBoard(p));
                    Assert.AreEqual(expectedInterior, grid.IsInterior(p), "IsInterior " + p);
                    Assert.AreEqual(expectedEdge, grid.IsEdge(p), "IsEdge " + p);
                    Assert.AreEqual(expectedCorner, grid.IsCorner(p), "IsCorner " + p);
                    Assert.AreEqual(expectedEdge && !expectedCorner, grid.CanBeEntry(p), "CanBeEntry " + p);
                    if (grid.CanBeEntry(p))
                        Assert.AreEqual(PuzzleGrid.DirectionFromEdge(p, grid.Size), grid.EntryDirectionFor(p), "EntryDir " + p);
                }
            }
        }

        [Test]
        public void NonConvexLShape_DistinguishesOuterCornersInnerEntriesAndReflexExits()
        {
            // 7x7 L-shape with top-right 3x3 void cutout: r in 0..2, c in 4..6 are '_'
            // (1,3) is an inner straight edge cell (only interior neighbor is (1,2) to the Left -> valid Entry heading Left!)
            // (2,3) and (3,4) are inner reflex edge cells (each has 2 interior neighbors -> valid Exit, not Corner, not Entry!)
            // (0,3) and (3,6) are outer cutout corners (0 interior neighbors -> IsCorner == true!)
            PuzzleGrid grid = TestUtil.Grid(
                ". . . . _ _ _",
                ". \\ . E _ _ _",
                ". . . . _ _ _",
                ". / . . . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .");

            Assert.AreEqual(new Pos(1, 3), grid.Entry);
            Assert.AreEqual(Direction.Left, grid.EntryDirection);

            // Void cells
            Assert.IsTrue(grid.IsVoid(new Pos(0, 4)));
            Assert.IsFalse(grid.InBoard(new Pos(0, 4)));
            Assert.IsFalse(grid.IsEdge(new Pos(0, 4)));
            Assert.IsFalse(grid.IsCorner(new Pos(0, 4)));
            Assert.IsFalse(grid.IsInterior(new Pos(0, 4)));
            Assert.IsFalse(grid.CanBeEntry(new Pos(0, 4)));

            // Outer corners at cutout tips
            Assert.IsTrue(grid.IsCorner(new Pos(0, 3)));
            Assert.IsTrue(grid.IsCorner(new Pos(3, 6)));
            Assert.IsFalse(grid.CanBeEntry(new Pos(0, 3)));

            // Reflex corners at concavity
            Pos reflexA = new Pos(2, 3);
            Pos reflexB = new Pos(3, 4);
            Assert.IsTrue(grid.IsEdge(reflexA));
            Assert.IsFalse(grid.IsCorner(reflexA));
            Assert.AreEqual(2, grid.InteriorNeighborCount(reflexA));
            Assert.IsFalse(grid.CanBeEntry(reflexA));

            Assert.IsTrue(grid.IsEdge(reflexB));
            Assert.IsFalse(grid.IsCorner(reflexB));
            Assert.AreEqual(2, grid.InteriorNeighborCount(reflexB));
            Assert.IsFalse(grid.CanBeEntry(reflexB));

            // Inner straight edge on horizontal shelf
            Assert.IsTrue(grid.CanBeEntry(new Pos(3, 5)));
            Assert.AreEqual(Direction.Down, grid.EntryDirectionFor(new Pos(3, 5)));

            // Simulate: E at (1,3) fires Left -> '\' at (1,1) deflects Up? Wait: Left into '\' (DownRight) deflects Up to (0,1)!
            // Let's verify simulation AND verify reflex corner exit!
            Puzzle puzzle = Puzzle.Create(grid);
            CollectionAssert.AreEqual(new[] { new Pos(0, 1) }, puzzle.Exits);
            Assert.IsTrue(puzzle.IsSelectable(reflexA), "reflex corner is reachable and must be selectable");
            Assert.IsTrue(puzzle.IsSelectable(reflexB), "reflex corner is reachable and must be selectable");
            Assert.IsFalse(puzzle.IsSelectable(new Pos(0, 3)), "outer cutout corner is unreachable and not selectable");
            Assert.IsFalse(puzzle.IsSelectable(new Pos(0, 4)), "void cell is not selectable");

            // Now steer a laser directly into the reflex corner (2,3) from (2,1) going Right AND from (4,3) going Up!
            SimulationResult hitReflexFromLeft = TestUtil.Run(
                ". E . . _ _ _",
                ". . . . _ _ _",
                ". \\ . . _ _ _",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .");
            Assert.IsTrue(hitReflexFromLeft.IsValid);
            CollectionAssert.AreEqual(new[] { reflexA }, hitReflexFromLeft.Exits);

            SimulationResult hitReflexFromBottom = TestUtil.Run(
                ". . . . _ _ _",
                ". . . . _ _ _",
                ". . . . _ _ _",
                ". . . . . . .",
                "E . . / . . .",
                ". . . . . . .",
                ". . . . . . .");
            Assert.IsTrue(hitReflexFromBottom.IsValid);
            CollectionAssert.AreEqual(new[] { reflexA }, hitReflexFromBottom.Exits);

            // Placing Entry on a reflex corner must be rejected (ambiguous inward direction).
            Assert.Throws<ArgumentException>(() => TestUtil.Grid(
                ". . . . _ _ _",
                ". . . . _ _ _",
                ". . . E _ _ _",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . ."));
        }

        [Test]
        public void RingBoard_SupportsInnerCourtyardExitsAndEntries()
        {
            // 7x7 Ring with central (3,3) void: beam enters at (0,3) heading Down and exits at inner courtyard edge (2,3)!
            PuzzleGrid ring7 = TestUtil.Grid(
                ". . . E . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . _ . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .");
            Puzzle puzzle7 = Puzzle.Create(ring7);
            CollectionAssert.AreEqual(new[] { new Pos(2, 3) }, puzzle7.Exits);
            Assert.IsTrue(puzzle7.IsSelectable(new Pos(2, 3)));
            Assert.IsFalse(puzzle7.IsSelectable(new Pos(3, 3)));

            // 9x9 Ring with central 3x3 void [3..5]x[3..5]: (2,4) is an inner courtyard edge cell with unique interior neighbor (1,4) Up!
            PuzzleGrid ring9FromInside = TestUtil.Grid(
                ". . . . . . . . .",
                ". . . . \\ . . . .",
                ". . . . E . . . .",
                ". . . _ _ _ . . .",
                ". . . _ _ _ . . .",
                ". . . _ _ _ . . .",
                ". . . . . . . . .",
                ". . . . . . . . .",
                ". . . . . . . . .");
            Assert.AreEqual(Direction.Up, ring9FromInside.EntryDirection);
            SimulationResult sim9 = LaserSimulator.Simulate(ring9FromInside);
            Assert.IsTrue(sim9.IsValid);
            // Heading Up from (2,4) into '\' at (1,4) turns Left and exits at (1,0).
            CollectionAssert.AreEqual(new[] { new Pos(1, 0) }, sim9.Exits);
        }

        [Test]
        public void Constructor_RejectsBoardWithNoInteriorCells_AndValidateFlagsInnerEdgeObjects()
        {
            // 3x3 with (0,1) void makes (1,1) an edge cell, leaving 0 interior cells.
            Assert.Throws<ArgumentException>(() => TestUtil.Grid(
                ". _ .",
                "E . .",
                ". . ."));

            // Object placed on an inner edge cell adjacent to void is flagged by Validate().
            PuzzleGrid badObject = TestUtil.Grid(
                ". E . . _ _",
                ". . . / _ _",
                ". . . . . .",
                ". . . . . .",
                ". . . . . .",
                ". . . . . .");
            List<string> issues = badObject.Validate();
            Assert.AreEqual(1, issues.Count);
            StringAssert.Contains("(1,3)", issues[0]);
        }

        // ------------------------------------------------------------------ GridShape Geometry Invariants (sizes 5..12)

        [Test]
        public void EveryConcreteNonConvexShape_Sizes5To12_AllRotations_IsNonConvexConnectedAndWellFramed()
        {
            int square5 = GridShapes.CountInteriorCells(GridShape.Square, 5);
            Assert.AreEqual(9, square5);

            foreach (GridShape shape in GridShapes.ConcreteNonConvexShapes)
            {
                for (int size = 5; size <= 12; size++)
                {
                    int expectedInterior = GridShapes.CountInteriorCells(shape, size);
                    Assert.Greater(expectedInterior, 0, shape + " size " + size + " must have interior cells");
                    Assert.Less(expectedInterior, (size - 2) * (size - 2), shape + " size " + size + " must carve out interior space");

                    for (int turns = 0; turns < 4; turns++)
                    {
                        string ctx = shape + " size=" + size + " turns=" + turns;
                        bool[,] mask = GridShapes.BuildVoidMask(shape, size, turns);
                        PuzzleGrid grid = BuildEmptyGridFromMask(mask, size, ctx);

                        var interior = new HashSet<Pos>();
                        var entries = new List<Pos>();
                        int voidCount = 0;
                        for (int r = 0; r < size; r++)
                        {
                            for (int c = 0; c < size; c++)
                            {
                                var p = new Pos(r, c);
                                if (grid.IsVoid(p)) voidCount++;
                                if (grid.IsInterior(p)) interior.Add(p);
                                if (grid.CanBeEntry(p)) entries.Add(p);
                            }
                        }

                        Assert.Greater(voidCount, 0, "must have void cells: " + ctx);
                        Assert.AreEqual(expectedInterior, interior.Count, "CountInteriorCells mismatch: " + ctx);
                        Assert.GreaterOrEqual(entries.Count, 4, "must have multiple entry cells: " + ctx);

                        // 1) 4-connected single interior component
                        Assert.IsTrue(IsFourConnected(interior), "interior must be 4-connected: " + ctx);

                        // 2) Genuinely non-convex orthogonal polygon (strictly smaller than its bounding rectangle and has a 270-degree reflex corner)
                        Assert.IsTrue(IsNonConvexPolyomino(interior), "interior must be genuinely non-convex: " + ctx);

                        // 3) For Ring at size >= 7: multiply-connected (enclosed hole inside interior)
                        if (shape == GridShape.Ring && size >= 7)
                            Assert.IsTrue(HasEnclosedHole(interior, size), "Ring size >= 7 must have an enclosed interior hole: " + ctx);

                        // 4) Crisp 1-cell border frame: every InBoard cell touches at least one IsInterior cell within Chebyshev distance 1
                        for (int r = 0; r < size; r++)
                        {
                            for (int c = 0; c < size; c++)
                            {
                                var p = new Pos(r, c);
                                if (!grid.InBoard(p)) continue;
                                Assert.IsTrue(TouchesInterior8(interior, p), "orphan InBoard cell at " + p + " in " + ctx);
                            }
                        }
                    }
                }
            }
        }

        // ------------------------------------------------------------------ Procedural Generation

        [TestCase(GridShape.Cross)]
        [TestCase(GridShape.LShape)]
        [TestCase(GridShape.TShape)]
        [TestCase(GridShape.UShape)]
        [TestCase(GridShape.HShape)]
        [TestCase(GridShape.Notch)]
        [TestCase(GridShape.Ring)]
        [TestCase(GridShape.RandomNonConvex)]
        public void GridGenerator_ProducesValidConsistentPuzzles_ForEveryNonConvexShape(GridShape shape)
        {
            foreach (int size in new[] { 5, 6, 7, 8, 9 })
            {
                int maxMin = Math.Min(4, GridShapes.CountInteriorCells(shape, size) - 1);
                int minObj = Math.Max(2, maxMin - 1);
                int maxObj = Math.Max(minObj + 1, Math.Min(7, GridShapes.CountInteriorCells(shape, size)));
                CellType[] types = size >= 7
                    ? new[] { CellType.Bumper, CellType.DirectionalBumper, CellType.RotatorButton }
                    : new[] { CellType.Bumper, CellType.Tunnel };

                var parameters = new GenerationParameters(size, minObj, maxObj, types, shape);
                for (int seed = 0; seed < 8; seed++)
                {
                    GenerationStats stats;
                    Puzzle puzzle = new GridGenerator(100 * (int)shape + size * 10 + seed).Generate(parameters, out stats);
                    string label = shape + " size=" + size + " seed=" + seed;
                    GridGeneratorTests.AssertValidPuzzle(puzzle, parameters, label);
                    Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent), label);
                    Assert.Greater(puzzle.Grid.Count(CellType.Void), 0, "must contain void cutout cells: " + label);
                }
            }
        }

        [Test]
        public void GridGenerator_SupportsSplittersTeleportersAndCounterRotators_OnNonConvexBoards()
        {
            var splitterParams = new GenerationParameters(8, 4, 8,
                new[] { CellType.Splitter, CellType.Bumper, CellType.TriangleBumper }, GridShape.Cross);
            for (int seed = 0; seed < 12; seed++)
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(700 + seed).Generate(splitterParams, out stats);
                GridGeneratorTests.AssertValidPuzzle(puzzle, splitterParams, "Cross splitter seed " + seed);
                Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent));
                Assert.AreEqual(2, puzzle.ExitCount);
            }

            var teleRotParams = new GenerationParameters(8, 5, 9,
                new[] { CellType.Teleporter, CellType.CounterRotatorButton, CellType.ActivatedBumper, CellType.Bumper },
                GridShape.Ring);
            for (int seed = 0; seed < 12; seed++)
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(900 + seed).Generate(teleRotParams, out stats);
                GridGeneratorTests.AssertValidPuzzle(puzzle, teleRotParams, "Ring teleporter+rotator seed " + seed);
                Assert.AreEqual(0, stats.RejectionCount(RejectReason.Inconsistent));
                Assert.Greater(puzzle.Grid.Count(CellType.Void), 0);
            }
        }

        [Test]
        public void RandomNonConvex_VariesShapesAndFiltersByMinObjects()
        {
            // On size 5, Cross has 5 interior cells while LShape(6), TShape/HShape/Ring(7), UShape/Notch(8) have more.
            // Requesting minObjects=6 must filter out Cross(5) and still produce non-convex boards every time!
            var dense5 = new GenerationParameters(5, 6, 8, new[] { CellType.Bumper, CellType.Tunnel }, GridShape.RandomNonConvex);
            for (int seed = 0; seed < 10; seed++)
            {
                Puzzle p = GridGenerator.Generate(dense5, 400 + seed);
                GridGeneratorTests.AssertValidPuzzle(p, dense5, "dense 5x5 RandomNonConvex seed " + seed);
                Assert.Greater(p.Grid.Count(CellType.Void), 0);
            }

            var varied = new GenerationParameters(8, 3, 6, new[] { CellType.Bumper }, GridShape.RandomNonConvex);
            var distinctVoidCounts = new HashSet<int>();
            for (int seed = 0; seed < 30; seed++)
                distinctVoidCounts.Add(GridGenerator.Generate(varied, seed).Grid.Count(CellType.Void));
            Assert.GreaterOrEqual(distinctVoidCounts.Count, 3, "RandomNonConvex should sample multiple distinct silhouettes");

            // Validation bounds
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new GenerationParameters(4, 1, 2, new[] { CellType.Bumper }, GridShape.LShape));
            Assert.Throws<ArgumentException>(() =>
                new GenerationParameters(5, 6, 6, new[] { CellType.Bumper }, GridShape.Cross), "5x5 Cross only has 5 interior cells");
            Assert.Throws<ArgumentException>(() =>
                new GenerationParameters(5, 9, 9, new[] { CellType.Bumper }, GridShape.RandomNonConvex), "no 5x5 non-convex shape has 9 interior cells");
        }

        // ------------------------------------------------------------------ Route, Hidden (Deduce It), Story, and LevelCatalogParser

        [Test]
        public void RouteMode_GeneratesScramblesAndSolvesOnNonConvexShapes()
        {
            foreach (GridShape shape in new[] { GridShape.Cross, GridShape.LShape, GridShape.UShape, GridShape.Ring, GridShape.RandomNonConvex })
            {
                var p = new GenerationParameters(7, 3, 6, new[] { CellType.Bumper, CellType.DirectionalBumper, CellType.Tunnel }, shape);
                RoutePuzzle route = RouteGenerator.Generate(p, 3, 1200 + (int)shape);
                Assert.Greater(route.Start.Count(CellType.Void), 0);

                var round = new RouteRound(route);
                foreach (Pos pos in route.Scrambled)
                {
                    Assert.IsTrue(route.Start.IsInterior(pos));
                    while (round.Grid[pos].Orientation != route.Solution[pos].Orientation)
                        Assert.IsTrue(round.Rotate(pos));
                }
                Assert.AreEqual(route.Par, round.Moves);
                round.Fire();
                Assert.IsTrue(round.IsSolved);
                Assert.AreEqual(3, round.Stars);

                RouteSolution solved = RouteSolver.Solve(route.Start, route.Targets);
                Assert.IsNotNull(solved);
                Assert.LessOrEqual(solved.Taps, route.Par);
            }
        }

        [Test]
        public void HiddenMode_CoversOnlyInteriorCells_AndFiresOnlyFromValidEntries_OnNonConvexShapes()
        {
            foreach (GridShape shape in new[] { GridShape.Cross, GridShape.LShape, GridShape.UShape, GridShape.Ring, GridShape.RandomNonConvex })
            {
                var p = new GenerationParameters(7, 4, 7, new[] { CellType.Bumper, CellType.DirectionalBumper, CellType.Tunnel }, shape);
                HiddenPuzzle hidden = HiddenGenerator.Generate(p, 2, 2, 2200 + (int)shape);

                Assert.Greater(hidden.Truth.Count(CellType.Void), 0);
                foreach (Pos covered in hidden.HiddenCells)
                {
                    Assert.IsTrue(hidden.Truth.IsInterior(covered), "covered cell " + covered + " must be strictly interior");
                    Assert.IsFalse(hidden.Truth.IsVoid(covered));
                    Assert.IsFalse(hidden.Truth.IsEdge(covered));
                }

                foreach (Pos start in hidden.Starts)
                {
                    Assert.IsTrue(hidden.Truth.CanBeEntry(start), "start " + start + " must satisfy CanBeEntry");
                    Assert.IsTrue(hidden.IsStart(start));
                }

                // Reflex corners (InteriorNeighborCount >= 2) and Void cells must never be valid starts.
                for (int r = 0; r < hidden.Truth.Size; r++)
                {
                    for (int c = 0; c < hidden.Truth.Size; c++)
                    {
                        var pos = new Pos(r, c);
                        if (hidden.Truth.InteriorNeighborCount(pos) >= 2 && hidden.Truth.IsEdge(pos))
                        {
                            Assert.IsFalse(hidden.IsStart(pos), "reflex edge " + pos + " cannot be a laser start");
                            Assert.Throws<ArgumentException>(() => HiddenPuzzle.WithStart(hidden.Truth, pos));
                        }
                    }
                }

                // Test shooting and solving a round with the true hidden cells.
                var round = new HiddenRound(hidden);
                round.Test(hidden.Starts[0]);
                for (int i = 0; i < hidden.HiddenCells.Count; i++)
                {
                    Pos cellPos = hidden.HiddenCells[i];
                    int targetIdx = hidden.IndexInPalette(hidden.Truth[cellPos]);
                    if (targetIdx < 0) targetIdx = 0;
                    while (round.GuessAt(cellPos) == null || hidden.IndexInPalette(round.GuessAt(cellPos).Value) != targetIdx)
                        Assert.IsTrue(round.CycleGuess(cellPos));
                }
                Assert.IsTrue(round.Submit());
                Assert.IsTrue(round.IsSolved);
            }
        }

        [Test]
        public void StoryPanelSpec_ValidatesAndPlaysNonConvexPredictRouteAndBranchPanels()
        {
            // Predict panel on a U-shaped 6x6 board
            var predictSpec = new StoryPanelSpec(StoryPanelKind.Predict, new[]
            {
                ". E _ _ . .",
                ". . . . / .",
                ". \\ . . / .",
                ". . . . . .",
                ". . . . . .",
                ". . . . . ."
            });
            StoryPanelValidation pv = predictSpec.Validate();
            Assert.IsTrue(pv.IsValid, pv.ToString());
            // E(0,1) Down -> (2,1) '\' Right -> (2,4) '/' Up -> (1,4) '/' Right -> (1,5) Exit!
            CollectionAssert.AreEqual(new[] { new Pos(1, 5) }, pv.Exits);
            Puzzle predictPuzzle = predictSpec.CreatePredict();
            CollectionAssert.AreEqual(new[] { new Pos(1, 5) }, predictPuzzle.Exits);

            // Route panel targeting a reflex inner cutout edge cell (2,3) on an L-shaped 6x6 board!
            var routeSpec = new StoryPanelSpec(StoryPanelKind.Route, new[]
            {
                ". E . _ _ _",
                ". . . _ _ _",
                ". / X _ _ _",
                ". . . . . .",
                ". . . . . .",
                ". . . . . ."
            });
            StoryPanelValidation rv = routeSpec.Validate();
            Assert.IsTrue(rv.IsValid, rv.ToString());
            Assert.AreEqual(1, rv.Par);
            RouteRound rr = new RouteRound(routeSpec.CreateRoute());
            Assert.IsTrue(rr.Rotate(new Pos(2, 1)));
            rr.Fire();
            Assert.IsTrue(rr.IsSolved);

            // Branch panel on a Cross-shaped 7x7 board
            var branchSpec = new StoryPanelSpec(StoryPanelKind.Branch, new[]
            {
                "_ _ . E . _ _",
                "_ _ . . . _ _",
                ". . . . . . .",
                "X . . / . . X",
                ". . . . . . .",
                "_ _ . . . _ _",
                "_ _ . . . _ _"
            });
            // Currently '/' at (3,3) already sends Down -> Left to (3,0)=X, so start with horizontal tunnel or wrong piece?
            // Let's add a second mirror above so it starts unsolved and each branch is reachable:
            var branchSpecUnsolved = new StoryPanelSpec(StoryPanelKind.Branch, new[]
            {
                "_ _ . E . _ _",
                "_ _ . . . _ _",
                ". . . Dtl . . .",
                "X . . / . . X",
                ". . . . . . .",
                "_ _ . . . _ _",
                "_ _ . . . _ _"
            });
            // At (2,3) Dtl lets Down pass straight to (3,3) '/', Wait: start with Dbl at (2,3) so Down deflects Right to (2,6) (unmarked)!
            branchSpecUnsolved = new StoryPanelSpec(StoryPanelKind.Branch, new[]
            {
                "_ _ . E . _ _",
                "_ _ . . . _ _",
                ". . . Dbl . . .",
                "X . . / . . X",
                ". . . . . . .",
                "_ _ . . . _ _",
                "_ _ . . . _ _"
            });
            StoryPanelValidation bv = branchSpecUnsolved.Validate();
            Assert.IsTrue(bv.IsValid, bv.ToString());
            Assert.Greater(bv.Par, 0);
        }

        [Test]
        public void LevelCatalogParser_SupportsAutoVoidTokensAndAllShapeNames_AndRejectsUnknownShapes()
        {
            const string cellTypes =
                "\"cellTypes\": {\"empty\": [0,-1], \"entry\": [1,-1], \"exit\": [2,-1], \"bumper\": {\"upRight\": [4,1], \"downRight\": [4,0]}}";

            // 1) Manual level using both "void" and "_" without declaring them in cellTypes, plus generated sub-levels with shapes
            string json = "{" + cellTypes + "," +
                "\"levels\": {\"1\": {\"subLevels\": {" +
                    "\"1\": {\"type\": \"manual\", \"grid\": [" +
                        "[\"empty\",\"entry\",\"empty\",\"void\",\"_\"]," +
                        "[\"empty\",\"bumper:downRight\",\"empty\",\"void\",\"_\"]," +
                        "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                        "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                        "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]]," +
                        "\"exitPosition\": {\"row\": 1, \"col\": 2}}," +
                    "\"2\": {\"type\": \"generated\", \"parameters\": {\"size\": 7, \"minObjects\": 2, \"maxObjects\": 4, \"objectTypes\": [4], \"shape\": \"Cross\"}}" +
                "}}}," +
                "\"challengeMode\": {\"difficultyProgression\": [" +
                    "{\"levelRange\": [1, 5], \"gridSize\": 7, \"minObjects\": 2, \"maxObjects\": 4, \"objectTypes\": [4], \"shape\": \"LShape\"}," +
                    "{\"levelRange\": [6, 10], \"gridSize\": 8, \"minObjects\": 3, \"maxObjects\": 5, \"objectTypes\": [4], \"shape\": \"donut\"}" +
                "]}," +
                "\"routeMode\": {\"levelCount\": 4, \"difficultyProgression\": [" +
                    "{\"levelRange\": [1, 2], \"gridSize\": 6, \"minObjects\": 2, \"maxObjects\": 4, \"scramble\": 1, \"objectTypes\": [4], \"shape\": \"u\"}," +
                    "{\"levelRange\": [3, 4], \"gridSize\": 7, \"minObjects\": 2, \"maxObjects\": 4, \"scramble\": 2, \"objectTypes\": [4], \"shape\": \"randomNonConvex\"}" +
                "]}," +
                "\"hiddenMode\": {\"levelCount\": 4, \"difficultyProgression\": [" +
                    "{\"levelRange\": [1, 2], \"gridSize\": 7, \"minObjects\": 3, \"maxObjects\": 5, \"blockSize\": [2, 2], \"objectTypes\": [4], \"shape\": \"hshape\"}," +
                    "{\"levelRange\": [3, 4], \"gridSize\": 7, \"minObjects\": 3, \"maxObjects\": 5, \"blockSize\": [2, 2], \"objectTypes\": [4], \"shape\": \"notch\"}" +
                "]}}";

            LevelCatalog catalog = LevelCatalog.Parse(json);
            Puzzle manual = PuzzleFactory.CreateManual(catalog.GetLevel(1).SubLevels[0].Manual);
            Assert.AreEqual(4, manual.Grid.Count(CellType.Void));
            CollectionAssert.AreEqual(new[] { new Pos(1, 2) }, manual.Exits);

            Assert.AreEqual(GridShape.Cross, catalog.GetLevel(1).SubLevels[1].Generation.Shape);
            Assert.AreEqual(GridShape.LShape, catalog.GetChallengeParameters(1).Shape);
            Assert.AreEqual(GridShape.Ring, catalog.GetChallengeParameters(8).Shape);
            Assert.AreEqual(GridShape.UShape, catalog.GetRouteTier(1).Parameters.Shape);
            Assert.AreEqual(GridShape.RandomNonConvex, catalog.GetRouteTier(3).Parameters.Shape);
            Assert.AreEqual(GridShape.HShape, catalog.GetHiddenTier(1).Parameters.Shape);
            Assert.AreEqual(GridShape.Notch, catalog.GetHiddenTier(3).Parameters.Shape);

            // Check all shape aliases
            string[] aliases = { "square", "cross", "l", "lshape", "t", "tshape", "u", "ushape", "h", "hshape", "notch", "ring", "donut", "nonconvex", "randomnonconvex" };
            foreach (string alias in aliases)
            {
                GridShape parsed;
                Assert.IsTrue(GridShapes.TryParse(alias, out parsed), "alias " + alias);
                Assert.IsTrue(GridShapes.TryParse(alias.ToUpperInvariant(), out parsed), "upper alias " + alias);
            }

            // Unknown shape names throw LevelFormatException
            string badShapeJson = "{" + cellTypes + ", \"levels\": {\"1\": {\"subLevels\": {" +
                "\"1\": {\"type\": \"generated\", \"parameters\": {\"size\": 7, \"minObjects\": 2, \"maxObjects\": 4, \"objectTypes\": [4], \"shape\": \"hexagon\"}}" +
                "}}}}";
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(badShapeJson));
        }

        // ------------------------------------------------------------------ Geometry Helpers

        private static PuzzleGrid BuildEmptyGridFromMask(bool[,] mask, int size, string ctx)
        {
            var cells = new Cell[size, size];
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    cells[r, c] = mask[r, c] ? Cell.Void : Cell.Empty;

            // Find the first valid entry cell so PuzzleGrid can be constructed.
            Pos entry = Pos.Invalid;
            for (int r = 0; r < size && !entry.IsValid; r++)
            {
                for (int c = 0; c < size && !entry.IsValid; c++)
                {
                    if (mask[r, c]) continue;
                    bool selfInterior = IsMaskInterior(mask, size, r, c);
                    if (selfInterior) continue;
                    int interiorNeighbors = 0;
                    if (IsMaskInterior(mask, size, r - 1, c)) interiorNeighbors++;
                    if (IsMaskInterior(mask, size, r + 1, c)) interiorNeighbors++;
                    if (IsMaskInterior(mask, size, r, c - 1)) interiorNeighbors++;
                    if (IsMaskInterior(mask, size, r, c + 1)) interiorNeighbors++;
                    if (interiorNeighbors == 1) entry = new Pos(r, c);
                }
            }
            Assert.IsTrue(entry.IsValid, "no valid entry cell found for " + ctx);
            cells[entry.Row, entry.Col] = new Cell(CellType.Entry);
            return new PuzzleGrid(cells);
        }

        private static bool IsMaskInterior(bool[,] mask, int size, int r, int c)
        {
            return r > 0 && r < size - 1 && c > 0 && c < size - 1 &&
                   !mask[r, c] && !mask[r - 1, c] && !mask[r + 1, c] && !mask[r, c - 1] && !mask[r, c + 1];
        }

        private static bool IsFourConnected(HashSet<Pos> cells)
        {
            if (cells.Count == 0) return false;
            Pos start = Pos.Invalid;
            foreach (Pos p in cells) { start = p; break; }

            var visited = new HashSet<Pos> { start };
            var queue = new Queue<Pos>();
            queue.Enqueue(start);
            Direction[] dirs = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
            while (queue.Count > 0)
            {
                Pos cur = queue.Dequeue();
                for (int i = 0; i < dirs.Length; i++)
                {
                    Pos next = cur.Step(dirs[i]);
                    if (cells.Contains(next) && visited.Add(next))
                        queue.Enqueue(next);
                }
            }
            return visited.Count == cells.Count;
        }

        private static bool IsNonConvexPolyomino(HashSet<Pos> cells)
        {
            int minR = int.MaxValue, maxR = int.MinValue;
            int minC = int.MaxValue, maxC = int.MinValue;
            foreach (Pos p in cells)
            {
                if (p.Row < minR) minR = p.Row;
                if (p.Row > maxR) maxR = p.Row;
                if (p.Col < minC) minC = p.Col;
                if (p.Col > maxC) maxC = p.Col;
            }
            int boxArea = (maxR - minR + 1) * (maxC - minC + 1);
            if (cells.Count >= boxArea) return false;

            // Also verify existence of a 270-degree reflex corner (2x2 window with >= 3 interior cells and 1 non-interior cell).
            for (int r = minR - 1; r <= maxR; r++)
            {
                for (int c = minC - 1; c <= maxC; c++)
                {
                    int inCount = 0;
                    if (cells.Contains(new Pos(r, c))) inCount++;
                    if (cells.Contains(new Pos(r + 1, c))) inCount++;
                    if (cells.Contains(new Pos(r, c + 1))) inCount++;
                    if (cells.Contains(new Pos(r + 1, c + 1))) inCount++;
                    if (inCount == 3) return true;
                }
            }
            return false;
        }

        private static bool HasEnclosedHole(HashSet<Pos> interior, int size)
        {
            // Flood-fill the complement of `interior` starting from all outer boundary cells (r==0, r==size-1, c==0, c==size-1).
            var outside = new HashSet<Pos>();
            var queue = new Queue<Pos>();
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (r == 0 || r == size - 1 || c == 0 || c == size - 1)
                    {
                        var p = new Pos(r, c);
                        if (!interior.Contains(p) && outside.Add(p))
                            queue.Enqueue(p);
                    }
                }
            }

            Direction[] dirs = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
            while (queue.Count > 0)
            {
                Pos cur = queue.Dequeue();
                for (int i = 0; i < dirs.Length; i++)
                {
                    Pos next = cur.Step(dirs[i]);
                    if (next.Row >= 0 && next.Row < size && next.Col >= 0 && next.Col < size &&
                        !interior.Contains(next) && outside.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            // Any cell neither in `interior` nor reachable from the outer boundary is an enclosed hole!
            return interior.Count + outside.Count < size * size;
        }

        private static bool TouchesInterior8(HashSet<Pos> interior, Pos p)
        {
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                    if (interior.Contains(new Pos(p.Row + dr, p.Col + dc)))
                        return true;
            return false;
        }
    }
}
