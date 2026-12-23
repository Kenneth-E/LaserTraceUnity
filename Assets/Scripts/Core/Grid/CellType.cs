namespace LaserTrace.Core
{
    /// <summary>Cell type. Integer values match grids.json / the original app.</summary>
    public enum CellType
    {
        Empty = 0,
        Entry = 1,
        Exit = 2,
        InBallPath = 3,
        Bumper = 4,
        Tunnel = 5,
        Teleporter = 6,
        ActivatedBumper = 7,
        DirectionalBumper = 8,
        RotatorButton = 9,
        Splitter = 10,
        Wall = 11,
        TriangleBumper = 12,
        /// <summary>Like RotatorButton but turns rotatable objects counter-clockwise.</summary>
        CounterRotatorButton = 13,
        /// <summary>Cut-out cell outside the board silhouette on non-convex grids.</summary>
        Void = 14
    }

    public static class CellTypeExtensions
    {
        private static readonly Orientation[] BumperOrientations = { Orientation.UpRight, Orientation.DownRight };
        private static readonly Orientation[] TunnelOrientations = { Orientation.Horizontal, Orientation.Vertical };
        private static readonly Orientation[] CornerOrientations =
        {
            Orientation.TopLeft, Orientation.TopRight, Orientation.BottomLeft, Orientation.BottomRight
        };
        private static readonly Orientation[] NoOrientation = { Orientation.None };

        /// <summary>True for the objects a puzzle generator may place (everything except structural cells).</summary>
        public static bool IsPlaceableObject(this CellType t)
        {
            switch (t)
            {
                case CellType.Bumper:
                case CellType.Tunnel:
                case CellType.Teleporter:
                case CellType.ActivatedBumper:
                case CellType.DirectionalBumper:
                case CellType.RotatorButton:
                case CellType.CounterRotatorButton:
                case CellType.Splitter:
                case CellType.Wall:
                case CellType.TriangleBumper:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>True for objects that rotate 90 degrees clockwise whenever a rotator button is hit.</summary>
        public static bool IsRotatable(this CellType t)
        {
            switch (t)
            {
                case CellType.Tunnel:
                case CellType.Bumper:
                case CellType.ActivatedBumper:
                case CellType.DirectionalBumper:
                case CellType.TriangleBumper:
                case CellType.Splitter:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Orientations a freshly placed object of this type may take.</summary>
        public static Orientation[] ViableOrientations(this CellType t)
        {
            switch (t)
            {
                case CellType.Tunnel: return TunnelOrientations;
                case CellType.Bumper:
                case CellType.ActivatedBumper: return BumperOrientations;
                case CellType.DirectionalBumper:
                case CellType.TriangleBumper: return CornerOrientations;
                default: return NoOrientation;
            }
        }
    }
}
