using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// A "Route it" puzzle: the player taps pieces to rotate them until the laser leaves through the target exit(s).
    /// Built by scrambling a solved board, so it is always solvable (restoring the scrambled pieces solves it).
    /// </summary>
    public sealed class RoutePuzzle
    {
        /// <summary>The board the player starts from.</summary>
        public PuzzleGrid Start { get; private set; }
        /// <summary>The board before scrambling (one known solution).</summary>
        public PuzzleGrid Solution { get; private set; }
        /// <summary>Edge cells the laser must leave through (two with a splitter).</summary>
        public IReadOnlyList<Pos> Targets { get; private set; }
        /// <summary>Cells that were rotated away from the solution.</summary>
        public IReadOnlyList<Pos> Scrambled { get; private set; }
        /// <summary>Taps needed to undo the scramble (an upper bound on the best possible).</summary>
        public int Par { get; private set; }
        /// <summary>True for a Branch puzzle: the laser must leave through exactly ONE of the targets (any one), not all of them.</summary>
        public bool AnyTarget { get; private set; }

        public RoutePuzzle(PuzzleGrid start, PuzzleGrid solution, IReadOnlyList<Pos> targets, IReadOnlyList<Pos> scrambled, int par, bool anyTarget = false)
        {
            if (start == null) throw new ArgumentNullException("start");
            if (solution == null) throw new ArgumentNullException("solution");
            if (targets == null || targets.Count == 0) throw new ArgumentException("A route puzzle needs at least one target", "targets");
            Start = start;
            Solution = solution;
            Targets = targets;
            Scrambled = scrambled ?? new Pos[0];
            Par = par;
            AnyTarget = anyTarget;
        }

        /// <summary>Pieces the player may rotate. Splitters, teleporters, walls and rotator buttons stay fixed.</summary>
        public static bool IsTappable(CellType type)
        {
            switch (type)
            {
                case CellType.Bumper:
                case CellType.ActivatedBumper:
                case CellType.Tunnel:
                case CellType.DirectionalBumper:
                case CellType.TriangleBumper:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Distinct orientations a tappable piece cycles through (mirrors and tunnels look the same after half a turn).</summary>
        public static int OrientationCount(CellType type)
        {
            return type == CellType.DirectionalBumper || type == CellType.TriangleBumper ? 4 : 2;
        }

        /// <summary>True when the laser is well behaved and leaves through exactly the target cells.</summary>
        public bool IsSolvedBy(SimulationResult result)
        {
            if (result == null || !result.IsValid) return false;
            if (AnyTarget) return result.Exits.Count == 1 && new HashSet<Pos>(Targets).Contains(result.Exits[0]);
            if (result.Exits.Count != Targets.Count) return false;
            var targets = new HashSet<Pos>(Targets);
            foreach (Pos exit in result.Exits)
                if (!targets.Contains(exit)) return false;
            return true;
        }
    }

    /// <summary>Stars for a solved route puzzle.</summary>
    public static class RouteScoring
    {
        /// <summary>Fires allowed for two stars.</summary>
        public const int TwoStarFires = 3;

        /// <summary>
        /// 3 stars: solved with the first shot, in par taps or fewer. 2 stars: solved within three shots. 1 star: solved.
        /// </summary>
        public static int Stars(bool solved, int fires, int moves, int par)
        {
            if (!solved) return 0;
            if (fires <= 1 && moves <= par) return 3;
            if (fires <= TwoStarFires) return 2;
            return 1;
        }
    }

    /// <summary>One attempt at a route puzzle: rotate pieces, fire, repeat until the laser hits the target(s).</summary>
    public sealed class RouteRound
    {
        /// <summary>Per-beam step cap when firing; plenty for any real path, and a loop is cut off quickly.</summary>
        public const int MaxStepsPerBeam = 400;

        private Cell[,] _cells;

        public RoutePuzzle Puzzle { get; private set; }
        /// <summary>The board as the player has arranged it.</summary>
        public PuzzleGrid Grid { get; private set; }
        /// <summary>Taps since the start (or the last reset).</summary>
        public int Moves { get; private set; }
        /// <summary>Times the laser has been fired.</summary>
        public int Fires { get; private set; }
        public bool IsSolved { get; private set; }
        /// <summary>Branch puzzles: index (into <see cref="RoutePuzzle.Targets"/>) of the exit the solving shot used; -1 otherwise.</summary>
        public int ChosenTarget { get; private set; }
        /// <summary>The result of the most recent shot (null before the first).</summary>
        public SimulationResult LastShot { get; private set; }

        public RouteRound(RoutePuzzle puzzle)
        {
            if (puzzle == null) throw new ArgumentNullException("puzzle");
            Puzzle = puzzle;
            ChosenTarget = -1;
            Load(puzzle.Start);
        }

        public int Stars { get { return RouteScoring.Stars(IsSolved, Fires, Moves, Puzzle.Par); } }

        public bool CanRotate(Pos p)
        {
            return !IsSolved && Grid.InBounds(p) && Grid.IsInterior(p) && RoutePuzzle.IsTappable(Grid[p].Type);
        }

        /// <summary>Turns the piece at <paramref name="p"/> a quarter turn clockwise. False if it cannot be rotated.</summary>
        public bool Rotate(Pos p)
        {
            if (!CanRotate(p)) return false;
            Cell c = _cells[p.Row, p.Col];
            _cells[p.Row, p.Col] = new Cell(c.Type, c.Orientation.RotateClockwise(), c.TeleporterIndex);
            Grid = new PuzzleGrid(_cells);
            Moves++;
            return true;
        }

        /// <summary>Fires the laser through the current arrangement. Solving locks the board.</summary>
        public SimulationResult Fire()
        {
            if (IsSolved) throw new InvalidOperationException("Already solved");
            Fires++;
            LastShot = LaserSimulator.Simulate(Grid, MaxStepsPerBeam);
            IsSolved = Puzzle.IsSolvedBy(LastShot);
            if (IsSolved && Puzzle.AnyTarget)
            {
                for (int i = 0; i < Puzzle.Targets.Count; i++)
                    if (Puzzle.Targets[i].Equals(LastShot.Exits[0])) ChosenTarget = i;
            }
            return LastShot;
        }

        /// <summary>Puts every piece back where the puzzle started. The tap count restarts; shots already fired still count.</summary>
        public void Reset()
        {
            if (IsSolved) return;
            Load(Puzzle.Start);
            Moves = 0;
        }

        private void Load(PuzzleGrid grid)
        {
            _cells = grid.ToArray();
            Grid = grid;
        }
    }

    /// <summary>Builds route puzzles by generating a normal puzzle and scrambling pieces on the laser's path.</summary>
    public static class RouteGenerator
    {
        public static RoutePuzzle Generate(GenerationParameters parameters, int scramble, int seed, int maxAttempts = 200)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            if (scramble < 1) throw new ArgumentOutOfRangeException("scramble", scramble, "Scramble at least one piece");

            var generator = new GridGenerator(seed);
            var rng = new Random(unchecked(seed * 31 + 7));
            var stats = new GenerationStats { Seed = seed };

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                stats.Attempts = attempt;
                Puzzle solved = generator.Generate(parameters);
                RoutePuzzle route = TryScramble(solved, scramble, rng);
                if (route != null) return route;
            }
            throw new PuzzleGenerationException("Could not build a route puzzle for [" + parameters + "]", stats);
        }

        /// <summary>The route puzzle for numbered level <paramref name="routeLevel"/>; always the same puzzle for the same level.</summary>
        public static RoutePuzzle ForLevel(LevelCatalog catalog, int routeLevel)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            RouteTier tier = catalog.GetRouteTier(routeLevel);
            return Generate(tier.Parameters, tier.Scramble, SeedForLevel(routeLevel));
        }

        public static int SeedForLevel(int routeLevel)
        {
            return unchecked(routeLevel * 7919 + 104729);
        }

        private static RoutePuzzle TryScramble(Puzzle solved, int scramble, Random rng)
        {
            PuzzleGrid grid = solved.Grid;

            // Only pieces the laser actually uses matter; scrambling a decoy would never change anything.
            var onPath = new List<Pos>();
            foreach (Beam beam in solved.Solution.Beams)
                foreach (BeamStep step in beam.Steps)
                    if (grid.IsInterior(step.Position) && RoutePuzzle.IsTappable(grid[step.Position].Type) && !onPath.Contains(step.Position))
                        onPath.Add(step.Position);
            if (onPath.Count == 0) return null;

            for (int i = onPath.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Pos tmp = onPath[i];
                onPath[i] = onPath[j];
                onPath[j] = tmp;
            }

            int count = Math.Min(scramble, onPath.Count);
            Cell[,] cells = grid.ToArray();
            var scrambled = new List<Pos>();
            int par = 0;
            for (int i = 0; i < count; i++)
            {
                Pos p = onPath[i];
                Cell c = cells[p.Row, p.Col];
                int states = RoutePuzzle.OrientationCount(c.Type);
                int turns = rng.Next(1, states); // 1 .. states-1: always a real change
                cells[p.Row, p.Col] = new Cell(c.Type, c.Orientation.RotateClockwise(turns), c.TeleporterIndex);
                scrambled.Add(p);
                par += states - turns; // clockwise taps to come back round
            }

            var start = new PuzzleGrid(cells);
            var route = new RoutePuzzle(start, grid, new List<Pos>(solved.Exits), scrambled, par);

            // Reject scrambles that happen to still work: the first shot must not solve it for free.
            if (route.IsSolvedBy(LaserSimulator.Simulate(start, RouteRound.MaxStepsPerBeam))) return null;
            return route;
        }
    }
}
