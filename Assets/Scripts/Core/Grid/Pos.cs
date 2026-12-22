using System;

namespace LaserTrace.Core
{
    /// <summary>A grid coordinate (row, column). Row 0 is the top row, column 0 the left column.</summary>
    public readonly struct Pos : IEquatable<Pos>
    {
        public static readonly Pos Invalid = new Pos(-1, -1);

        public readonly int Row;
        public readonly int Col;

        public Pos(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public bool IsValid
        {
            get { return Row >= 0 && Col >= 0; }
        }

        /// <summary>The neighbouring position one step in <paramref name="direction"/> (no bounds checking).</summary>
        public Pos Step(Direction direction)
        {
            return new Pos(Row + direction.RowDelta(), Col + direction.ColDelta());
        }

        public bool Equals(Pos other)
        {
            return Row == other.Row && Col == other.Col;
        }

        public override bool Equals(object obj)
        {
            return obj is Pos && Equals((Pos)obj);
        }

        public override int GetHashCode()
        {
            return (Row * 397) ^ Col;
        }

        public static bool operator ==(Pos a, Pos b)
        {
            return a.Row == b.Row && a.Col == b.Col;
        }

        public static bool operator !=(Pos a, Pos b)
        {
            return !(a == b);
        }

        public override string ToString()
        {
            return "(" + Row + "," + Col + ")";
        }
    }
}
