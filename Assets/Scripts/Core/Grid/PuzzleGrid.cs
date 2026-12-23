using System;
using System.Collections.Generic;
using System.Text;

namespace LaserTrace.Core
{
    /// <summary>
    /// Immutable initial state of a puzzle board: what the player sees before the laser fires.
    /// Use <see cref="LaserSimulator"/> to find out where the laser goes.
    /// </summary>
    public sealed class PuzzleGrid
    {
        private readonly Cell[,] _cells;
        private readonly Dictionary<Pos, Pos> _teleporterPartners = new Dictionary<Pos, Pos>();

        public int Size { get; private set; }
        public Pos Entry { get; private set; }
        /// <summary>Direction the laser travels when it enters the board.</summary>
        public Direction EntryDirection { get; private set; }

        /// <summary>
        /// Builds a grid from a square cell array. Exactly one <see cref="CellType.Entry"/> cell must exist
        /// on a non-corner edge cell.
        /// </summary>
        public PuzzleGrid(Cell[,] cells)
        {
            if (cells == null) throw new ArgumentNullException("cells");
            int rows = cells.GetLength(0);
            int cols = cells.GetLength(1);
            if (rows != cols) throw new ArgumentException("Grid must be square (got " + rows + "x" + cols + ")", "cells");
            if (rows < 3) throw new ArgumentException("Grid must be at least 3x3", "cells");

            Size = rows;
            _cells = (Cell[,])cells.Clone();

            bool foundEntry = false;
            var byIndex = new Dictionary<int, List<Pos>>();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    Cell cell = _cells[r, c];
                    if (cell.Type == CellType.Entry)
                    {
                        if (foundEntry) throw new ArgumentException("Grid has more than one entry cell", "cells");
                        foundEntry = true;
                        Entry = new Pos(r, c);
                    }
                    if (cell.Type == CellType.Teleporter && cell.TeleporterIndex >= 0)
                    {
                        List<Pos> list;
                        if (!byIndex.TryGetValue(cell.TeleporterIndex, out list))
                        {
                            list = new List<Pos>();
                            byIndex[cell.TeleporterIndex] = list;
                        }
                        list.Add(new Pos(r, c));
                    }
                }
            }

            if (!foundEntry) throw new ArgumentException("Grid has no entry cell", "cells");
            if (!HasInteriorCell())
                throw new ArgumentException("Grid must have at least one interior cell", "cells");
            if (!CanBeEntry(Entry))
                throw new ArgumentException("Entry " + Entry + " must be on a non-corner edge cell with a unique interior neighbor", "cells");

            EntryDirection = EntryDirectionFor(Entry);

