using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>Colours shared by every screen (dark neon, like the original).</summary>
    public static class Theme
    {
        public static readonly Color Background = new Color(0.03f, 0.04f, 0.07f, 1f);
        public static readonly Color Panel = new Color(0.07f, 0.09f, 0.15f, 0.96f);
        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.72f);

        public static readonly Color Cell = new Color(0.085f, 0.105f, 0.17f, 1f);
        public static readonly Color CellEdge = new Color(0.14f, 0.18f, 0.30f, 1f);
        public static readonly Color CellCorner = new Color(0.05f, 0.06f, 0.10f, 1f);
        public static readonly Color CellEntry = new Color(0.08f, 0.32f, 0.18f, 1f);

        public static readonly Color Yellow = new Color(1f, 0.86f, 0.20f, 1f);
        public static readonly Color Orange = new Color(1f, 0.55f, 0.10f, 1f);
        public static readonly Color Cyan = new Color(0.25f, 0.90f, 1f, 1f);
        public static readonly Color Green = new Color(0.30f, 1f, 0.50f, 1f);
        public static readonly Color Red = new Color(1f, 0.30f, 0.30f, 1f);
        public static readonly Color White = new Color(0.92f, 0.95f, 1f, 1f);
        public static readonly Color Grey = new Color(0.55f, 0.60f, 0.70f, 1f);

        public static readonly Color Laser = new Color(1f, 0.25f, 0.22f, 1f);

        public static readonly Color ButtonBlue = new Color(0.12f, 0.30f, 0.65f, 1f);
        public static readonly Color ButtonRed = new Color(0.60f, 0.15f, 0.18f, 1f);
        public static readonly Color ButtonGreen = new Color(0.12f, 0.50f, 0.28f, 1f);
        public static readonly Color ButtonGrey = new Color(0.22f, 0.25f, 0.33f, 1f);

        public static readonly Color[] TeleporterColors =
        {
            new Color(0.35f, 0.85f, 1f),
            new Color(1f, 0.45f, 0.85f),
            new Color(0.55f, 1f, 0.45f),
            new Color(1f, 0.75f, 0.30f),
            new Color(0.75f, 0.55f, 1f)
        };
    }
}
