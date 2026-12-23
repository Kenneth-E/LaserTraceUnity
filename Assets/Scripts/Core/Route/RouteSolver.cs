using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>The cheapest arrangement that solves a route puzzle.</summary>
    public sealed class RouteSolution
    {
        /// <summary>The solved arrangement.</summary>
        public PuzzleGrid Grid { get; private set; }
        /// <summary>Fewest clockwise taps that reach a solution from the starting arrangement.</summary>
        public int Taps { get; private set; }
        /// <summary>Pieces whose orientation differs from the start.</summary>
        public IReadOnlyList<Pos> Changed { get; private set; }

        public RouteSolution(PuzzleGrid grid, int taps, IReadOnlyList<Pos> changed)
        {
            Grid = grid;
            Taps = taps;
            Changed = changed;
        }
    }

    /// <summary>
    /// Exhaustive solver for route puzzles: tries every orientation of every tappable piece and keeps the arrangement with
    /// the fewest taps. Authored panels have a handful of pieces, so this is instant; it refuses boards whose search space is
    /// unreasonably large instead of hanging.
    /// </summary>
    public static class RouteSolver
    {
        public const long DefaultMaxArrangements = 300000;

        /// <summary>Number of arrangements the solver would have to try (product of each tappable piece's orientation count).</summary>
        public static long CountArrangements(PuzzleGrid start)
        {
            long total = 1;
            foreach (Pos p in TappablePieces(start))
            {
                total *= RoutePuzzle.OrientationCount(start[p].Type);
                if (total > long.MaxValue / 8) return long.MaxValue;
            }
            return total;
        }

        public static List<Pos> TappablePieces(PuzzleGrid grid)
        {
            var pieces = new List<Pos>();
            for (int r = 1; r < grid.Size - 1; r++)
                for (int c = 1; c < grid.Size - 1; c++)
                {
                    var pos = new Pos(r, c);
                    if (grid.IsInterior(pos) && RoutePuzzle.IsTappable(grid[r, c].Type)) pieces.Add(pos);
                }
            return pieces;
        }

        /// <summary>
        /// Finds the fewest-taps solution, or null if no arrangement sends the laser out through exactly <paramref name="targets"/>.
        /// Throws <see cref="InvalidOperationException"/> if the search space exceeds <paramref name="maxArrangements"/>.
        /// </summary>
        public static RouteSolution Solve(PuzzleGrid start, IReadOnlyList<Pos> targets, long maxArrangements = DefaultMaxArrangements, bool anyTarget = false)
        {
            if (start == null) throw new ArgumentNullException("start");
            if (targets == null || targets.Count == 0) throw new ArgumentException("At least one target is required", "targets");

            List<Pos> pieces = TappablePieces(start);
            long arrangements = CountArrangements(start);
            if (arrangements > maxArrangements)
                throw new InvalidOperationException("Too many rotatable pieces to solve exhaustively (" + arrangements + " arrangements, limit " + maxArrangements + ")");

            var checker = new RoutePuzzle(start, start, targets, null, 0, anyTarget);
            Cell[,] cells = start.ToArray();
            var states = new int[pieces.Count];   // clockwise taps applied to each piece
            var counts = new int[pieces.Count];
            for (int i = 0; i < pieces.Count; i++) counts[i] = RoutePuzzle.OrientationCount(start[pieces[i]].Type);

            int bestTaps = int.MaxValue;
            int[] bestStates = null;

            while (true)
            {
                int taps = 0;
                for (int i = 0; i < states.Length; i++) taps += states[i];
                if (taps < bestTaps)
                {
                    for (int i = 0; i < pieces.Count; i++)
                    {
                        Pos p = pieces[i];
                        Cell c = start[p];
                        cells[p.Row, p.Col] = new Cell(c.Type, c.Orientation.RotateClockwise(states[i]), c.TeleporterIndex);
                    }
                    var grid = new PuzzleGrid(cells);
                    if (checker.IsSolvedBy(LaserSimulator.Simulate(grid, RouteRound.MaxStepsPerBeam)))
                    {
                        bestTaps = taps;
                        bestStates = (int[])states.Clone();
                        if (taps == 0) break;
                    }
                }

                // Odometer increment over all pieces' orientation counts.
                int k = 0;
                while (k < states.Length)
                {
                    states[k]++;
                    if (states[k] < counts[k]) break;
                    states[k] = 0;
                    k++;
                }
                if (k == states.Length) break;
            }

            if (bestStates == null) return null;

            Cell[,] solved = start.ToArray();
            var changed = new List<Pos>();
            for (int i = 0; i < pieces.Count; i++)
            {
                if (bestStates[i] == 0) continue;
                Pos p = pieces[i];
                Cell c = start[p];
                solved[p.Row, p.Col] = new Cell(c.Type, c.Orientation.RotateClockwise(bestStates[i]), c.TeleporterIndex);
                changed.Add(p);
            }
            return new RouteSolution(new PuzzleGrid(solved), bestTaps, changed);
        }
    }
}