            foreach (KeyValuePair<int, List<Pos>> kv in byIndex)
            {
                if (kv.Value.Count != 2) continue; // unpaired teleporters are reported by Validate()
                _teleporterPartners[kv.Value[0]] = kv.Value[1];
                _teleporterPartners[kv.Value[1]] = kv.Value[0];
            }
        }

        /// <summary>The direction a laser travels when entering from the given edge cell.</summary>
        public static Direction DirectionFromEdge(Pos edge, int size)
        {
            if (edge.Row == 0) return Direction.Down;
            if (edge.Row == size - 1) return Direction.Up;
            if (edge.Col == 0) return Direction.Right;
            return Direction.Left;
        }

        public Cell this[int row, int col]
        {
            get { return _cells[row, col]; }
        }

        public Cell this[Pos p]
        {
            get { return _cells[p.Row, p.Col]; }
        }

        public bool InBounds(Pos p)
        {
            return p.Row >= 0 && p.Row < Size && p.Col >= 0 && p.Col < Size;
        }

        public bool IsVoid(Pos p)
        {
            return InBounds(p) && _cells[p.Row, p.Col].Type == CellType.Void;
        }

        public bool InBoard(Pos p)
        {
            return InBounds(p) && _cells[p.Row, p.Col].Type != CellType.Void;
        }

        public bool IsInterior(Pos p)
        {
            return p.Row > 0 && p.Row < Size - 1 && p.Col > 0 && p.Col < Size - 1 &&
                   _cells[p.Row, p.Col].Type != CellType.Void &&
                   _cells[p.Row - 1, p.Col].Type != CellType.Void &&
                   _cells[p.Row + 1, p.Col].Type != CellType.Void &&
                   _cells[p.Row, p.Col - 1].Type != CellType.Void &&
                   _cells[p.Row, p.Col + 1].Type != CellType.Void;
        }

        public bool IsEdge(Pos p)
        {
            return InBoard(p) && !IsInterior(p);
        }

        public int InteriorNeighborCount(Pos p)
        {
            if (!InBounds(p)) return 0;
            int count = 0;
            if (IsInterior(new Pos(p.Row - 1, p.Col))) count++;
            if (IsInterior(new Pos(p.Row + 1, p.Col))) count++;
            if (IsInterior(new Pos(p.Row, p.Col - 1))) count++;
            if (IsInterior(new Pos(p.Row, p.Col + 1))) count++;
            return count;
        }

        public bool IsCorner(Pos p)
        {
            return IsEdge(p) && InteriorNeighborCount(p) == 0;
        }

        public bool CanBeEntry(Pos p)
        {
            return IsEdge(p) && InteriorNeighborCount(p) == 1;
        }

        /// <summary>The inward direction from a valid entry edge cell (<see cref="CanBeEntry"/>) to its unique interior neighbor.</summary>
        public Direction EntryDirectionFor(Pos edge)
        {
            if (!CanBeEntry(edge))
                throw new ArgumentException("Cell " + edge + " cannot be an entry cell", "edge");
            if (IsInterior(new Pos(edge.Row + 1, edge.Col))) return Direction.Down;
            if (IsInterior(new Pos(edge.Row - 1, edge.Col))) return Direction.Up;
            if (IsInterior(new Pos(edge.Row, edge.Col + 1))) return Direction.Right;
            return Direction.Left;
        }

        private bool HasInteriorCell()
        {
            for (int r = 1; r < Size - 1; r++)
                for (int c = 1; c < Size - 1; c++)
                    if (IsInterior(new Pos(r, c))) return true;
            return false;
        }

        public bool TryGetTeleporterPartner(Pos p, out Pos partner)
        {
            return _teleporterPartners.TryGetValue(p, out partner);
        }

        public bool Contains(CellType type)
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (_cells[r, c].Type == type) return true;
            return false;
        }

        public int Count(CellType type)
        {
            int n = 0;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (_cells[r, c].Type == type) n++;
            return n;
        }

        /// <summary>Number of placed objects (every cell that is not empty / entry / exit / path marker).</summary>
        public int CountObjects()
        {
            int n = 0;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (_cells[r, c].Type.IsPlaceableObject()) n++;
            return n;
        }

        public Cell[,] ToArray()
        {
            return (Cell[,])_cells.Clone();
        }

        /// <summary>Structural problems that would make the board unplayable (empty list = fine).</summary>
        public List<string> Validate()
        {
            var issues = new List<string>();
            var counts = new Dictionary<int, int>();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    Cell cell = _cells[r, c];
                    var p = new Pos(r, c);
                    if (cell.Type == CellType.Teleporter)
                    {
                        if (cell.TeleporterIndex < 0) issues.Add("Teleporter at " + p + " has no index");
                        else
                        {
                            int n;
                            counts.TryGetValue(cell.TeleporterIndex, out n);
                            counts[cell.TeleporterIndex] = n + 1;
                        }
                    }
                    if (cell.Type.IsPlaceableObject() && IsEdge(p))
                        issues.Add(cell.Type + " at " + p + " is on the edge");
                }
            }
            foreach (KeyValuePair<int, int> kv in counts)
                if (kv.Value != 2)
                    issues.Add("Teleporter index " + kv.Key + " appears " + kv.Value + " times (needs exactly 2)");
            return issues;
        }

        /// <summary>Compact multi-line rendering for logs and test failure messages.</summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    sb.Append(Symbol(_cells[r, c]));
                    sb.Append(' ');
                }
                sb.Append('\n');
            }
            return sb.ToString();
        }

        private static string Symbol(Cell cell)
        {
            switch (cell.Type)
            {
                case CellType.Empty: return ".";
                case CellType.Void: return "_";
                case CellType.InBallPath: return ",";
                case CellType.Entry: return "E";
                case CellType.Exit: return "X";
                case CellType.Wall: return "#";
                case CellType.RotatorButton: return "R";
                case CellType.CounterRotatorButton: return "r";
                case CellType.Teleporter: return "t" + cell.TeleporterIndex;
                case CellType.Bumper: return cell.Orientation == Orientation.UpRight || cell.Orientation == Orientation.DownLeft ? "/" : "\\";
                case CellType.ActivatedBumper: return cell.Orientation == Orientation.UpRight || cell.Orientation == Orientation.DownLeft ? "a/" : "a\\";
                case CellType.Tunnel: return cell.Orientation == Orientation.Horizontal ? "-" : "|";
                case CellType.DirectionalBumper: return "D" + Corner(cell.Orientation);
                case CellType.TriangleBumper: return "T" + Corner(cell.Orientation);
                case CellType.Splitter: return "S" + SplitterArrow(cell.Orientation);
                default: return "?";
            }
        }

        private static string Corner(Orientation o)
        {
            switch (o)
            {
                case Orientation.TopLeft: return "tl";
                case Orientation.TopRight: return "tr";
                case Orientation.BottomLeft: return "bl";
                case Orientation.BottomRight: return "br";
                default: return "?";
            }
        }

        private static string SplitterArrow(Orientation o)
        {
            switch (o)
            {
                case Orientation.SplitterUp: return "^";
                case Orientation.SplitterDown: return "v";
                case Orientation.SplitterLeft: return "<";
                case Orientation.SplitterRight: return ">";
                default: return "?";
            }
        }
    }
}
