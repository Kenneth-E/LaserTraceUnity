using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>One walkable area of the facility: used for the map, for "have I been here", and for keeping a saved position sane.</summary>
    public sealed class StoryRoom
    {
        public readonly string Id;
        public readonly Rect Bounds;
        public readonly Color Tint;

        public StoryRoom(string id, float xMin, float yMin, float xMax, float yMax, Color tint)
        {
            Id = id;
            Bounds = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            Tint = tint;
        }
    }

    /// <summary>The facility's rooms, one entry per walkable rectangle. Zones share a tint so they read at a glance on the map.</summary>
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
            new StoryRoom("entrance", -5f, -11f, 5f, -1f, EntranceTint),
            new StoryRoom("vault", 5f, -12f, 13.5f, -6.5f, VaultTint),
            new StoryRoom("vault_east", 13.5f, -12f, 23f, -6.5f, VaultTint),
            new StoryRoom("vault_south", 5.5f, -18.2f, 13.5f, -12f, VaultTint),
            new StoryRoom("corridor", -2f, -1.5f, 2f, 3f, HubTint),
            new StoryRoom("hub", -6f, 0f, 6f, 12f, HubTint),
            new StoryRoom("tower_corridor", -2f, 12f, 2f, 17f, TowerTint),
            new StoryRoom("tower", -6f, 16f, 6f, 28f, TowerTint),

            // West Main Arm: Mirror Hall (x: -48 .. -11, y: 0 .. 12)
            new StoryRoom("west_corridor", -11f, 4f, 0f, 8f, MirrorTint),
            new StoryRoom("mirror_1", -21f, 1f, -11f, 11f, MirrorTint),
            new StoryRoom("mirror_corridor_2", -26f, 4f, -21f, 8f, MirrorTint),
            new StoryRoom("mirror_2", -34f, 1f, -24f, 11f, MirrorTint),
            new StoryRoom("mirror_corridor_3", -39f, 4f, -34f, 8f, MirrorTint),
            new StoryRoom("mirror_3", -48f, 0f, -36f, 12f, MirrorTint),

            // East Main Arm: Relay + Clockwork -> Relay x Clockwork -> Relay x Prism (x: +11 .. +48, y: -4 .. 16)
            new StoryRoom("east_corridor", 0f, 4f, 11f, 8f, HubTint),
            new StoryRoom("relay", 11f, 6f, 21f, 16f, RelayTint),
            new StoryRoom("clockwork", 11f, -4f, 21f, 6f, ClockworkTint),
            new StoryRoom("star_rc_corr_n", 21f, 7.2f, 24f, 10.2f, RelayClockTint),
            new StoryRoom("star_rc_corr_s", 21f, 1.8f, 24f, 4.8f, RelayClockTint),
            new StoryRoom("star_relay_clock", 24f, 1f, 34f, 11f, RelayClockTint),
            new StoryRoom("star_rp_corr", 34f, 4f, 36f, 8f, RelayPrismTint),
            new StoryRoom("star_relay_prism", 36f, 0f, 48f, 12f, RelayPrismTint),

            // North Crown: Clockwork x Prism (-17, 22) | Prism Tower (0, 22) | Pure Prism Spoke (+17, 22) -> Singularity Core (0, 38)
            new StoryRoom("star_cp_corr", -12f, 20f, -6f, 24f, ClockPrismTint),
            new StoryRoom("star_clock_prism", -22f, 17f, -12f, 27f, ClockPrismTint),
            new StoryRoom("star_prism_corr_w", 6f, 20f, 12f, 24f, PrismSpokeTint),
            new StoryRoom("star_prism_corr_s", 14f, 15.5f, 18f, 17.5f, PrismSpokeTint),
            new StoryRoom("star_prism", 12f, 17f, 22f, 27f, PrismSpokeTint),
            new StoryRoom("star_core_corr", -2f, 28f, 2f, 32f, SingularityTint),
            new StoryRoom("star_singularity", -7f, 32f, 7f, 44f, SingularityTint),

            // Tutorial Annex: three chambers aligned directly beneath Mirror Hall (-16, -29, -42)
            new StoryRoom("annex_corridor_1", -11f, -8f, -5f, -4f, TutorialTint),
            new StoryRoom("annex_a", -21f, -11f, -11f, -3f, TutorialTint),
            new StoryRoom("annex_corridor_2", -24f, -8f, -21f, -4f, TutorialTint),
            new StoryRoom("annex_b", -34f, -11f, -24f, -3f, TutorialTint),
            new StoryRoom("annex_corridor_3", -37f, -8f, -34f, -4f, TutorialTint),
            new StoryRoom("annex_c", -47f, -11f, -37f, -3f, TutorialTint),

            // South Gallery Crossbar: 5 symmetrical chambers centered on x = 0 (-34, -17, 0, +17, +34 at y = -24)
            new StoryRoom("gallery_corridor", -2f, -20f, 2f, -10.9f, SleeperTint),
            new StoryRoom("gallery_1", -6f, -28f, 6f, -20f, SleeperTint),
            new StoryRoom("gallery_corridor_1", -11f, -26f, -6f, -22f, OneWayTint),
            new StoryRoom("gallery_2", -23f, -28f, -11f, -20f, OneWayTint),
            new StoryRoom("gallery_corridor_2", -28f, -26f, -23f, -22f, GardenTint),
            new StoryRoom("gallery_5", -40f, -28f, -28f, -20f, GardenTint),
            new StoryRoom("gallery_corridor_3", 6f, -26f, 11f, -22f, EchoTint),
            new StoryRoom("gallery_3", 11f, -28f, 23f, -20f, EchoTint),
            new StoryRoom("gallery_corridor_4", 23f, -26f, 28f, -22f, CogTint),
            new StoryRoom("gallery_4", 28f, -28f, 40f, -20f, CogTint),

            // South Intersection Lattice: 3 symmetrical pairwise chambers (-18.5, 0, +18.5 at y = -36.5) -> South 3-Way Confluence (0, -48.5)
            new StoryRoom("star_sg_corr", -20.5f, -32.5f, -16.5f, -28f, SleepGlassTint),
            new StoryRoom("star_sleep_glass", -25f, -40.5f, -12f, -32.5f, SleepGlassTint),
            new StoryRoom("star_sg_eg_corr", -12f, -38.5f, -6.5f, -34.5f, EchoGlassTint),
            new StoryRoom("star_eg_corr", -2f, -32.5f, 2f, -28f, EchoGlassTint),
            new StoryRoom("star_echo_glass", -6.5f, -40.5f, 6.5f, -32.5f, EchoGlassTint),
            new StoryRoom("star_ce_eg_corr", 6.5f, -38.5f, 12f, -34.5f, EchoGlassTint),
            new StoryRoom("star_ce_corr", 16.5f, -32.5f, 20.5f, -28f, ClockEchoTint),
            new StoryRoom("star_clock_echo", 12f, -40.5f, 25f, -32.5f, ClockEchoTint),
            new StoryRoom("star_south_triad_corr", -2f, -44.5f, 2f, -40.5f, SouthTriadTint),
            new StoryRoom("star_south_triad", -8f, -52.5f, 8f, -44.5f, SouthTriadTint)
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
