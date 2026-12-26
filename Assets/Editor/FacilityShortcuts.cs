using System;
using System.Collections.Generic;
using LaserTrace.Presentation;
using UnityEngine;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Places the shortcut gates: pairs of archways that open once every shard of a wing has been collected and carry you between
    /// the far end of the wing and a spot near its entrance. Add a row to <see cref="Table"/> to link another pair.
    /// </summary>
    public static class FacilityShortcuts
    {
        private sealed class Pair
        {
            public string Name;
            public Vector2 Far;
            public Vector2 FarExit;
            public Vector2 Near;
            public Vector2 NearExit;
            public string[] Shards;
        }

        private static readonly Pair[] Table =
        {
            // Mirror Hall: the far chamber <-> the hub's south-west corner
            new Pair { Name = "Mirror", Far = new Vector2(-38f, 2.2f), FarExit = new Vector2(0f, 1.4f),
                       Near = new Vector2(-3.2f, 4.0f), NearExit = new Vector2(0f, 1.4f), Shards = new[] { "S04", "S05", "S06" } },
            // Gallery: the outer-west Mirror Garden chamber <-> the Entrance
            new Pair { Name = "Gallery", Far = new Vector2(-37.5f, -21.8f), FarExit = new Vector2(0f, -1.4f),
                       Near = new Vector2(-3.2f, -3.0f), NearExit = new Vector2(0f, -1.4f), Shards = new[] { "S14" } },
            // Tutorial Annex: the last chamber <-> the Entrance
            new Pair { Name = "Annex", Far = new Vector2(-38.5f, -5.0f), FarExit = new Vector2(0f, -1.4f),
                       Near = new Vector2(3.2f, -3.0f), NearExit = new Vector2(0f, -1.4f), Shards = new[] { "S03" } },
            // Sinking Star North-South Axis Bridge: North Apex (Singularity Sanctum) <-> South Apex (3-Way Confluence)
            new Pair { Name = "Star", Far = new Vector2(0f, 41.8f), FarExit = new Vector2(0f, -1.5f),
                       Near = new Vector2(-6.2f, -50.8f), NearExit = new Vector2(1.5f, 0f), Shards = new[] { "S15", "S19" } }
        };

        public static void Add(Transform parent)
        {
            foreach (Pair pair in Table)
            {
                StoryShortcut far = MakeGate(parent, "Shortcut_" + pair.Name + "_Far", pair.Far, pair.FarExit, pair.Shards);
                StoryShortcut near = MakeGate(parent, "Shortcut_" + pair.Name + "_Near", pair.Near, pair.NearExit, pair.Shards);
                far.partner = near;
                near.partner = far;
            }
        }

        private static StoryShortcut MakeGate(Transform parent, string name, Vector2 position, Vector2 exitOffset, string[] shards)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            var gate = go.AddComponent<StoryShortcut>();
            gate.requiredShardIds = shards;
            gate.exitOffset = exitOffset;
            return gate;
        }
    }
}
