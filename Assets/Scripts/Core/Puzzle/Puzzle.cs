using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// A playable board together with its verified solution. Created either by
    /// <see cref="GridGenerator"/> or from a hand-authored grid via <see cref="Create"/>.
    /// </summary>
    public sealed class Puzzle
    {
        public PuzzleGrid Grid { get; private set; }
        /// <summary>The laser's traces through <see cref="Grid"/> (always valid).</summary>
        public SimulationResult Solution { get; private set; }

        internal Puzzle(PuzzleGrid grid, SimulationResult solution)
        {
            Grid = grid;
            Solution = solution;
        }

        /// <summary>Verifies a hand-authored grid by simulating it. Throws if the laser misbehaves.</summary>
        public static Puzzle Create(PuzzleGrid grid)
        {
            if (grid == null) throw new ArgumentNullException("grid");
            List<string> issues = grid.Validate();
            if (issues.Count > 0) throw new ArgumentException("Invalid grid: " + string.Join("; ", issues), "grid");
            SimulationResult solution = LaserSimulator.Simulate(grid);
            if (!solution.IsValid) throw new ArgumentException("Laser simulation failed: " + solution.Failure, "grid");
            return new Puzzle(grid, solution);
        }

        public Pos Entry { get { return Grid.Entry; } }
        public IReadOnlyList<Pos> Exits { get { return Solution.Exits; } }
        public int ExitCount { get { return Solution.Exits.Count; } }
        public bool HasSplitter { get { return Solution.HasSplit; } }

        /// <summary>The player may only tap edge cells that are not corners and not the entry (the original never drew corner cells).</summary>
        public bool IsSelectable(Pos p)
        {
            return Grid.IsEdge(p) && !Grid.IsCorner(p) && p != Grid.Entry;
        }

        /// <summary>A guess is correct when the selected cells are exactly the exit cells.</summary>
        public bool IsCorrectAnswer(IEnumerable<Pos> selection)
        {
            if (selection == null) return false;
            var chosen = new HashSet<Pos>(selection);
            if (chosen.Count != Solution.Exits.Count) return false;
            for (int i = 0; i < Solution.Exits.Count; i++)
                if (!chosen.Contains(Solution.Exits[i])) return false;
            return true;
        }
    }
}
