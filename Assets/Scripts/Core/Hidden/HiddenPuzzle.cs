using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>One shot the player took in a "Deduce it" puzzle: where the laser started and what it did.</summary>
    public sealed class HiddenTest
    {
        public Pos Start { get; private set; }
        /// <summary>Edge cells the laser left through (empty when the shot was lost).</summary>
        public IReadOnlyList<Pos> Exits { get; private set; }
        /// <summary>False when the laser looped, or came back out of the cell it started from.</summary>
        public bool IsValid { get; private set; }

        public HiddenTest(Pos start, IReadOnlyList<Pos> exits, bool isValid)
        {
            Start = start;
            Exits = exits;
            IsValid = isValid;
        }
    }

    /// <summary>
    /// A "Deduce it" puzzle: a block of the board is covered up. The player may fire the laser from any edge cell,
    /// watch where it comes out, and work out which objects are hiding under the cover.
    ///
    /// A guess is right when the board it makes behaves exactly like the real one from EVERY start position (so an
    /// object that nothing can ever observe does not have to be guessed).
    /// </summary>
    public sealed class HiddenPuzzle
    {
        /// <summary>Per-beam step cap when firing; plenty for any real path, and a loop is cut off quickly.</summary>
        public const int MaxStepsPerBeam = 400;

        private readonly Dictionary<Pos, int> _hiddenIndex = new Dictionary<Pos, int>();
        private readonly List<SimulationResult> _truthOutcomes = new List<SimulationResult>();

        /// <summary>The complete board. Its entry is where the player's laser starts until they pick another cell.</summary>
        public PuzzleGrid Truth { get; private set; }
        /// <summary>The covered cells (a rectangle, row by row).</summary>
        public IReadOnlyList<Pos> HiddenCells { get; private set; }
        /// <summary>What a covered cell may be guessed as. Index 0 is always an empty cell.</summary>
        public IReadOnlyList<Cell> Palette { get; private set; }
        /// <summary>Every cell the laser may be fired from (non-corner edge cells).</summary>
        public IReadOnlyList<Pos> Starts { get; private set; }
        /// <summary>Hidden objects that change what the laser does from at least one start position.</summary>
        public int ObjectsThatMatter { get; private set; }
        /// <summary>Hidden objects that are actually there (empty cells excluded).</summary>
        public int HiddenObjectCount { get; private set; }
        /// <summary>A good number of shots: enough to reveal every hidden object, plus one to settle the details.</summary>
        public int Par { get; private set; }

        public HiddenPuzzle(PuzzleGrid truth, IReadOnlyList<Pos> hiddenCells, IReadOnlyList<Cell> palette)
        {
            if (truth == null) throw new ArgumentNullException("truth");
            if (hiddenCells == null || hiddenCells.Count == 0) throw new ArgumentException("Hide at least one cell", "hiddenCells");
            if (palette == null || palette.Count == 0 || palette[0].Type != CellType.Empty)
                throw new ArgumentException("The palette must start with an empty cell", "palette");

            Truth = truth;
            HiddenCells = hiddenCells;
            Palette = palette;

            for (int i = 0; i < hiddenCells.Count; i++)
            {
                Pos p = hiddenCells[i];
                if (!truth.IsInterior(p)) throw new ArgumentException("Hidden cell " + p + " is not in the interior", "hiddenCells");
                if (_hiddenIndex.ContainsKey(p)) throw new ArgumentException("Hidden cell " + p + " is listed twice", "hiddenCells");
                _hiddenIndex[p] = i;
            }

            var starts = new List<Pos>();
            for (int r = 0; r < truth.Size; r++)
                for (int c = 0; c < truth.Size; c++)
                {
                    var p = new Pos(r, c);
                    if (truth.CanBeEntry(p)) starts.Add(p);
                }
            Starts = starts;

            Cell[,] cells = truth.ToArray();
            foreach (Pos start in starts) _truthOutcomes.Add(Shoot(cells, start));

            Analyse();
        }

        public bool IsHidden(Pos p)
        {
            return _hiddenIndex.ContainsKey(p);
        }

        /// <summary>Index into <see cref="HiddenCells"/>, or -1 when the cell is not covered.</summary>
        public int IndexOfHidden(Pos p)
        {
            int i;
            return _hiddenIndex.TryGetValue(p, out i) ? i : -1;
        }

        public bool IsStart(Pos p)
        {
            return Truth.InBounds(p) && Truth.CanBeEntry(p);
        }

        /// <summary>Index of a cell in <see cref="Palette"/>, or -1 if it cannot be guessed.</summary>
        public int IndexInPalette(Cell cell)
        {
            if (cell.Type == CellType.InBallPath) cell = Cell.Empty;
            for (int i = 0; i < Palette.Count; i++)
                if (SameCell(Palette[i], cell)) return i;
            return -1;
        }

        /// <summary>The board with the laser starting at <paramref name="start"/> (the old entry becomes an ordinary edge cell).</summary>
        public static PuzzleGrid WithStart(PuzzleGrid grid, Pos start)
        {
            if (grid == null) throw new ArgumentNullException("grid");
            if (!grid.CanBeEntry(start)) throw new ArgumentException("Start " + start + " must be a valid entry edge cell", "start");
            if (start == grid.Entry) return grid;
            Cell[,] cells = grid.ToArray();
            cells[grid.Entry.Row, grid.Entry.Col] = Cell.Empty;
            cells[start.Row, start.Col] = new Cell(CellType.Entry);
            return new PuzzleGrid(cells);
        }

        /// <summary>Fires the laser through the real board from <paramref name="start"/>.</summary>
        public SimulationResult Shoot(Pos start)
        {
            return Shoot(Truth.ToArray(), start);
        }

        /// <summary>The real board with the covered cells replaced by <paramref name="fill"/> (one cell per covered cell).</summary>
        public Cell[,] Fill(IReadOnlyList<Cell> fill)
        {
            if (fill == null || fill.Count != HiddenCells.Count) throw new ArgumentException("Need one cell per hidden cell", "fill");
            Cell[,] cells = Truth.ToArray();
            for (int i = 0; i < HiddenCells.Count; i++) cells[HiddenCells[i].Row, HiddenCells[i].Col] = fill[i];
            return cells;
        }

        /// <summary>How many start positions make a board with this fill behave differently from the real one (0 = a correct guess).</summary>
        public int CountMismatches(IReadOnlyList<Cell> fill)
        {
            return CountMismatches(Fill(fill));
        }

        private int CountMismatches(Cell[,] cells)
        {
            int wrong = 0;
            for (int i = 0; i < Starts.Count; i++)
                if (!SameOutcome(_truthOutcomes[i], Shoot(cells, Starts[i]))) wrong++;
            return wrong;
        }

        /// <summary>The cells of the real board with the covered ones as they truly are (as palette entries; unknown things count as empty).</summary>
        public Cell TrueCell(int hiddenIndex)
        {
            return Truth[HiddenCells[hiddenIndex]];
        }

        // ------------------------------------------------------------------ analysis

        private void Analyse()
        {
            // For every hidden object: which starts notice it? Remove it (leave the rest) and see where the laser behaves differently.
            var revealedBy = new List<HashSet<int>>();
            for (int i = 0; i < HiddenCells.Count; i++)
            {
                Cell cell = Truth[HiddenCells[i]];
                if (cell.Type == CellType.Empty || cell.Type == CellType.InBallPath) continue;
                HiddenObjectCount++;

                Cell[,] cells = Truth.ToArray();
                cells[HiddenCells[i].Row, HiddenCells[i].Col] = Cell.Empty;
                var seenFrom = new HashSet<int>();
                for (int s = 0; s < Starts.Count; s++)
                    if (!SameOutcome(_truthOutcomes[s], Shoot(cells, Starts[s]))) seenFrom.Add(s);
                if (seenFrom.Count > 0) revealedBy.Add(seenFrom);
            }
            ObjectsThatMatter = revealedBy.Count;

            // Greedy cover: the fewest starts that between them see every object that can be seen.
            int shots = 0;
            while (revealedBy.Count > 0)
            {
                int bestStart = -1, bestCount = 0;
                for (int s = 0; s < Starts.Count; s++)
                {
                    int count = 0;
                    foreach (HashSet<int> set in revealedBy) if (set.Contains(s)) count++;
                    if (count > bestCount)
                    {
                        bestCount = count;
                        bestStart = s;
                    }
                }
                shots++;
                revealedBy.RemoveAll(set => set.Contains(bestStart));
            }
            Par = shots + 1;
        }

        private static SimulationResult Shoot(Cell[,] cells, Pos start)
        {
            return LaserSimulator.Simulate(WithStart(new PuzzleGrid(cells), start), MaxStepsPerBeam);
        }

        /// <summary>Two shots behave alike when both were lost, or both left through exactly the same edge cells.</summary>
        public static bool SameOutcome(SimulationResult a, SimulationResult b)
        {
            if (a.IsValid != b.IsValid) return false;
            if (!a.IsValid) return true;
            if (a.Exits.Count != b.Exits.Count) return false;
            var exits = new HashSet<Pos>(a.Exits);
            foreach (Pos p in b.Exits) if (!exits.Contains(p)) return false;
            return true;
        }

        private static bool SameCell(Cell a, Cell b)
        {
            return a.Type == b.Type && Normalize(a.Type, a.Orientation) == Normalize(b.Type, b.Orientation);
        }

        private static Orientation Normalize(CellType type, Orientation o)
        {
            if (type == CellType.Bumper || type == CellType.ActivatedBumper)
            {
                if (o == Orientation.DownLeft) return Orientation.UpRight;
                if (o == Orientation.UpLeft) return Orientation.DownRight;
            }
            return o;
        }
    }

    /// <summary>Stars for a solved "Deduce it" puzzle.</summary>
    public static class HiddenScoring
    {
        /// <summary>Submissions allowed for two stars.</summary>
        public const int TwoStarSubmissions = 2;

        /// <summary>
        /// 3 stars: right on the first submission, using par shots or fewer. 2 stars: right within two submissions. 1 star: solved.
        /// </summary>
        public static int Stars(bool solved, int tests, int submissions, int par)
        {
            if (!solved) return 0;
            if (submissions <= 1 && tests <= par) return 3;
            if (submissions <= TwoStarSubmissions) return 2;
            return 1;
        }
    }

    /// <summary>One attempt at a "Deduce it" puzzle: fire from different cells, guess the hidden pieces, submit.</summary>
    public sealed class HiddenRound
    {
        private readonly int[] _guess;
        private readonly List<HiddenTest> _tests = new List<HiddenTest>();

        public HiddenPuzzle Puzzle { get; private set; }
        /// <summary>Where the laser will start from (the entry cell shown on the board).</summary>
        public Pos Start { get; private set; }
        public IReadOnlyList<HiddenTest> Tests { get { return _tests; } }
        /// <summary>Guesses handed in so far (right or wrong).</summary>
        public int Submissions { get; private set; }
        public bool IsSolved { get; private set; }
        /// <summary>After a wrong submission: how many start positions the guess got wrong.</summary>
        public int LastMismatches { get; private set; }

        public HiddenRound(HiddenPuzzle puzzle)
        {
            if (puzzle == null) throw new ArgumentNullException("puzzle");
            Puzzle = puzzle;
            Start = puzzle.Truth.Entry;
            _guess = new int[puzzle.HiddenCells.Count];
            for (int i = 0; i < _guess.Length; i++) _guess[i] = -1;
        }

        public int Stars { get { return HiddenScoring.Stars(IsSolved, _tests.Count, Submissions, Puzzle.Par); } }

        public bool IsHidden(Pos p)
        {
            return Puzzle.IsHidden(p);
        }

        public bool CanTest(Pos p)
        {
            return !IsSolved && Puzzle.IsStart(p);
        }

        /// <summary>Fires the laser through the real board from <paramref name="start"/> and writes the result in the log.</summary>
        public SimulationResult Test(Pos start)
        {
            if (!CanTest(start)) throw new ArgumentException("Cannot fire from " + start, "start");
            Start = start;
            SimulationResult result = Puzzle.Shoot(start);
            _tests.Add(new HiddenTest(start, new List<Pos>(result.Exits), result.IsValid));
            return result;
        }

        // ------------------------------------------------------------------ guesses

        /// <summary>The current guess for a covered cell, or null while the player has not chosen one.</summary>
        public Cell? GuessAt(Pos p)
        {
            int i = Puzzle.IndexOfHidden(p);
            return i < 0 || _guess[i] < 0 ? (Cell?)null : Puzzle.Palette[_guess[i]];
        }

        /// <summary>Steps a covered cell to its next candidate (empty first, then each piece). False if it cannot be changed.</summary>
        public bool CycleGuess(Pos p)
        {
            int i = Puzzle.IndexOfHidden(p);
            if (IsSolved || i < 0) return false;
            _guess[i] = (_guess[i] + 1) % Puzzle.Palette.Count;
            return true;
        }

        public int GuessedCount
        {
            get
            {
                int n = 0;
                foreach (int g in _guess) if (g >= 0) n++;
                return n;
            }
        }

        /// <summary>A guess can be handed in once every covered cell has been given something (even "nothing").</summary>
        public bool CanSubmit { get { return !IsSolved && GuessedCount == _guess.Length; } }

        public void ClearGuesses()
        {
            if (IsSolved) return;
            for (int i = 0; i < _guess.Length; i++) _guess[i] = -1;
        }

        /// <summary>Checks the guess against the real board. Returns true (and locks the round) when it matches.</summary>
        public bool Submit()
        {
            if (!CanSubmit) throw new InvalidOperationException("Every hidden cell needs a guess first");
            Submissions++;
            var fill = new List<Cell>();
            foreach (int g in _guess) fill.Add(Puzzle.Palette[g]);
            LastMismatches = Puzzle.CountMismatches(fill);
            IsSolved = LastMismatches == 0;
            return IsSolved;
        }

        // ------------------------------------------------------------------ what to draw

        /// <summary>The board as the player sees it: covered cells show their current guess (or nothing yet), laser at <see cref="Start"/>.</summary>
        public PuzzleGrid ViewGrid
        {
            get
            {
                Cell[,] cells = Puzzle.Truth.ToArray();
                for (int i = 0; i < _guess.Length; i++)
                {
                    Pos p = Puzzle.HiddenCells[i];
                    cells[p.Row, p.Col] = _guess[i] < 0 ? Cell.Empty : Puzzle.Palette[_guess[i]];
                }
                return HiddenPuzzle.WithStart(new PuzzleGrid(cells), Start);
            }
        }

        /// <summary>The real board with the laser at <see cref="Start"/> (shown once the puzzle is solved).</summary>
        public PuzzleGrid RevealedGrid
        {
            get { return HiddenPuzzle.WithStart(Puzzle.Truth, Start); }
        }
    }

    /// <summary>Builds "Deduce it" puzzles from a normal generated board by covering a block that holds some of its objects.</summary>
    public static class HiddenGenerator
    {
        private static readonly CellType[] Hideable =
        {
            CellType.Bumper, CellType.Tunnel, CellType.DirectionalBumper, CellType.TriangleBumper, CellType.ActivatedBumper, CellType.Wall
        };

        /// <summary>The pieces a covered cell can be guessed as for these generation settings.</summary>
        public static List<Cell> BuildPalette(GenerationParameters parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            var palette = new List<Cell> { Cell.Empty };
            foreach (CellType type in Hideable)
            {
                if (!Contains(parameters.ObjectTypes, type)) continue;
                foreach (Orientation o in type.ViableOrientations()) palette.Add(new Cell(type, o));
            }
            if (palette.Count == 1) throw new ArgumentException("None of the object types [" + parameters + "] can be hidden", "parameters");
            return palette;
        }

        public static HiddenPuzzle Generate(GenerationParameters parameters, int blockRows, int blockCols, int seed, int maxAttempts = 400)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            if (blockRows < 1 || blockCols < 1) throw new ArgumentOutOfRangeException("blockRows", "The hidden block needs at least one cell");

            int room = parameters.Size - 2;
            blockRows = Math.Min(blockRows, room);
            blockCols = Math.Min(blockCols, room);
            int area = blockRows * blockCols;
            int wanted = area >= 9 ? 3 : area >= 4 ? 2 : 1;

            List<Cell> palette = BuildPalette(parameters);
            var generator = new GridGenerator(seed);
            var rng = new Random(unchecked(seed * 17 + 3));
            var stats = new GenerationStats { Seed = seed };

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                stats.Attempts = attempt;
                PuzzleGrid grid = generator.Generate(parameters).Grid;

                // Anchor the block on a piece that can be hidden, so there is always something underneath.
                var anchors = new List<Pos>();
                for (int r = 1; r < grid.Size - 1; r++)
                    for (int c = 1; c < grid.Size - 1; c++)
                    {
                        var p = new Pos(r, c);
                        if (grid.IsInterior(p) && grid[r, c].Type != CellType.Empty && IndexIn(palette, grid[r, c]) >= 0) anchors.Add(p);
                    }
                if (anchors.Count == 0) continue;

                List<Pos> hidden;
                if (parameters.Shape == GridShape.Square)
                {
                    Pos anchor = anchors[rng.Next(anchors.Count)];
                    int top = rng.Next(Math.Max(1, anchor.Row - blockRows + 1), Math.Min(anchor.Row, grid.Size - 1 - blockRows) + 1);
                    int left = rng.Next(Math.Max(1, anchor.Col - blockCols + 1), Math.Min(anchor.Col, grid.Size - 1 - blockCols) + 1);
                    hidden = TryBuildHiddenBlock(grid, top, left, blockRows, blockCols, palette, false);
                }
                else
                {
                    hidden = PickNonConvexHiddenBlock(grid, blockRows, blockCols, palette, rng);
                }
                if (hidden == null) continue;

                int effWanted = hidden.Count >= 9 ? 3 : hidden.Count >= 4 ? 2 : Math.Min(wanted, 1);
                var puzzle = new HiddenPuzzle(grid, hidden, palette);
                if (puzzle.HiddenObjectCount < effWanted || puzzle.ObjectsThatMatter < effWanted) continue;
                return puzzle;
            }
            throw new PuzzleGenerationException("Could not build a hidden-block puzzle for [" + parameters + "] " + blockRows + "x" + blockCols, stats);
        }

        private static List<Pos> TryBuildHiddenBlock(PuzzleGrid grid, int top, int left, int rows, int cols, List<Cell> palette, bool requireAnchor)
        {
            var hidden = new List<Pos>(rows * cols);
            bool hasAnchor = false;
            for (int r = top; r < top + rows; r++)
            {
                for (int c = left; c < left + cols; c++)
                {
                    var p = new Pos(r, c);
                    if (!grid.IsInterior(p)) return null;
                    Cell cell = grid[r, c];
                    if (cell.Type != CellType.Empty && cell.Type != CellType.InBallPath)
                    {
                        if (IndexIn(palette, cell) < 0) return null;
                        hasAnchor = true;
                    }
                    hidden.Add(p);
                }
            }
            if (requireAnchor && !hasAnchor) return null;
            return hidden;
        }

        private static bool HasAnyInteriorRectangle(PuzzleGrid grid, int rows, int cols)
        {
            for (int top = 1; top <= grid.Size - 1 - rows; top++)
            {
                for (int left = 1; left <= grid.Size - 1 - cols; left++)
                {
                    bool ok = true;
                    for (int r = top; r < top + rows && ok; r++)
                        for (int c = left; c < left + cols; c++)
                            if (!grid.IsInterior(new Pos(r, c))) { ok = false; break; }
                    if (ok) return true;
                }
            }
            return false;
        }

        private static List<Pos> PickNonConvexHiddenBlock(PuzzleGrid grid, int maxRows, int maxCols, List<Cell> palette, Random rng)
        {
            int targetRows = maxRows;
            int targetCols = maxCols;
            if (!HasAnyInteriorRectangle(grid, targetRows, targetCols))
            {
                int bestArea = 0;
                for (int r = maxRows; r >= 1; r--)
                {
                    for (int c = maxCols; c >= 1; c--)
                    {
                        if (r * c > bestArea && HasAnyInteriorRectangle(grid, r, c))
                        {
                            bestArea = r * c;
                            targetRows = r;
                            targetCols = c;
                        }
                    }
                }
                if (bestArea == 0) return null;
            }

            var candidates = new List<List<Pos>>();
            for (int top = 1; top <= grid.Size - 1 - targetRows; top++)
            {
                for (int left = 1; left <= grid.Size - 1 - targetCols; left++)
                {
                    List<Pos> block = TryBuildHiddenBlock(grid, top, left, targetRows, targetCols, palette, true);
                    if (block != null) candidates.Add(block);
                }
            }
            return candidates.Count == 0 ? null : candidates[rng.Next(candidates.Count)];
        }

        /// <summary>The puzzle for numbered Deduce-it level <paramref name="level"/>; always the same puzzle for the same level.</summary>
        public static HiddenPuzzle ForLevel(LevelCatalog catalog, int level)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            HiddenTier tier = catalog.GetHiddenTier(level);
            return Generate(tier.Parameters, tier.BlockRows, tier.BlockCols, SeedForLevel(level));
        }

        public static int SeedForLevel(int level)
        {
            return unchecked(level * 6007 + 15485863);
        }

        private static bool Contains(IReadOnlyList<CellType> types, CellType type)
        {
            for (int i = 0; i < types.Count; i++) if (types[i] == type) return true;
            return false;
        }

        private static int IndexIn(List<Cell> palette, Cell cell)
        {
            for (int i = 0; i < palette.Count; i++)
                if (palette[i].Type == cell.Type && SameOrientation(cell.Type, palette[i].Orientation, cell.Orientation)) return i;
            return -1;
        }

        private static bool SameOrientation(CellType type, Orientation a, Orientation b)
        {
            return Canonical(type, a) == Canonical(type, b);
        }

        private static Orientation Canonical(CellType type, Orientation o)
        {
            if (type == CellType.Bumper || type == CellType.ActivatedBumper)
            {
                if (o == Orientation.DownLeft) return Orientation.UpRight;
                if (o == Orientation.UpLeft) return Orientation.DownRight;
            }
            return o;
        }
    }
}
