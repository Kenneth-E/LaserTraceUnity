using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>One object in the player's bag. Fixed pieces are placed as they come; rotatable pieces can be turned once picked.</summary>
    public sealed class PlacePiece
    {
        public CellType Type { get; private set; }
        /// <summary>Orientation the piece starts in (the solved orientation for fixed pieces, a scrambled one for rotatable ones).</summary>
        public Orientation Orientation { get; private set; }
        public bool Rotatable { get; private set; }

        public PlacePiece(CellType type, Orientation orientation, bool rotatable)
        {
            Type = type;
            Orientation = orientation;
            Rotatable = rotatable;
        }
    }

    /// <summary>
    /// A "Place it" puzzle: some cells of a board are empty slots, and the player drags objects from a bag into them
    /// until the laser leaves through the target exit(s). Any arrangement that works is accepted.
    /// </summary>
    public sealed class PlacePuzzle
    {
        /// <summary>The board with every slot empty.</summary>
        public PuzzleGrid Start { get; private set; }
        /// <summary>The board with the intended pieces in place (one known solution).</summary>
        public PuzzleGrid Solution { get; private set; }
        public IReadOnlyList<Pos> Slots { get; private set; }
        public IReadOnlyList<PlacePiece> Bag { get; private set; }
        public IReadOnlyList<Pos> Targets { get; private set; }

        public PlacePuzzle(PuzzleGrid start, PuzzleGrid solution, IReadOnlyList<Pos> slots, IReadOnlyList<PlacePiece> bag, IReadOnlyList<Pos> targets)
        {
            if (start == null) throw new ArgumentNullException("start");
            if (solution == null) throw new ArgumentNullException("solution");
            if (slots == null || slots.Count == 0) throw new ArgumentException("A place puzzle needs at least one slot", "slots");
            if (bag == null || bag.Count < slots.Count) throw new ArgumentException("The bag must hold at least one piece per slot", "bag");
            if (targets == null || targets.Count == 0) throw new ArgumentException("A place puzzle needs at least one target", "targets");
            Start = start;
            Solution = solution;
            Slots = slots;
            Bag = bag;
            Targets = targets;
        }

        /// <summary>True when the laser is well behaved and leaves through exactly the target cells.</summary>
        public bool IsSolvedBy(SimulationResult result)
        {
            if (result == null || !result.IsValid) return false;
            if (result.Exits.Count != Targets.Count) return false;
            var targets = new HashSet<Pos>(Targets);
            foreach (Pos exit in result.Exits)
                if (!targets.Contains(exit)) return false;
            return true;
        }
    }

    /// <summary>Stars for a solved place puzzle.</summary>
    public static class PlaceScoring
    {
        public const int TwoStarFires = 3;

        /// <summary>3 stars: solved with the first shot. 2 stars: within three shots. 1 star: solved.</summary>
        public static int Stars(bool solved, int fires)
        {
            if (!solved) return 0;
            if (fires <= 1) return 3;
            if (fires <= TwoStarFires) return 2;
            return 1;
        }
    }

    /// <summary>One attempt at a place puzzle: drag pieces into slots, rotate the turnable ones, fire.</summary>
    public sealed class PlaceRound
    {
        public const int MaxStepsPerBeam = 400;

        private readonly int[] _slotPiece;
        private readonly Orientation[] _orientation;
        private Cell[,] _cells;

        public PlacePuzzle Puzzle { get; private set; }
        public PuzzleGrid Grid { get; private set; }
        public int Fires { get; private set; }
        public bool IsSolved { get; private set; }
        public SimulationResult LastShot { get; private set; }

        public PlaceRound(PlacePuzzle puzzle)
        {
            if (puzzle == null) throw new ArgumentNullException("puzzle");
            Puzzle = puzzle;
            _slotPiece = new int[puzzle.Slots.Count];
            _orientation = new Orientation[puzzle.Bag.Count];
            Reset();
        }

        public int Stars { get { return PlaceScoring.Stars(IsSolved, Fires); } }

        public bool AllFilled
        {
            get
            {
                for (int i = 0; i < _slotPiece.Length; i++)
                    if (_slotPiece[i] < 0) return false;
                return true;
            }
        }

        /// <summary>Bag index of the piece sitting in a slot, or -1 when it is empty.</summary>
        public int PieceInSlot(int slot)
        {
            return slot >= 0 && slot < _slotPiece.Length ? _slotPiece[slot] : -1;
        }

        /// <summary>Slot holding a bag piece, or -1 when the piece is still in the bag.</summary>
        public int SlotOfPiece(int piece)
        {
            for (int i = 0; i < _slotPiece.Length; i++)
                if (_slotPiece[i] == piece) return i;
            return -1;
        }

        /// <summary>Index of the slot at a board position, or -1 when the cell is not a slot.</summary>
        public int SlotIndexAt(Pos p)
        {
            for (int i = 0; i < Puzzle.Slots.Count; i++)
                if (Puzzle.Slots[i] == p) return i;
            return -1;
        }

        public Orientation OrientationOf(int piece)
        {
            return _orientation[piece];
        }

        /// <summary>Puts a piece in a slot. A piece already in another slot moves (swapping with whatever was there). False if it cannot be done.</summary>
        public bool Place(int piece, int slot)
        {
            if (IsSolved || piece < 0 || piece >= Puzzle.Bag.Count || slot < 0 || slot >= _slotPiece.Length) return false;
            int old = SlotOfPiece(piece);
            if (old == slot) return false;
            int occupant = _slotPiece[slot];
            _slotPiece[slot] = piece;
            if (old >= 0) _slotPiece[old] = occupant;
            Rebuild();
            return true;
        }

        /// <summary>Takes the piece out of a slot and back into the bag.</summary>
        public bool Remove(int slot)
        {
            if (IsSolved || slot < 0 || slot >= _slotPiece.Length || _slotPiece[slot] < 0) return false;
            _slotPiece[slot] = -1;
            Rebuild();
            return true;
        }

        public bool CanRotate(int piece)
        {
            return !IsSolved && piece >= 0 && piece < Puzzle.Bag.Count && Puzzle.Bag[piece].Rotatable;
        }

        /// <summary>Quarter turn clockwise, in the bag or on the board.</summary>
        public bool Rotate(int piece)
        {
            if (!CanRotate(piece)) return false;
            _orientation[piece] = _orientation[piece].RotateClockwise();
            Rebuild();
            return true;
        }

        public SimulationResult Fire()
        {
            if (IsSolved) throw new InvalidOperationException("Already solved");
            if (!AllFilled) throw new InvalidOperationException("Every slot must be filled before firing");
            Fires++;
            LastShot = LaserSimulator.Simulate(Grid, MaxStepsPerBeam);
            IsSolved = Puzzle.IsSolvedBy(LastShot);
            return LastShot;
        }

        /// <summary>Empties every slot and puts rotatable pieces back to their starting turn. Shots already fired still count.</summary>
        public void Reset()
        {
            if (IsSolved) return;
            for (int i = 0; i < _slotPiece.Length; i++) _slotPiece[i] = -1;
            for (int i = 0; i < _orientation.Length; i++) _orientation[i] = Puzzle.Bag[i].Orientation;
            _cells = Puzzle.Start.ToArray();
            Grid = Puzzle.Start;
        }

        private void Rebuild()
        {
            _cells = Puzzle.Start.ToArray();
            for (int i = 0; i < _slotPiece.Length; i++)
            {
                Pos p = Puzzle.Slots[i];
                int piece = _slotPiece[i];
                _cells[p.Row, p.Col] = piece < 0 ? Cell.Empty : new Cell(Puzzle.Bag[piece].Type, _orientation[piece]);
            }
            Grid = new PuzzleGrid(_cells);
        }
    }

    /// <summary>Builds place puzzles by generating a normal puzzle and lifting objects off the laser's path into a bag.</summary>
    public static class PlaceGenerator
    {
        public static PlacePuzzle Generate(GenerationParameters parameters, int slotCount, int decoys, int rotatablePercent, int seed, int maxAttempts = 200)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            if (slotCount < 1) throw new ArgumentOutOfRangeException("slotCount", slotCount, "At least one slot");

            var generator = new GridGenerator(seed);
            var rng = new Random(unchecked(seed * 31 + 11));
            var stats = new GenerationStats { Seed = seed };

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                stats.Attempts = attempt;
                Puzzle solved = generator.Generate(parameters);
                PlacePuzzle built = TryBuild(solved, parameters, slotCount, decoys, rotatablePercent, rng);
                if (built != null) return built;
            }
            throw new PuzzleGenerationException("Could not build a place puzzle for [" + parameters + "]", stats);
        }

        private static PlacePuzzle TryBuild(Puzzle solved, GenerationParameters parameters, int slotCount, int decoys, int rotatablePercent, Random rng)
        {
            PuzzleGrid grid = solved.Grid;

            var onPath = new List<Pos>();
            foreach (Beam beam in solved.Solution.Beams)
                foreach (BeamStep step in beam.Steps)
                    if (grid.IsInterior(step.Position) && RoutePuzzle.IsTappable(grid[step.Position].Type) && !onPath.Contains(step.Position))
                        onPath.Add(step.Position);
            if (onPath.Count == 0) return null;

            Shuffle(onPath, rng);
            int count = Math.Min(slotCount, onPath.Count);
            var slots = new List<Pos>(onPath.GetRange(0, count));
            slots.Sort((a, b) => a.Row != b.Row ? a.Row.CompareTo(b.Row) : a.Col.CompareTo(b.Col));

            Cell[,] cells = grid.ToArray();
            var bag = new List<PlacePiece>();
            foreach (Pos p in slots)
            {
                Cell c = cells[p.Row, p.Col];
                bool rotatable = rng.Next(100) < rotatablePercent;
                Orientation start = c.Orientation;
                if (rotatable) start = start.RotateClockwise(rng.Next(1, RoutePuzzle.OrientationCount(c.Type)));
                bag.Add(new PlacePiece(c.Type, start, rotatable));
                cells[p.Row, p.Col] = Cell.Empty;
            }

            var pool = new List<CellType>();
            foreach (CellType t in parameters.ObjectTypes)
                if (RoutePuzzle.IsTappable(t)) pool.Add(t);
            if (pool.Count == 0) pool.Add(CellType.Bumper);
            for (int i = 0; i < decoys; i++)
            {
                CellType type = pool[rng.Next(pool.Count)];
                Orientation[] viable = type.ViableOrientations();
                bag.Add(new PlacePiece(type, viable[rng.Next(viable.Length)], rng.Next(100) < rotatablePercent));
            }
            Shuffle(bag, rng);

            var start0 = new PuzzleGrid(cells);
            var puzzle = new PlacePuzzle(start0, grid, slots, bag, new List<Pos>(solved.Exits));

            // The empty board must not already work, or there would be nothing to place.
            if (puzzle.IsSolvedBy(LaserSimulator.Simulate(start0, PlaceRound.MaxStepsPerBeam))) return null;
            return puzzle;
        }

        private static void Shuffle<T>(IList<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }

    /// <summary>The numbered levels of the Place it mode; always the same puzzle for the same level.</summary>
    public static class PlaceLevels
    {
        public const int Count = 24;

        public static int SlotsFor(int level) { return Math.Min(6, 1 + level / 4); }
        public static int DecoysFor(int level) { return level >= 14 ? 2 : (level >= 6 ? 1 : 0); }
        public static int RotatablePercentFor(int level) { return level < 3 ? 0 : (level < 8 ? 34 : 55); }

        public static int SeedForLevel(int level)
        {
            return unchecked(level * 6151 + 90019);
        }

        public static PlacePuzzle ForLevel(LevelCatalog catalog, int level)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            if (level < 1 || level > Count) throw new ArgumentOutOfRangeException("level", level, "Place levels run 1.." + Count);
            RouteTier tier = catalog.GetRouteTier(level);
            return PlaceGenerator.Generate(tier.Parameters, SlotsFor(level), DecoysFor(level), RotatablePercentFor(level), SeedForLevel(level));
        }
    }
}
