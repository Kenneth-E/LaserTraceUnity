using System;
using System.Collections.Generic;
using System.Text;

namespace LaserTrace.Core
{
    /// <summary>
    /// A compact text format for boards, used for hand-authored puzzles (story panels) and tests. One string per row,
    /// cells separated by spaces:
    /// <code>
    ///   .            empty floor             E            entry (non-corner edge)
    ///   X            exit / target marker    #            wall
    ///   _            void (outside board)
    ///   /  \         bumper                  a/  a\       activated bumper
    ///   -  |         tunnel                  t0 .. t9     teleporter (same digit = pair)
    ///   R            clockwise rotator       r            counter-clockwise rotator
    ///   Dtl Dtr Dbl Dbr   directional bumper (right angle in that corner)
    ///   Ttl Ttr Tbl Tbr   triangle bumper
    ///   S^ Sv S&lt; S&gt;       splitter
    /// </code>
    /// </summary>
    public static class GridText
    {
        /// <summary>Every token, in palette order (handy for editors).</summary>
        public static readonly string[] AllTokens =
        {
            ".", "_", "E", "X", "/", "\\", "a/", "a\\", "-", "|", "#", "R", "r",
            "Dtl", "Dtr", "Dbr", "Dbl", "Ttl", "Ttr", "Tbr", "Tbl",
            "t0", "t1", "t2", "t3", "t4", "S^", "S>", "Sv", "S<"
        };

        public static Cell[,] ParseCells(IList<string> rows)
        {
            if (rows == null || rows.Count == 0) throw new FormatException("A board needs at least one row");
            int size = rows.Count;
            var cells = new Cell[size, size];
            for (int r = 0; r < size; r++)
            {
                string[] tokens = Split(rows[r]);
                if (tokens.Length != size)
                    throw new FormatException("Row " + r + " has " + tokens.Length + " cells, expected " + size + " (boards are square)");
                for (int c = 0; c < size; c++)
                {
                    Cell cell;
                    if (!TryParseToken(tokens[c], out cell))
                        throw new FormatException("Row " + r + ", column " + c + ": unknown cell \"" + tokens[c] + "\"");
                    cells[r, c] = cell;
                }
            }
            return cells;
        }

        public static PuzzleGrid Parse(IList<string> rows)
        {
            return new PuzzleGrid(ParseCells(rows));
        }

        public static string[] Split(string row)
        {
            return (row ?? "").Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        }

        public static bool TryParseToken(string token, out Cell cell)
        {
            cell = Cell.Empty;
            switch (token)
            {
                case ".": cell = new Cell(CellType.Empty); return true;
                case "_": cell = new Cell(CellType.Void); return true;
                case ",": cell = new Cell(CellType.InBallPath); return true;
                case "E": cell = new Cell(CellType.Entry); return true;
                case "X": cell = new Cell(CellType.Exit); return true;
                case "/": cell = new Cell(CellType.Bumper, Orientation.UpRight); return true;
                case "\\": cell = new Cell(CellType.Bumper, Orientation.DownRight); return true;
                case "a/": cell = new Cell(CellType.ActivatedBumper, Orientation.UpRight); return true;
                case "a\\": cell = new Cell(CellType.ActivatedBumper, Orientation.DownRight); return true;
                case "-": cell = new Cell(CellType.Tunnel, Orientation.Horizontal); return true;
                case "|": cell = new Cell(CellType.Tunnel, Orientation.Vertical); return true;
                case "R": cell = new Cell(CellType.RotatorButton); return true;
                case "r": cell = new Cell(CellType.CounterRotatorButton); return true;
                case "#": cell = new Cell(CellType.Wall); return true;
                case "Dtl": cell = new Cell(CellType.DirectionalBumper, Orientation.TopLeft); return true;
                case "Dtr": cell = new Cell(CellType.DirectionalBumper, Orientation.TopRight); return true;
                case "Dbl": cell = new Cell(CellType.DirectionalBumper, Orientation.BottomLeft); return true;
                case "Dbr": cell = new Cell(CellType.DirectionalBumper, Orientation.BottomRight); return true;
                case "Ttl": cell = new Cell(CellType.TriangleBumper, Orientation.TopLeft); return true;
                case "Ttr": cell = new Cell(CellType.TriangleBumper, Orientation.TopRight); return true;
                case "Tbl": cell = new Cell(CellType.TriangleBumper, Orientation.BottomLeft); return true;
                case "Tbr": cell = new Cell(CellType.TriangleBumper, Orientation.BottomRight); return true;
                case "S^": cell = new Cell(CellType.Splitter, Orientation.SplitterUp); return true;
                case "Sv": cell = new Cell(CellType.Splitter, Orientation.SplitterDown); return true;
                case "S<": cell = new Cell(CellType.Splitter, Orientation.SplitterLeft); return true;
                case "S>": cell = new Cell(CellType.Splitter, Orientation.SplitterRight); return true;
            }
            if (token != null && token.Length == 2 && token[0] == 't' && char.IsDigit(token[1]))
            {
                cell = new Cell(CellType.Teleporter, Orientation.None, token[1] - '0');
                return true;
            }
            return false;
        }

        /// <summary>The token for a cell (inverse of <see cref="TryParseToken"/>; unknown combinations become ".").</summary>
        public static string Token(Cell cell)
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
                case CellType.Teleporter: return "t" + Math.Max(0, Math.Min(9, cell.TeleporterIndex));
                case CellType.Bumper: return IsSlash(cell.Orientation) ? "/" : "\\";
                case CellType.ActivatedBumper: return IsSlash(cell.Orientation) ? "a/" : "a\\";
                case CellType.Tunnel: return cell.Orientation == Orientation.Vertical ? "|" : "-";
                case CellType.DirectionalBumper: return "D" + Corner(cell.Orientation);
                case CellType.TriangleBumper: return "T" + Corner(cell.Orientation);
                case CellType.Splitter:
                    switch (cell.Orientation)
                    {
                        case Orientation.SplitterDown: return "Sv";
                        case Orientation.SplitterLeft: return "S<";
                        case Orientation.SplitterRight: return "S>";
                        default: return "S^";
                    }
                default: return ".";
            }
        }

        public static string[] Format(Cell[,] cells)
        {
            int size = cells.GetLength(0);
            var rows = new string[size];
            var sb = new StringBuilder();
            for (int r = 0; r < size; r++)
            {
                sb.Length = 0;
                for (int c = 0; c < size; c++)
                {
                    if (c > 0) sb.Append(' ');
                    sb.Append(Token(cells[r, c]));
                }
                rows[r] = sb.ToString();
            }
            return rows;
        }

        public static string[] Format(PuzzleGrid grid)
        {
            return Format(grid.ToArray());
        }

        /// <summary>An empty board of the given size with an entry at the top, a starting point for authoring.</summary>
        public static string[] Blank(int size)
        {
            if (size < 3) throw new ArgumentOutOfRangeException("size");
            var cells = new Cell[size, size];
            cells[0, size / 2] = new Cell(CellType.Entry);
            return Format(cells);
        }

        private static bool IsSlash(Orientation o)
        {
            return o == Orientation.UpRight || o == Orientation.DownLeft;
        }

        private static string Corner(Orientation o)
        {
            switch (o)
            {
                case Orientation.TopRight: return "tr";
                case Orientation.BottomLeft: return "bl";
                case Orientation.BottomRight: return "br";
                default: return "tl";
            }
        }
    }
}
