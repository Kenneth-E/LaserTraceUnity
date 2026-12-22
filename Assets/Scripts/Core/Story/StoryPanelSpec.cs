using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>The kinds of panel the story uses. More will be added (Place, Collect, Fog).</summary>
    public enum StoryPanelKind
    {
        /// <summary>Pick the edge cell(s) where the laser leaves.</summary>
        Predict = 0,
        /// <summary>Rotate pieces so the laser leaves through the marked target(s) (X cells).</summary>
        Route = 1,
        /// <summary>
        /// A Route panel with several X exits where reaching ANY ONE of them solves it. Which exit the player chose is saved, so
        /// the world can open one path and close the others.
        /// </summary>
        Branch = 2
    }

    /// <summary>Outcome of checking an authored panel.</summary>
    public sealed class StoryPanelValidation
    {
        public readonly List<string> Errors = new List<string>();
        public readonly List<string> Warnings = new List<string>();

        public bool IsValid { get { return Errors.Count == 0; } }

        /// <summary>Predict: where the laser exits. Route: the target cells.</summary>
        public IReadOnlyList<Pos> Exits { get; internal set; }
        /// <summary>The laser trace of the board as authored (Predict) or as solved (Route); null if invalid.</summary>
        public SimulationResult Trace { get; internal set; }
        /// <summary>Route only: fewest taps to solve (0 for Predict).</summary>
        public int Par { get; internal set; }
        /// <summary>Route only: pieces the best solution turns.</summary>
        public IReadOnlyList<Pos> PiecesToTurn { get; internal set; }

        public override string ToString()
        {
            if (!IsValid) return "Invalid: " + string.Join("; ", Errors);
            return "OK" + (Warnings.Count > 0 ? " (warnings: " + string.Join("; ", Warnings) + ")" : "");
        }
    }

    /// <summary>
    /// A hand-authored story panel: its kind plus a board in <see cref="GridText"/> format.
    /// Route panels mark their target exit(s) with X on the edge and are solved by turning the pieces on the board.
    /// </summary>
    public sealed class StoryPanelSpec
    {
        public StoryPanelKind Kind { get; private set; }
        public IReadOnlyList<string> Rows { get; private set; }

        public StoryPanelSpec(StoryPanelKind kind, IList<string> rows)
        {
            if (rows == null) throw new ArgumentNullException("rows");
            Kind = kind;
            Rows = new List<string>(rows);
        }

        public PuzzleGrid ParseGrid()
        {
            return GridText.Parse((IList<string>)Rows);
        }

        /// <summary>Checks the panel can be played and reports its answer, laser trace and (for Route) par.</summary>
        public StoryPanelValidation Validate()
        {
            var v = new StoryPanelValidation();
            PuzzleGrid grid;
            try
            {
                grid = ParseGrid();
            }
            catch (Exception e)
            {
                v.Errors.Add(e.Message);
                return v;
            }

            foreach (string issue in grid.Validate()) v.Errors.Add(issue);
            if (!v.IsValid) return v;

            List<Pos> marked = MarkedExits(grid, v);

            if (Kind == StoryPanelKind.Predict)
            {
                SimulationResult trace = LaserSimulator.Simulate(grid);
                if (!trace.IsValid)
                {
                    v.Errors.Add("The laser misbehaves: " + trace.Failure);
                    return v;
                }
                if (marked.Count > 0) v.Warnings.Add("X cells do nothing on a Predict panel (the player finds the exit)");
                v.Trace = trace;
                v.Exits = trace.Exits;
                return v;
            }

            // Route / Branch
            if (marked.Count == 0)
            {
                v.Errors.Add("Mark the target exit(s) with X on an edge cell");
                return v;
            }
            if (RouteSolver.TappablePieces(grid).Count == 0) v.Errors.Add("There are no pieces the player can rotate");
            if (Kind == StoryPanelKind.Branch && marked.Count < 2) v.Errors.Add("A Branch panel needs at least two X exits to choose between");
            if (!v.IsValid) return v;

            if (Kind == StoryPanelKind.Branch)
            {
                foreach (Pos exit in marked)
                {
                    RouteSolution single;
                    try
                    {
                        single = RouteSolver.Solve(grid, new[] { exit });
                    }
                    catch (InvalidOperationException e)
                    {
                        v.Errors.Add(e.Message);
                        return v;
                    }
                    if (single == null) v.Errors.Add("The exit at " + exit + " cannot be reached by any arrangement of the pieces");
                }
                if (!v.IsValid) return v;
            }

            RouteSolution solution;
            try
            {
                solution = RouteSolver.Solve(grid, marked, RouteSolver.DefaultMaxArrangements, Kind == StoryPanelKind.Branch);
            }
            catch (InvalidOperationException e)
            {
                v.Errors.Add(e.Message);
                return v;
            }
            if (solution == null)
            {
                v.Errors.Add("No arrangement of the pieces sends the laser to the target(s)");
                return v;
            }
            if (solution.Taps == 0) v.Errors.Add("Already solved as authored: turn at least one piece the wrong way");
            v.Trace = LaserSimulator.Simulate(solution.Grid);
            v.Exits = marked;
            v.Par = solution.Taps;
            v.PiecesToTurn = solution.Changed;
            return v;
        }

        /// <summary>A playable Predict puzzle. Throws if the panel is not a valid Predict panel.</summary>
        public Puzzle CreatePredict()
        {
            if (Kind != StoryPanelKind.Predict) throw new InvalidOperationException("Not a Predict panel");
            StoryPanelValidation v = Validate();
            if (!v.IsValid) throw new InvalidOperationException(v.ToString());
            return Puzzle.Create(StripMarkers(ParseGrid()));
        }

        /// <summary>A playable Route or Branch puzzle (par = fewest taps). Throws if the panel is not a valid Route/Branch panel.</summary>
        public RoutePuzzle CreateRoute()
        {
            if (Kind != StoryPanelKind.Route && Kind != StoryPanelKind.Branch) throw new InvalidOperationException("Not a Route or Branch panel");
            StoryPanelValidation v = Validate();
            if (!v.IsValid) throw new InvalidOperationException(v.ToString());
            PuzzleGrid start = ParseGrid();
            bool any = Kind == StoryPanelKind.Branch;
            RouteSolution solution = RouteSolver.Solve(start, v.Exits, RouteSolver.DefaultMaxArrangements, any);
            return new RoutePuzzle(start, solution.Grid, v.Exits, solution.Changed, solution.Taps, any);
        }

        private static List<Pos> MarkedExits(PuzzleGrid grid, StoryPanelValidation v)
        {
            var marked = new List<Pos>();
            for (int r = 0; r < grid.Size; r++)
            {
                for (int c = 0; c < grid.Size; c++)
                {
                    if (grid[r, c].Type != CellType.Exit) continue;
                    var p = new Pos(r, c);
                    if (!grid.IsEdge(p) || grid.IsCorner(p)) v.Errors.Add("X at " + p + " must be on a non-corner edge cell");
                    else marked.Add(p);
                }
            }
            return marked;
        }

        /// <summary>Removes X markers so they cannot give the answer away.</summary>
        private static PuzzleGrid StripMarkers(PuzzleGrid grid)
        {
            Cell[,] cells = grid.ToArray();
            for (int r = 0; r < grid.Size; r++)
                for (int c = 0; c < grid.Size; c++)
                    if (cells[r, c].Type == CellType.Exit) cells[r, c] = Cell.Empty;
            return new PuzzleGrid(cells);
        }
    }
}
