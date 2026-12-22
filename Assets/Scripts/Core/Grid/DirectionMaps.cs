using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// How each object redirects a laser. Port of the original DirectionMaps.h plus the
    /// special cases that lived in Grid::getNewDirection (wall, rotator, pass-through defaults).
    /// Stateful behaviour (activated bumper's first pass, rotator side effects, splitter) is
    /// handled by <see cref="LaserEngine"/>, not here.
    /// </summary>
    public static class DirectionMaps
    {
        private const int TypeCount = 13;           // CellType 0..12
        private const int OrientationCount = 15;    // Orientation -1..13, stored with +1 offset
        private const int Unmapped = 4;             // == (int)Direction.None

        // [type, orientation + 1, incoming] -> outgoing direction (or Unmapped)
        private static readonly byte[,,] Table = new byte[TypeCount, OrientationCount, 4];

        static DirectionMaps()
        {
            for (int t = 0; t < TypeCount; t++)
                for (int o = 0; o < OrientationCount; o++)
                    for (int d = 0; d < 4; d++)
                        Table[t, o, d] = Unmapped;

            const Direction U = Direction.Up, D = Direction.Down, L = Direction.Left, R = Direction.Right;

            // Mirror bumpers. Arguments are the outgoing direction for incoming (Up, Down, Left, Right).
            foreach (CellType bumper in new[] { CellType.Bumper, CellType.ActivatedBumper })
            {
                Add(bumper, Orientation.UpRight, R, L, D, U);     // "/"
                Add(bumper, Orientation.DownLeft, R, L, D, U);    // "/" (visual alias)
                Add(bumper, Orientation.DownRight, L, R, U, D);   // "\"
                Add(bumper, Orientation.UpLeft, L, R, U, D);      // "\" (visual alias)
            }

            // Directional bumper: diagonal face deflects, the two open faces let the laser pass.
            Add(CellType.DirectionalBumper, Orientation.TopLeft, R, D, D, R);
            Add(CellType.DirectionalBumper, Orientation.TopRight, L, D, L, D);
            Add(CellType.DirectionalBumper, Orientation.BottomLeft, U, R, U, R);
            Add(CellType.DirectionalBumper, Orientation.BottomRight, U, L, L, U);

            // Tunnel: passes along its axis, reflects back when hit from the side.
            Add(CellType.Tunnel, Orientation.Horizontal, D, U, L, R);
            Add(CellType.Tunnel, Orientation.Vertical, U, D, R, L);

            // Teleporter: direction is unchanged (the jump itself is handled by the engine).
            Add(CellType.Teleporter, Orientation.None, U, D, L, R);

            // Triangle bumper: diagonal face deflects, the two flat faces reflect straight back.
            Add(CellType.TriangleBumper, Orientation.TopLeft, R, U, D, L);
            Add(CellType.TriangleBumper, Orientation.TopRight, L, U, R, D);
            Add(CellType.TriangleBumper, Orientation.BottomLeft, D, R, U, L);
            Add(CellType.TriangleBumper, Orientation.BottomRight, D, L, R, U);
        }

        private static void Add(CellType type, Orientation orientation,
            Direction fromUp, Direction fromDown, Direction fromLeft, Direction fromRight)
        {
            int t = (int)type;
            int o = (int)orientation + 1;
            Table[t, o, (int)Direction.Up] = (byte)fromUp;
            Table[t, o, (int)Direction.Down] = (byte)fromDown;
            Table[t, o, (int)Direction.Left] = (byte)fromLeft;
            Table[t, o, (int)Direction.Right] = (byte)fromRight;
        }

        /// <summary>
        /// Looks up the stateless redirect for a laser travelling <paramref name="incoming"/> into a cell.
        /// Returns false when the table has no entry (callers treat that as pass-through).
        /// </summary>
        public static bool TryResolve(CellType type, Orientation orientation, Direction incoming, out Direction outgoing)
        {
            outgoing = incoming;
            if (incoming == Direction.None) return false;
            int t = (int)type;
            int o = (int)orientation + 1;
            if (t < 0 || t >= TypeCount || o < 0 || o >= OrientationCount) return false;
            int result = Table[t, o, (int)incoming];
            if (result == Unmapped) return false;
            outgoing = (Direction)result;
            return true;
        }

        /// <summary>
        /// Outgoing direction for a stateless interaction. Walls reverse the laser; anything the table
        /// does not know about (empty cells, rotators, objects without an orientation) lets it pass.
        /// </summary>
        public static Direction Resolve(CellType type, Orientation orientation, Direction incoming)
        {
            if (type == CellType.Wall) return incoming.Opposite();
            Direction outgoing;
            return TryResolve(type, orientation, incoming, out outgoing) ? outgoing : incoming;
        }

        /// <summary>
        /// Directions of the two beams a splitter creates. Vertical arrivals split left/right,
        /// horizontal arrivals split up/down. The first value is the "primary" beam.
        /// </summary>
        public static void SplitDirections(Direction incoming, out Direction primary, out Direction secondary)
        {
            switch (incoming)
            {
                case Direction.Up:
                case Direction.Down:
                    primary = Direction.Left;
                    secondary = Direction.Right;
                    break;
                case Direction.Left:
                case Direction.Right:
                    primary = Direction.Up;
                    secondary = Direction.Down;
                    break;
                default:
                    throw new ArgumentException("Splitter needs a real incoming direction", "incoming");
            }
        }
    }
}
