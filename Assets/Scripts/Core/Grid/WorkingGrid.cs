using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// Mutable board used by the laser engine and the generator. It tracks the *current* orientation
    /// (changed by rotator buttons while the laser runs) separately from the *start* orientation
    /// (what the player sees before the laser fires). Internal: the public model is <see cref="PuzzleGrid"/>.
    /// </summary>
    internal sealed class WorkingGrid
    {
        public readonly int Size;
        public readonly CellType[,] Types;
        public readonly Orientation[,] Current;
        public readonly Orientation[,] Start;
        public readonly int[,] TeleIndex;
        public readonly Pos[,] Partner;
        public readonly bool[,] Activated;

        public Pos Entry = Pos.Invalid;
        public Direction EntryDirection = Direction.None;

        public WorkingGrid(int size)
        {
            Size = size;
            Types = new CellType[size, size];
            Current = new Orientation[size, size];
            Start = new Orientation[size, size];
            TeleIndex = new int[size, size];
            Partner = new Pos[size, size];
            Activated = new bool[size, size];
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    Current[r, c] = Orientation.None;
                    Start[r, c] = Orientation.None;
                    TeleIndex[r, c] = -1;
                    Partner[r, c] = Pos.Invalid;
                }
            }
        }

        public static WorkingGrid FromPuzzle(PuzzleGrid grid)
        {
            var w = new WorkingGrid(grid.Size);
            for (int r = 0; r < grid.Size; r++)
            {
                for (int c = 0; c < grid.Size; c++)
                {
                    Cell cell = grid[r, c];
                    w.Types[r, c] = cell.Type;
                    w.Current[r, c] = cell.Orientation;
                    w.Start[r, c] = cell.Orientation;
                    w.TeleIndex[r, c] = cell.TeleporterIndex;
                    Pos partner;
                    if (cell.Type == CellType.Teleporter && grid.TryGetTeleporterPartner(new Pos(r, c), out partner))
                        w.Partner[r, c] = partner;
                }
            }
            w.Entry = grid.Entry;
            w.EntryDirection = grid.EntryDirection;
            return w;
        }

        /// <summary>Snapshot using the start orientations (the state before the laser fires).</summary>
        public PuzzleGrid ToPuzzleGrid()
        {
            var cells = new Cell[Size, Size];
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    cells[r, c] = new Cell(Types[r, c], Start[r, c], TeleIndex[r, c]);
            return new PuzzleGrid(cells);
        }

        public bool InBounds(Pos p)
        {
            return p.Row >= 0 && p.Row < Size && p.Col >= 0 && p.Col < Size;
        }

        public bool IsEdge(Pos p)
        {
            return p.Row == 0 || p.Row == Size - 1 || p.Col == 0 || p.Col == Size - 1;
        }

        public bool IsInterior(Pos p)
        {
            return p.Row > 0 && p.Row < Size - 1 && p.Col > 0 && p.Col < Size - 1;
        }

        public CellType TypeAt(Pos p)
        {
            return Types[p.Row, p.Col];
        }

        /// <summary>Places an object. <paramref name="current"/> is how it behaves right now; the start orientation
        /// is derived by undoing the net clockwise quarter turns (<paramref name="rotationsSoFar"/>, negative after counter-clockwise rotators) that already happened.</summary>
        public void PlaceObject(Pos p, CellType type, Orientation current, int rotationsSoFar)
        {
            Types[p.Row, p.Col] = type;
            Current[p.Row, p.Col] = current;
            Start[p.Row, p.Col] = type.IsRotatable()
                ? current.RotateCounterClockwise(rotationsSoFar)
                : current;
        }
    }
}
