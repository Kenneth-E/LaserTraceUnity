namespace LaserTrace.Core
{
    /// <summary>Direction of laser travel. Rows grow downward, columns grow rightward.</summary>
    public enum Direction
    {
        Up = 0,
        Down = 1,
        Left = 2,
        Right = 3,
        None = 4
    }

    public static class DirectionExtensions
    {
        public static Direction Opposite(this Direction d)
        {
            switch (d)
            {
                case Direction.Up: return Direction.Down;
                case Direction.Down: return Direction.Up;
                case Direction.Left: return Direction.Right;
                case Direction.Right: return Direction.Left;
                default: return d;
            }
        }

        /// <summary>Rotates 90 degrees clockwise: Up -> Right -> Down -> Left -> Up.</summary>
        public static Direction RotateClockwise(this Direction d)
        {
            switch (d)
            {
                case Direction.Up: return Direction.Right;
                case Direction.Right: return Direction.Down;
                case Direction.Down: return Direction.Left;
                case Direction.Left: return Direction.Up;
                default: return d;
            }
        }

        public static Direction RotateCounterClockwise(this Direction d)
        {
            switch (d)
            {
                case Direction.Up: return Direction.Left;
                case Direction.Left: return Direction.Down;
                case Direction.Down: return Direction.Right;
                case Direction.Right: return Direction.Up;
                default: return d;
            }
        }

        public static int RowDelta(this Direction d)
        {
            switch (d)
            {
                case Direction.Up: return -1;
                case Direction.Down: return 1;
                default: return 0;
            }
        }

        public static int ColDelta(this Direction d)
        {
            switch (d)
            {
                case Direction.Left: return -1;
                case Direction.Right: return 1;
                default: return 0;
            }
        }

        public static bool IsVertical(this Direction d)
        {
            return d == Direction.Up || d == Direction.Down;
        }
    }
}
