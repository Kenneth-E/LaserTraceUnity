namespace LaserTrace.Core
{
    /// <summary>
    /// Initial (pre-simulation) state of a grid cell. Runtime state such as "activated" flags
    /// and rotator-driven orientation changes live in the simulator, never in the grid.
    /// </summary>
    public readonly struct Cell
    {
        public static readonly Cell Empty = new Cell(CellType.Empty, Orientation.None, -1);
        public static readonly Cell Void = new Cell(CellType.Void, Orientation.None, -1);

        public readonly CellType Type;
        /// <summary>Orientation the player sees before the laser fires.</summary>
        public readonly Orientation Orientation;
        /// <summary>Teleporter pair id (cells sharing an id are partners); -1 for non-teleporters.</summary>
        public readonly int TeleporterIndex;

        public Cell(CellType type, Orientation orientation = Orientation.None, int teleporterIndex = -1)
        {
            Type = type;
            Orientation = orientation;
            TeleporterIndex = teleporterIndex;
        }

        public override string ToString()
        {
            string s = Type.ToString();
            if (Orientation != Orientation.None) s += ":" + Orientation;
            if (TeleporterIndex >= 0) s += "#" + TeleporterIndex;
            return s;
        }
    }
}
