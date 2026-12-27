using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>One walkable area of the facility: used for the map, for area entry banners, and for keeping a saved position sane.</summary>
    public sealed class StoryRoom
    {
        public readonly string Id;
        public readonly Rect Bounds;
        public readonly Color Tint;
        /// <summary>Human-readable area title shown on area transitions and on the Tab map (null on short connecting corridors).</summary>
        public readonly string AreaName;

        public StoryRoom(string id, float xMin, float yMin, float xMax, float yMax, Color tint, string areaName = null)
        {
            Id = id;
            Bounds = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            Tint = tint;
            AreaName = areaName;
        }
    }

    /// <summary>The facility's rooms, one entry per walkable rectangle. Zones share a tint and area name so they read at a glance.</summary>
    public static class StoryRooms
    {
        public static readonly Color EntranceTint = new Color(1f, 0.82f, 0.60f, 1f);
        public static readonly Color HubTint = new Color(0.80f, 0.88f, 1f, 1f);
        public static readonly Color MirrorTint = new Color(0.30f, 0.75f, 0.95f, 1f);
        public static readonly Color RelayTint = new Color(0.95f, 0.50f, 0.80f, 1f);
        public static readonly Color ClockworkTint = new Color(1f, 0.70f, 0.30f, 1f);
        public static readonly Color TowerTint = new Color(0.40f, 1f, 0.90f, 1f);
        public static readonly Color VaultTint = new Color(0.72f, 0.55f, 1f, 1f);
        public static readonly Color TutorialTint = new Color(0.55f, 0.92f, 0.55f, 1f);
        public static readonly Color SleeperTint = new Color(0.70f, 0.66f, 0.95f, 1f);
        public static readonly Color OneWayTint = new Color(0.60f, 0.85f, 1f, 1f);
        public static readonly Color EchoTint = new Color(0.95f, 0.85f, 0.55f, 1f);
        public static readonly Color CogTint = new Color(1f, 0.62f, 0.45f, 1f);
        public static readonly Color GardenTint = new Color(0.55f, 0.95f, 0.65f, 1f);
        public static readonly Color PrismSpokeTint = new Color(0.92f, 0.42f, 1.00f, 1f);
        public static readonly Color RelayPrismTint = new Color(0.95f, 0.46f, 0.92f, 1f);
        public static readonly Color RelayClockTint = new Color(0.98f, 0.60f, 0.55f, 1f);
        public static readonly Color ClockPrismTint = new Color(0.96f, 0.56f, 0.68f, 1f);
        public static readonly Color SleepGlassTint = new Color(0.65f, 0.76f, 0.98f, 1f);
        public static readonly Color EchoGlassTint = new Color(0.78f, 0.86f, 0.78f, 1f);
        public static readonly Color ClockEchoTint = new Color(0.98f, 0.74f, 0.50f, 1f);
        public static readonly Color SouthTriadTint = new Color(0.82f, 0.72f, 0.96f, 1f);
        public static readonly Color SingularityTint = new Color(1.00f, 0.92f, 0.48f, 1f);

        public static readonly StoryRoom[] All =
        {
            // Central Vertical Spine (x = 0) & Secret Vault
            new StoryRoom("entrance", -5f, -11f, 5f, -1f, EntranceTint, "ENTRANCE"),
            new StoryRoom("vault", 5f, -12f, 14f, -6f, VaultTint, "SECRET VAULT"),
            new StoryRoom("vault_east", 14f, -12f, 23f, -6f, VaultTint, "VAULT II — EAST"),
            new StoryRoom("vault_south", 5f, -18f, 14f, -12f, VaultTint, "VAULT II — SOUTH"),
            new StoryRoom("corridor", -2f, -1f, 2f, 3f, HubTint),
            new StoryRoom("hub", -6f, 3f, 6f, 12f, HubTint, "CENTRAL HUB"),
            new StoryRoom("tower_corridor", -2f, 12f, 2f, 16f, TowerTint),
            new StoryRoom("tower", -6f, 16f, 6f, 28f, TowerTint, "PRISM TOWER"),

            // West Main Arm: Mirror Hall (x: -48 .. -11, y: 0 .. 12)
            new StoryRoom("west_corridor", -11f, 4f, -6f, 8f, MirrorTint),
            new StoryRoom("mirror_1", -21f, 1f, -11f, 11f, MirrorTint, "MIRROR HALL"),
            new StoryRoom("mirror_corridor_2", -24f, 4f, -21f, 8f, MirrorTint),
            new StoryRoom("mirror_2", -34f, 1f, -24f, 11f, MirrorTint, "MIRROR HALL"),
            new StoryRoom("mirror_corridor_3", -36f, 4f, -34f, 8f, MirrorTint),
            new StoryRoom("mirror_3", -48f, 0f, -36f, 12f, MirrorTint, "MIRROR SANCTUM"),

            // East Main Arm: Relay + Clockwork -> Relay x Clockwork -> Relay x Prism (x: +11 .. +48, y: -4 .. 16)
            new StoryRoom("east_corridor", 6f, 3f, 11f, 9f, HubTint),
            new StoryRoom("relay", 11f, 6f, 21f, 16f, RelayTint, "RELAY STATION"),
            new StoryRoom("clockwork", 11f, -4f, 21f, 6f, ClockworkTint, "CLOCKWORK"),
            new StoryRoom("star_rc_corr_n", 21f, 7f, 24f, 10f, RelayClockTint),
            new StoryRoom("star_rc_corr_s", 21f, 2f, 24f, 5f, RelayClockTint),
            new StoryRoom("star_relay_clock", 24f, 1f, 34f, 11f, RelayClockTint, "RELAY × CLOCKWORK"),
            new StoryRoom("star_rp_corr", 34f, 4f, 36f, 8f, RelayPrismTint),
            new StoryRoom("star_relay_prism", 36f, 0f, 48f, 12f, RelayPrismTint, "RELAY × PRISM"),

            // North Crown: Clockwork x Prism (-17, 22) | Prism Tower (0, 22) | Pure Prism Spoke (+17, 22) -> Singularity Core (0, 38)
            new StoryRoom("star_cp_corr", -12f, 20f, -6f, 24f, ClockPrismTint),
            new StoryRoom("star_clock_prism", -22f, 17f, -12f, 27f, ClockPrismTint, "CLOCKWORK × PRISM"),
            new StoryRoom("star_prism_corr_w", 6f, 20f, 12f, 24f, PrismSpokeTint),
            new StoryRoom("star_prism_corr_s", 14f, 16f, 18f, 17f, PrismSpokeTint),
            new StoryRoom("star_prism", 12f, 17f, 22f, 27f, PrismSpokeTint, "PRISM SPOKE"),
            new StoryRoom("star_core_corr", -2f, 28f, 2f, 32f, SingularityTint),
            new StoryRoom("star_singularity", -7f, 32f, 7f, 44f, SingularityTint, "SINGULARITY CORE"),

            // Tutorial Annex: three chambers aligned directly beneath Mirror Hall (-16, -29, -42)
            new StoryRoom("annex_corridor_1", -11f, -8f, -5f, -4f, TutorialTint),
            new StoryRoom("annex_a", -21f, -11f, -11f, -3f, TutorialTint, "TUTORIAL ANNEX"),
            new StoryRoom("annex_corridor_2", -24f, -8f, -21f, -4f, TutorialTint),
            new StoryRoom("annex_b", -34f, -11f, -24f, -3f, TutorialTint, "TUTORIAL ANNEX"),
            new StoryRoom("annex_corridor_3", -37f, -8f, -34f, -4f, TutorialTint),
            new StoryRoom("annex_c", -47f, -11f, -37f, -3f, TutorialTint, "TUTORIAL ANNEX"),

            // South Gallery Crossbar: 5 symmetrical chambers centered on x = 0 (-34, -17, 0, +17, +34 at y = -24)
            new StoryRoom("gallery_corridor", -2f, -20f, 2f, -11f, SleeperTint),
            new StoryRoom("gallery_1", -6f, -28f, 6f, -20f, SleeperTint, "SLEEPERS"),
            new StoryRoom("gallery_corridor_1", -11f, -26f, -6f, -22f, OneWayTint),
            new StoryRoom("gallery_2", -23f, -28f, -11f, -20f, OneWayTint, "ONE-WAY GLASS"),
            new StoryRoom("gallery_corridor_2", -28f, -26f, -23f, -22f, GardenTint),
            new StoryRoom("gallery_5", -40f, -28f, -28f, -20f, GardenTint, "MIRROR GARDEN"),
            new StoryRoom("gallery_corridor_3", 6f, -26f, 11f, -22f, EchoTint),
            new StoryRoom("gallery_3", 11f, -28f, 23f, -20f, EchoTint, "ECHOES"),
            new StoryRoom("gallery_corridor_4", 23f, -26f, 28f, -22f, CogTint),
            new StoryRoom("gallery_4", 28f, -28f, 40f, -20f, CogTint, "COG & WEDGE"),

            // South Intersection Lattice: 3 symmetrical pairwise chambers (-18, 0, +18 at y = -36) -> South 3-Way Confluence (0, -48)
            new StoryRoom("star_sg_corr", -20f, -32f, -16f, -28f, SleepGlassTint),
            new StoryRoom("star_sleep_glass", -25f, -40f, -11f, -32f, SleepGlassTint, "SLEEPERS × GLASS"),
            new StoryRoom("star_sg_eg_corr", -11f, -38f, -7f, -34f, EchoGlassTint),
            new StoryRoom("star_eg_corr", -2f, -32f, 2f, -28f, EchoGlassTint),
            new StoryRoom("star_echo_glass", -7f, -40f, 7f, -32f, EchoGlassTint, "ECHOES × GLASS"),
            new StoryRoom("star_ce_eg_corr", 7f, -38f, 11f, -34f, EchoGlassTint),
            new StoryRoom("star_ce_corr", 16f, -32f, 20f, -28f, ClockEchoTint),
            new StoryRoom("star_clock_echo", 11f, -40f, 25f, -32f, ClockEchoTint, "CLOCKWORK × ECHOES"),
            new StoryRoom("star_south_triad_corr", -2f, -44f, 2f, -40f, SouthTriadTint),
            new StoryRoom("star_south_triad", -8f, -52f, 8f, -44f, SouthTriadTint, "SOUTH CONFLUENCE")
        };

        /// <summary>The first room containing the point, or null when it is outside the facility.</summary>
        public static StoryRoom At(Vector2 point)
        {
            foreach (StoryRoom room in All)
                if (room.Bounds.Contains(point)) return room;
            return null;
        }

        public static bool Contains(Vector2 point)
        {
            return At(point) != null;
        }

        /// <summary>Bounding box of the whole facility (for fitting the map).</summary>
        public static Rect Extent()
        {
            Rect r = All[0].Bounds;
            foreach (StoryRoom room in All)
            {
                r.xMin = Mathf.Min(r.xMin, room.Bounds.xMin);
                r.yMin = Mathf.Min(r.yMin, room.Bounds.yMin);
                r.xMax = Mathf.Max(r.xMax, room.Bounds.xMax);
                r.yMax = Mathf.Max(r.yMax, room.Bounds.yMax);
            }
            return r;
        }
    }
}
