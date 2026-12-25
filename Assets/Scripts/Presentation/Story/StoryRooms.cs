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
            new StoryRoom("entrance", -5f, -11f, 5f, -1f, EntranceTint),
            new StoryRoom("vault", 5f, -12f, 13.5f, -6.5f, VaultTint),
            new StoryRoom("corridor", -2f, -1.5f, 2f, 3f, HubTint),
            new StoryRoom("hub", -6f, 0f, 6f, 12f, HubTint),
            new StoryRoom("west_corridor", -11f, 4f, 0f, 8f, MirrorTint),
            new StoryRoom("mirror_1", -21f, 1f, -11f, 11f, MirrorTint),
            new StoryRoom("mirror_corridor_2", -26f, 4f, -21f, 8f, MirrorTint),
            new StoryRoom("mirror_2", -34f, 1f, -24f, 11f, MirrorTint),
            new StoryRoom("mirror_corridor_3", -39f, 4f, -34f, 8f, MirrorTint),
            new StoryRoom("mirror_3", -48f, 0f, -36f, 12f, MirrorTint),
            new StoryRoom("east_corridor", 0f, 4f, 11f, 8f, HubTint),
            new StoryRoom("relay", 11f, 6f, 21f, 16f, RelayTint),
            new StoryRoom("clockwork", 11f, -4f, 21f, 6f, ClockworkTint),
            new StoryRoom("tower_corridor", -2f, 12f, 2f, 17f, TowerTint),
            new StoryRoom("tower", -6f, 16f, 6f, 28f, TowerTint),
            new StoryRoom("vault_east", 13.5f, -12f, 23f, -6.5f, VaultTint),
            new StoryRoom("vault_south", 5.5f, -19.2f, 13.5f, -12f, VaultTint),
            new StoryRoom("annex_corridor_1", -11f, -8f, -5f, -4f, TutorialTint),
            new StoryRoom("annex_a", -21f, -11f, -11f, -3f, TutorialTint),
            new StoryRoom("annex_corridor_2", -26f, -8f, -21f, -4f, TutorialTint),
            new StoryRoom("annex_b", -36f, -11f, -26f, -3f, TutorialTint),
            new StoryRoom("annex_corridor_3", -41f, -8f, -36f, -4f, TutorialTint),
            new StoryRoom("annex_c", -51f, -11f, -41f, -3f, TutorialTint),
            new StoryRoom("gallery_corridor", -2f, -15f, 2f, -10.9f, SleeperTint),
            new StoryRoom("gallery_1", -9f, -23f, 3f, -15f, SleeperTint),
            new StoryRoom("gallery_corridor_1", -14f, -20f, -9f, -16f, OneWayTint),
            new StoryRoom("gallery_2", -26f, -23f, -14f, -15f, OneWayTint),
            new StoryRoom("gallery_corridor_2", -31f, -20f, -26f, -16f, EchoTint),
            new StoryRoom("gallery_3", -43f, -23f, -31f, -15f, EchoTint),
            new StoryRoom("gallery_corridor_3", -48f, -20f, -43f, -16f, CogTint),
            new StoryRoom("gallery_4", -60f, -23f, -48f, -15f, CogTint),
            new StoryRoom("gallery_corridor_4", -65f, -20f, -60f, -16f, GardenTint),
            new StoryRoom("gallery_5", -77f, -23f, -65f, -15f, GardenTint),

            // East Star Ring: Pure Prism Spoke, 2-Way Intersections, and the Singularity Core Sanctum
            new StoryRoom("star_prism_corr_w", 6f, 23f, 11f, 27f, PrismSpokeTint),
            new StoryRoom("star_prism_corr_s", 14f, 16f, 18f, 20f, PrismSpokeTint),
            new StoryRoom("star_prism", 11f, 20f, 21f, 30f, PrismSpokeTint),
            new StoryRoom("star_cp_corr", 21f, 26.5f, 26f, 29.5f, ClockPrismTint),
            new StoryRoom("star_clock_prism", 26f, 26f, 36f, 35f, ClockPrismTint),
            new StoryRoom("star_rp_corr_n", 21f, 20.9f, 26f, 23.9f, RelayPrismTint),
            new StoryRoom("star_rp_corr_s", 21f, 11.5f, 26f, 14.5f, RelayPrismTint),
            new StoryRoom("star_relay_prism", 26f, 11.5f, 36f, 24f, RelayPrismTint),
            new StoryRoom("star_rc_corr_n", 21f, 6.9f, 26f, 9.9f, RelayClockTint),
            new StoryRoom("star_rc_corr_s", 21f, -0.5f, 26f, 2.5f, RelayClockTint),
            new StoryRoom("star_relay_clock", 26f, -1.5f, 36f, 10f, RelayClockTint),
            new StoryRoom("star_core_corr", 36f, 15.75f, 39f, 19.75f, SingularityTint),
            new StoryRoom("star_singularity", 39f, 10.75f, 53f, 24.75f, SingularityTint),

            // South Gallery Intersection Lattice: Pairwise Intersections & 3-Way Confluence
            new StoryRoom("star_sg_corr_e", -8.5f, -27.5f, -4.5f, -23f, SleepGlassTint),
            new StoryRoom("star_sg_corr_w", -18.5f, -27.5f, -14.5f, -23f, SleepGlassTint),
            new StoryRoom("star_sleep_glass", -18.5f, -35.5f, -4.5f, -27.5f, SleepGlassTint),
            new StoryRoom("star_eg_corr_e", -25.5f, -27.5f, -21.5f, -23f, EchoGlassTint),
            new StoryRoom("star_eg_corr_w", -35.5f, -27.5f, -31.5f, -23f, EchoGlassTint),
            new StoryRoom("star_echo_glass", -35.5f, -35.5f, -21.5f, -27.5f, EchoGlassTint),
            new StoryRoom("star_ce_corr_e", -42.5f, -27.5f, -38.5f, -23f, ClockEchoTint),
            new StoryRoom("star_ce_corr_w", -52.5f, -27.5f, -48.5f, -23f, ClockEchoTint),
            new StoryRoom("star_clock_echo", -52.5f, -35.5f, -38.5f, -27.5f, ClockEchoTint),
            new StoryRoom("star_south_triad_corr", -30.5f, -40f, -26.5f, -35.5f, SouthTriadTint),
            new StoryRoom("star_south_triad", -36.5f, -48f, -20.5f, -40f, SouthTriadTint)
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
