namespace LaserTrace.Core
{
    /// <summary>
    /// Orientation of a cell's object. Integer values match the codes used in grids.json
    /// (and by the original iOS app), so they can be serialized safely.
    /// </summary>
    public enum Orientation
    {
        None = -1,
        DownRight = 0,      // bumper "\"
        UpRight = 1,        // bumper "/"
        Vertical = 2,       // tunnel
        Horizontal = 3,     // tunnel
        TopRight = 4,       // directional / triangle bumper (right angle in the top-right corner)
        TopLeft = 5,
        BottomRight = 6,
        BottomLeft = 7,
        UpLeft = 8,         // bumper "\" (alias of DownRight, only produced by visual rotation)
        DownLeft = 9,       // bumper "/" (alias of UpRight, only produced by visual rotation)
        SplitterUp = 10,
        SplitterRight = 11,
        SplitterDown = 12,
        SplitterLeft = 13
    }

    public static class OrientationExtensions
    {
        /// <summary>
        /// Rotates an orientation 90 degrees clockwise. Bumpers only toggle between "/" and "\"
        /// (a 90 degree rotation of a diagonal mirror), exactly like the original backend.
        /// </summary>
        public static Orientation RotateClockwise(this Orientation o)
        {
            switch (o)
            {
                case Orientation.Horizontal: return Orientation.Vertical;
                case Orientation.Vertical: return Orientation.Horizontal;

                case Orientation.UpRight:
                case Orientation.DownLeft:
                    return Orientation.DownRight;
                case Orientation.DownRight:
                case Orientation.UpLeft:
                    return Orientation.UpRight;

                case Orientation.TopRight: return Orientation.BottomRight;
                case Orientation.BottomRight: return Orientation.BottomLeft;
                case Orientation.BottomLeft: return Orientation.TopLeft;
                case Orientation.TopLeft: return Orientation.TopRight;

                case Orientation.SplitterUp: return Orientation.SplitterRight;
                case Orientation.SplitterRight: return Orientation.SplitterDown;
                case Orientation.SplitterDown: return Orientation.SplitterLeft;
                case Orientation.SplitterLeft: return Orientation.SplitterUp;

                default: return o;
            }
        }

        /// <summary>Inverse of <see cref="RotateClockwise"/>.</summary>
        public static Orientation RotateCounterClockwise(this Orientation o)
        {
            switch (o)
            {
                case Orientation.Horizontal: return Orientation.Vertical;
                case Orientation.Vertical: return Orientation.Horizontal;

                case Orientation.UpRight:
                case Orientation.DownLeft:
                    return Orientation.DownRight;
                case Orientation.DownRight:
                case Orientation.UpLeft:
                    return Orientation.UpRight;

                case Orientation.TopRight: return Orientation.TopLeft;
                case Orientation.TopLeft: return Orientation.BottomLeft;
                case Orientation.BottomLeft: return Orientation.BottomRight;
                case Orientation.BottomRight: return Orientation.TopRight;

                case Orientation.SplitterUp: return Orientation.SplitterLeft;
                case Orientation.SplitterLeft: return Orientation.SplitterDown;
                case Orientation.SplitterDown: return Orientation.SplitterRight;
                case Orientation.SplitterRight: return Orientation.SplitterUp;

                default: return o;
            }
        }

        /// <summary>Rotates by a number of quarter turns; a negative count turns the other way.</summary>
        public static Orientation RotateClockwise(this Orientation o, int times)
        {
            for (int i = 0; i < times; i++) o = o.RotateClockwise();
            for (int i = 0; i > times; i--) o = o.RotateCounterClockwise();
            return o;
        }

        /// <summary>Rotates by a number of quarter turns; a negative count turns the other way.</summary>
        public static Orientation RotateCounterClockwise(this Orientation o, int times)
        {
            return o.RotateClockwise(-times);
        }

        /// <summary>
        /// Orientation a splitter takes when the laser arrives travelling in <paramref name="incoming"/>.
        /// The orientation names the side the beam comes from (incoming Down => SplitterUp).
        /// </summary>
        public static Orientation SplitterFacing(Direction incoming)
        {
            switch (incoming)
            {
                case Direction.Up: return Orientation.SplitterDown;
                case Direction.Down: return Orientation.SplitterUp;
                case Direction.Left: return Orientation.SplitterRight;
                case Direction.Right: return Orientation.SplitterLeft;
                default: return Orientation.SplitterUp;
            }
        }
    }
}
