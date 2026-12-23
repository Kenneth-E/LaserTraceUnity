using System;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Draws every in-game symbol procedurally (anti-aliased signed-distance shapes) so the MVP needs no art assets.
    /// Sprites are white-on-transparent; tint them with Image.color. Swap this class's output for real art later
    /// by changing <see cref="ObjectVisuals"/> only.
    /// </summary>
    public static class ProceduralSprites
    {
        private const int N = 128;
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        private delegate float Sdf(float x, float y);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            Cache.Clear();
        }

        // ------------------------------------------------------------------ public sprites

        public static Sprite Square { get { return Get("square", BuildSquare); } }
        public static Sprite Bumper { get { return Get("bumper", BuildBumper); } }
        public static Sprite ActivatedInactive { get { return Get("activatedInactive", BuildActivatedInactive); } }
        public static Sprite ActivatedActive { get { return Get("activatedActive", BuildActivatedActive); } }
        public static Sprite Tunnel { get { return Get("tunnel", BuildTunnel); } }
        public static Sprite Teleporter { get { return Get("teleporter", BuildTeleporter); } }
        public static Sprite Rotator { get { return Get("rotator", BuildRotator); } }
        public static Sprite RotatorCounter { get { return Get("rotatorCounter", BuildRotatorCounter); } }
        public static Sprite Wall { get { return Get("wall", BuildWall); } }
        public static Sprite Directional { get { return Get("directional", BuildDirectional); } }
        public static Sprite Triangle { get { return Get("triangle", BuildTriangle); } }
        public static Sprite Splitter { get { return Get("splitter", BuildSplitter); } }
        public static Sprite Arrow { get { return Get("arrow", BuildArrow); } }
        public static Sprite Star { get { return Get("star", BuildStar); } }
        public static Sprite Frame { get { return Get("frame", BuildFrame); } }
        public static Sprite Glow { get { return Get("glow", BuildGlow); } }
        public static Sprite Dot { get { return Get("disc", BuildDisc); } }
        // Wordless UI icons (panel screen)
        public static Sprite IconPlay { get { return Get("iconPlay", BuildIconPlay); } }
        public static Sprite IconCheck { get { return Get("iconCheck", BuildIconCheck); } }
        public static Sprite IconCross { get { return Get("iconCross", BuildIconCross); } }
        public static Sprite IconHint { get { return Get("iconHint", BuildIconHint); } }
        public static Sprite DotHollow { get { return Get("dotHollow", BuildDotHollow); } }
        public static Sprite Shard { get { return Get("shard", BuildShard); } }
        public static Sprite ShardOutline { get { return Get("shardOutline", BuildShardOutline); } }

        private static Sprite Get(string key, Func<Sprite> build)
        {
            Sprite sprite;
            if (Cache.TryGetValue(key, out sprite) && sprite != null) return sprite;
            sprite = build();
            sprite.name = "proc_" + key;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            sprite.texture.hideFlags = HideFlags.HideAndDontSave;
            Cache[key] = sprite;
            return sprite;
        }

        // ------------------------------------------------------------------ painter

        private sealed class Painter
        {
            private readonly float[] _alpha = new float[N * N];

            public void Paint(Sdf shape, float alpha = 1f)
            {
                for (int j = 0; j < N; j++)
                {
                    for (int i = 0; i < N; i++)
                    {
                        float coverage = Mathf.Clamp01(0.5f - shape(i + 0.5f, j + 0.5f));
                        if (coverage <= 0f) continue;
                        float a = coverage * alpha;
                        int k = j * N + i;
                        _alpha[k] = a + _alpha[k] * (1f - a);
                    }
                }
            }

            /// <summary>Darkens (reduces alpha of) what is already painted inside the shape.</summary>
            public void Multiply(Sdf shape, float factor)
            {
                for (int j = 0; j < N; j++)
                {
                    for (int i = 0; i < N; i++)
                    {
                        float coverage = Mathf.Clamp01(0.5f - shape(i + 0.5f, j + 0.5f));
                        if (coverage <= 0f) continue;
                        int k = j * N + i;
                        _alpha[k] *= Mathf.Lerp(1f, factor, coverage);
                    }
                }
            }

            public void PaintFunction(Func<float, float, float> alphaAt)
            {
                for (int j = 0; j < N; j++)
                    for (int i = 0; i < N; i++)
                    {
                        float a = Mathf.Clamp01(alphaAt(i + 0.5f, j + 0.5f));
                        int k = j * N + i;
                        _alpha[k] = a + _alpha[k] * (1f - a);
                    }
            }

            public void FlipHorizontal()
            {
                for (int j = 0; j < N; j++)
                    for (int i = 0; i < N / 2; i++)
                    {
                        int a = j * N + i, b = j * N + (N - 1 - i);
                        float tmp = _alpha[a];
                        _alpha[a] = _alpha[b];
                        _alpha[b] = tmp;
                    }
            }

            public Sprite ToSprite()
            {
                var texture = new Texture2D(N, N, TextureFormat.RGBA32, false);
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Bilinear;
                var pixels = new Color32[N * N];
                for (int k = 0; k < pixels.Length; k++)
                    pixels[k] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(_alpha[k]) * 255f));
                texture.SetPixels32(pixels);
                texture.Apply(false, false);
                return Sprite.Create(texture, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        // ------------------------------------------------------------------ shape helpers (coordinates 0..1, y up)

        private static float SegmentDistance(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay;
            float lengthSquared = dx * dx + dy * dy;
            float t = lengthSquared <= 0f ? 0f : Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / lengthSquared);
            float cx = ax + t * dx - px, cy = ay + t * dy - py;
            return Mathf.Sqrt(cx * cx + cy * cy);
        }

        private static Sdf Line(float ax, float ay, float bx, float by, float width)
        {
            ax *= N; ay *= N; bx *= N; by *= N;
            float half = width * N * 0.5f;
            return (x, y) => SegmentDistance(x, y, ax, ay, bx, by) - half;
        }

        private static Sdf Disc(float cx, float cy, float radius)
        {
            cx *= N; cy *= N; radius *= N;
            return (x, y) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - radius;
        }

        private static Sdf Ring(float cx, float cy, float radius, float width)
        {
            cx *= N; cy *= N; radius *= N;
            float half = width * N * 0.5f;
            return (x, y) => Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - radius) - half;
        }

        private static Sdf Box(float cx, float cy, float halfWidth, float halfHeight, float round)
        {
            cx *= N; cy *= N; halfWidth *= N; halfHeight *= N; round *= N;
            return (x, y) =>
            {
                float qx = Mathf.Abs(x - cx) - (halfWidth - round);
                float qy = Mathf.Abs(y - cy) - (halfHeight - round);
                float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - round;
            };
        }

        /// <summary>Convex polygon (any winding).</summary>
        private static Sdf Polygon(params Vector2[] points)
        {
            int count = points.Length;
            var p = new Vector2[count];
            float area = 0f;
            for (int i = 0; i < count; i++)
            {
                p[i] = points[i] * N;
                Vector2 next = points[(i + 1) % count] * N;
                area += p[i].x * next.y - next.x * p[i].y;
            }
            float orientation = area >= 0f ? 1f : -1f;
            return (x, y) =>
            {
                float worst = float.NegativeInfinity;
                for (int i = 0; i < count; i++)
                {
                    Vector2 a = p[i];
                    Vector2 b = p[(i + 1) % count];
                    Vector2 edge = (b - a).normalized;
                    var normal = new Vector2(edge.y, -edge.x) * orientation;
                    worst = Mathf.Max(worst, (x - a.x) * normal.x + (y - a.y) * normal.y);
                }
                return worst;
            };
        }

        private static Sdf Outline(Sdf shape, float width)
        {
            float half = width * N * 0.5f;
            return (x, y) => Mathf.Abs(shape(x, y)) - half;
        }

        // ------------------------------------------------------------------ sprite definitions

        private static Sprite BuildSquare()
        {
            var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color32[16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            texture.filterMode = FilterMode.Point;
            return Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        // Canonical orientations: bumper "/", tunnel horizontal, corner objects top-left, splitter up, arrow down.

        private static Sprite BuildBumper()
        {
            var p = new Painter();
            p.Paint(Line(0.18f, 0.18f, 0.82f, 0.82f, 0.11f));
            return p.ToSprite();
        }

        private static Sprite BuildActivatedInactive()
        {
            var p = new Painter();
            // Dashed ghost mirror: it lets the first laser through.
            p.Paint(Line(0.18f, 0.18f, 0.32f, 0.32f, 0.09f), 0.8f);
            p.Paint(Line(0.43f, 0.43f, 0.57f, 0.57f, 0.09f), 0.8f);
            p.Paint(Line(0.68f, 0.68f, 0.82f, 0.82f, 0.09f), 0.8f);
            p.Paint(Ring(0.5f, 0.5f, 0.34f, 0.03f), 0.5f);
            return p.ToSprite();
        }

        private static Sprite BuildActivatedActive()
        {
            var p = new Painter();
            p.Paint(Line(0.18f, 0.18f, 0.82f, 0.82f, 0.12f));
            p.Paint(Ring(0.5f, 0.5f, 0.34f, 0.04f), 0.9f);
            return p.ToSprite();
        }

        private static Sprite BuildTunnel()
        {
            var p = new Painter();
            p.Paint(Box(0.5f, 0.5f, 0.42f, 0.17f, 0.02f), 0.14f);
            p.Paint(Line(0.08f, 0.33f, 0.92f, 0.33f, 0.075f));
            p.Paint(Line(0.08f, 0.67f, 0.92f, 0.67f, 0.075f));
            return p.ToSprite();
        }

        private static Sprite BuildTeleporter()
        {
            var p = new Painter();
            p.Paint(Ring(0.5f, 0.5f, 0.33f, 0.075f));
            p.Paint(Ring(0.5f, 0.5f, 0.19f, 0.04f), 0.7f);
            p.Paint(Disc(0.5f, 0.5f, 0.09f));
            return p.ToSprite();
        }

        private static Sprite BuildRotatorCounter()
        {
            // The clockwise rotator mirrored left-to-right turns the other way.
            Painter p = PaintRotator();
            p.FlipHorizontal();
            return p.ToSprite();
        }

        private static Sprite BuildRotator()
        {
            return PaintRotator().ToSprite();
        }

        private static Painter PaintRotator()
        {
            var p = new Painter();
            const float radius = 0.30f;
            float cx = 0.5f * N, cy = 0.5f * N, r = radius * N, half = 0.04f * N;
            const float gapCenter = 90f * Mathf.Deg2Rad;
            const float gapHalf = 38f * Mathf.Deg2Rad;
            p.PaintFunction((x, y) =>
            {
                float dx = x - cx, dy = y - cy;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                float delta = Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, gapCenter * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                if (delta < gapHalf) return 0f;
                return Mathf.Clamp01(0.5f - (Mathf.Abs(distance - r) - half));
            });

            // Arrow head at the clockwise end of the arc, pointing toward the gap.
            float endAngle = gapCenter + gapHalf;
            var end = new Vector2(0.5f + radius * Mathf.Cos(endAngle), 0.5f + radius * Mathf.Sin(endAngle));
            var tangent = new Vector2(Mathf.Sin(endAngle), -Mathf.Cos(endAngle));
            var normal = new Vector2(-tangent.y, tangent.x);
            p.Paint(Polygon(end + tangent * 0.16f, end - tangent * 0.02f + normal * 0.11f, end - tangent * 0.02f - normal * 0.11f));
            return p;
        }

        private static Sprite BuildWall()
        {
            var p = new Painter();
            p.Paint(Box(0.5f, 0.5f, 0.40f, 0.40f, 0.05f));
            p.Multiply(Box(0.5f, 0.5f, 0.28f, 0.28f, 0.03f), 0.55f);
            return p.ToSprite();
        }

        private static Sprite BuildDirectional()
        {
            var p = new Painter();
            var triangle = Polygon(new Vector2(0.14f, 0.86f), new Vector2(0.86f, 0.86f), new Vector2(0.14f, 0.14f));
            p.Paint(triangle, 0.28f);
            p.Paint(Outline(triangle, 0.05f));
            p.Paint(Line(0.86f, 0.86f, 0.14f, 0.14f, 0.09f));
            return p.ToSprite();
        }

        private static Sprite BuildTriangle()
        {
            var p = new Painter();
            var triangle = Polygon(new Vector2(0.14f, 0.86f), new Vector2(0.86f, 0.86f), new Vector2(0.14f, 0.14f));
            p.Paint(triangle, 0.95f);
            p.Multiply(Polygon(new Vector2(0.24f, 0.76f), new Vector2(0.60f, 0.76f), new Vector2(0.24f, 0.40f)), 0.55f);
            return p.ToSprite();
        }

        private static Sprite BuildSplitter()
        {
            var p = new Painter();
            p.Paint(Line(0.5f, 0.92f, 0.5f, 0.5f, 0.09f));
            p.Paint(Line(0.24f, 0.5f, 0.76f, 0.5f, 0.09f));
            p.Paint(Polygon(new Vector2(0.08f, 0.5f), new Vector2(0.28f, 0.64f), new Vector2(0.28f, 0.36f)));
            p.Paint(Polygon(new Vector2(0.92f, 0.5f), new Vector2(0.72f, 0.64f), new Vector2(0.72f, 0.36f)));
            p.Paint(Disc(0.5f, 0.5f, 0.12f));
            return p.ToSprite();
        }

        private static Sprite BuildArrow()
        {
            var p = new Painter();
            p.Paint(Line(0.5f, 0.86f, 0.5f, 0.40f, 0.12f));
            p.Paint(Polygon(new Vector2(0.24f, 0.46f), new Vector2(0.76f, 0.46f), new Vector2(0.5f, 0.12f)));
            return p.ToSprite();
        }

        private static Sprite BuildStar()
        {
            var points = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float radius = (i % 2 == 0) ? 0.47f : 0.19f;
                points[i] = new Vector2(0.5f + radius * Mathf.Cos(angle), 0.5f + radius * Mathf.Sin(angle));
            }

            var scaled = new Vector2[10];
            for (int i = 0; i < 10; i++) scaled[i] = points[i] * N;

            var p = new Painter();
            p.Paint((x, y) =>
            {
                bool inside = false;
                float nearest = float.MaxValue;
                for (int i = 0, j = 9; i < 10; j = i++)
                {
                    Vector2 a = scaled[i], b = scaled[j];
                    if ((a.y > y) != (b.y > y) && x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x) inside = !inside;
                    nearest = Mathf.Min(nearest, SegmentDistance(x, y, a.x, a.y, b.x, b.y));
                }
                return inside ? -nearest : nearest;
            });
            return p.ToSprite();
        }

        private static Sprite BuildFrame()
        {
            var p = new Painter();
            p.Paint(Outline(Box(0.5f, 0.5f, 0.47f, 0.47f, 0.07f), 0.07f));
            return p.ToSprite();
        }

        private static Sprite BuildGlow()
        {
            var p = new Painter();
            p.PaintFunction((x, y) =>
            {
                float dx = (x - N * 0.5f) / (N * 0.5f), dy = (y - N * 0.5f) / (N * 0.5f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d >= 1f) return 0f;
                float a = 1f - d;
                return a * a;
            });
            return p.ToSprite();
        }

        private static Sprite BuildDisc()
        {
            var p = new Painter();
            p.Paint(Disc(0.5f, 0.5f, 0.46f));
            return p.ToSprite();
        }

        private static Vector2[] ShardPoints()
        {
            return new[] { new Vector2(0.5f, 0.96f), new Vector2(0.80f, 0.52f), new Vector2(0.5f, 0.04f), new Vector2(0.20f, 0.52f) };
        }

        /// <summary>A tall faceted gem: lighter upper-left facets, darker lower-right, so a tint reads as glass.</summary>
        private static Sprite BuildShard()
        {
            var p = new Painter();
            Vector2[] pts = ShardPoints();
            p.Paint(Polygon(pts));
            p.Multiply(Polygon(new Vector2(0.5f, 0.96f), new Vector2(0.80f, 0.52f), new Vector2(0.5f, 0.52f)), 0.78f);
            p.Multiply(Polygon(new Vector2(0.5f, 0.52f), new Vector2(0.80f, 0.52f), new Vector2(0.5f, 0.04f)), 0.60f);
            p.Multiply(Polygon(new Vector2(0.20f, 0.52f), new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.04f)), 0.88f);
            return p.ToSprite();
        }

        private static Sprite BuildShardOutline()
        {
            var p = new Painter();
            p.Paint(Outline(Polygon(ShardPoints()), 0.06f));
            return p.ToSprite();
        }

        private static Sprite BuildDotHollow()
        {
            var p = new Painter();
            p.Paint(Ring(0.5f, 0.5f, 0.38f, 0.12f));
            return p.ToSprite();
        }

        private static Sprite BuildIconPlay()
        {
            var p = new Painter();
            p.Paint(Polygon(new Vector2(0.30f, 0.16f), new Vector2(0.30f, 0.84f), new Vector2(0.84f, 0.5f)));
            return p.ToSprite();
        }

        private static Sprite BuildIconCheck()
        {
            var p = new Painter();
            p.Paint(Line(0.16f, 0.52f, 0.40f, 0.26f, 0.13f));
            p.Paint(Line(0.40f, 0.26f, 0.86f, 0.76f, 0.13f));
            return p.ToSprite();
        }

        private static Sprite BuildIconCross()
        {
            var p = new Painter();
            p.Paint(Line(0.20f, 0.20f, 0.80f, 0.80f, 0.13f));
            p.Paint(Line(0.20f, 0.80f, 0.80f, 0.20f, 0.13f));
            return p.ToSprite();
        }

        /// <summary>A ring with a dot in the middle: "look here".</summary>
        private static Sprite BuildIconHint()
        {
            var p = new Painter();
            p.Paint(Ring(0.5f, 0.5f, 0.34f, 0.09f));
            p.Paint(Disc(0.5f, 0.5f, 0.12f));
            return p.ToSprite();
        }
    }

    /// <summary>
    /// Maps puzzle objects to their sprite, tint, size and rotation. The only place that knows what each object looks like.
    /// Uses the ported tile art from <see cref="GameAssets"/> when it is available, and the procedural glyphs otherwise.
    /// </summary>
    public static class ObjectVisuals
    {
        /// <summary>True when the original art is loaded: tiles are opaque, untinted, and fill the whole cell.</summary>
        public static bool UseTileArt
        {
            get
            {
                GameAssets assets = GameAssets.Instance;
                return assets != null && assets.HasTileArt;
            }
        }

        public static bool IsDrawn(CellType type)
        {
            return type.IsPlaceableObject();
        }

        /// <summary>Floor tile for an empty cell (tile art only; null with procedural drawing).</summary>
        public static Sprite FloorSprite(bool isEdge)
        {
            if (!UseTileArt) return null;
            return isEdge ? GameAssets.Instance.cellEdge : GameAssets.Instance.cellCenter;
        }

        /// <summary>Marker for the entry cell: the original's start tile (it points up), or the procedural arrow (it points down).</summary>
        public static Sprite EntrySprite()
        {
            return UseTileArt ? GameAssets.Instance.cellStart : ProceduralSprites.Arrow;
        }

        public static Color EntryTint()
        {
            return UseTileArt ? Color.white : Theme.Green;
        }

        public static Sprite SpriteFor(CellType type, int teleporterIndex, bool activated)
        {
            if (UseTileArt)
            {
                GameAssets a = GameAssets.Instance;
                switch (type)
                {
                    case CellType.Bumper: return a.bumper;
                    case CellType.ActivatedBumper: return activated ? a.activatedBumperActive : a.activatedBumperInactive;
                    case CellType.Tunnel: return a.tunnel;
                    case CellType.Teleporter: return a.TeleporterSprite(teleporterIndex);
                    case CellType.RotatorButton: return a.rotator;
                    case CellType.CounterRotatorButton: return a.counterRotator;
                    case CellType.Wall: return a.wall;
                    case CellType.DirectionalBumper: return a.directionalBumper;
                    case CellType.TriangleBumper: return a.triangleBumper;
                    case CellType.Splitter: return a.splitter;
                    default: return null;
                }
            }

            switch (type)
            {
                case CellType.Bumper: return ProceduralSprites.Bumper;
                case CellType.ActivatedBumper: return activated ? ProceduralSprites.ActivatedActive : ProceduralSprites.ActivatedInactive;
                case CellType.Tunnel: return ProceduralSprites.Tunnel;
                case CellType.Teleporter: return ProceduralSprites.Teleporter;
                case CellType.RotatorButton: return ProceduralSprites.Rotator;
                case CellType.CounterRotatorButton: return ProceduralSprites.RotatorCounter;
                case CellType.Wall: return ProceduralSprites.Wall;
                case CellType.DirectionalBumper: return ProceduralSprites.Directional;
                case CellType.TriangleBumper: return ProceduralSprites.Triangle;
                case CellType.Splitter: return ProceduralSprites.Splitter;
                default: return null;
            }
        }

        /// <summary>Tint applied to the sprite: none for the original art (it is already coloured), type colours for the glyphs.</summary>
        public static Color TintFor(CellType type, int teleporterIndex)
        {
            return UseTileArt ? Color.white : ColorFor(type, teleporterIndex);
        }

        /// <summary>Fraction of the cell the object's image fills.</summary>
        public static float ObjectScale
        {
            get { return UseTileArt ? 1f : 0.9f; }
        }

        public static Color ColorFor(CellType type, int teleporterIndex)
        {
            switch (type)
            {
                case CellType.Bumper: return Theme.Cyan;
                case CellType.ActivatedBumper: return new Color(1f, 0.45f, 0.85f);
                case CellType.Tunnel: return new Color(0.70f, 0.55f, 1f);
                case CellType.Teleporter:
                    return Theme.TeleporterColors[Mathf.Abs(teleporterIndex) % Theme.TeleporterColors.Length];
                case CellType.RotatorButton: return Theme.Green;
                case CellType.CounterRotatorButton: return Theme.Orange;
                case CellType.Wall: return Theme.Grey;
                case CellType.DirectionalBumper: return Theme.Yellow;
                case CellType.TriangleBumper: return Theme.Orange;
                case CellType.Splitter: return Theme.White;
                default: return Color.white;
            }
        }

        /// <summary>
        /// Clockwise quarter turns from the sprite's drawn pose to the given orientation. The original tiles and the
        /// procedural glyphs are drawn in different poses (tile bumper "\" and corner top-right; glyph bumper "/" and corner
        /// top-left), so the table depends on which art is in use.
        /// </summary>
        public static int QuarterTurns(CellType type, Orientation orientation)
        {
            bool tiles = UseTileArt;
            switch (type)
            {
                case CellType.Bumper:
                case CellType.ActivatedBumper:
                {
                    bool slash = orientation == Orientation.UpRight || orientation == Orientation.DownLeft;
                    return tiles ? (slash ? 1 : 0) : (slash ? 0 : 1);
                }
                case CellType.Tunnel:
                    return orientation == Orientation.Vertical ? 1 : 0;
                case CellType.DirectionalBumper:
                case CellType.TriangleBumper:
                    switch (orientation)
                    {
                        case Orientation.TopRight: return tiles ? 0 : 1;
                        case Orientation.BottomRight: return tiles ? 1 : 2;
                        case Orientation.BottomLeft: return tiles ? 2 : 3;
                        case Orientation.TopLeft: return tiles ? 3 : 0;
                        default: return 0;
                    }
                case CellType.Splitter:
                    switch (orientation)
                    {
                        case Orientation.SplitterRight: return 1;
                        case Orientation.SplitterDown: return 2;
                        case Orientation.SplitterLeft: return 3;
                        default: return 0;
                    }
                default:
                    return 0;
            }
        }

        /// <summary>Quarter turns for the entry marker so it points along <paramref name="direction"/> (the laser's heading).</summary>
        public static int EntryTurns(Direction direction)
        {
            if (UseTileArt)
            {
                // The start tile points up: it is turned half way round on the top edge, a quarter on the left edge, etc.
                switch (direction)
                {
                    case Direction.Down: return 2;
                    case Direction.Right: return 1;
                    case Direction.Left: return 3;
                    default: return 0;
                }
            }

            // The procedural arrow points down.
            switch (direction)
            {
                case Direction.Left: return 1;
                case Direction.Up: return 2;
                case Direction.Right: return 3;
                default: return 0;
            }
        }
    }
}