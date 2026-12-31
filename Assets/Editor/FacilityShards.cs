using System;
using System.Collections.Generic;
using LaserTrace.Presentation;
using UnityEngine;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Places the prism shards and the hub's Spectrum Wall when the facility scene is built.
    /// Plain shards sit in view (some in out-of-the-way corners); "needs" shards stay a faint outline until the named panel is
    /// solved; "par" shards wait for the named keystone panel to be solved flawlessly. Add a row to <see cref="Table"/> to
    /// place another one (the id must be unique; the colour comes from the room it is in).
    /// </summary>
    public static class FacilityShards
    {
        private sealed class Row
        {
            public string Id;
            public float X;
            public float Y;
            public string Needs;
            public string Par;
            public bool OnMap;

            public Row(string id, float x, float y, string needs = null, string par = null, bool onMap = true)
            {
                Id = id; X = x; Y = y; Needs = needs; Par = par; OnMap = onMap;
            }
        }

        private static readonly Row[] Table =
        {
            new Row("S01", -4.0f, -9.8f),                      // Entrance: tucked in the corner (the first one, found in seconds)
            new Row("S02", -5.0f, 3.9f),                       // Hub: south-west corner
            new Row("S03", -19.5f, -10.3f),                    // Tutorial Annex, chamber A
            new Row("S04", -19.8f, 9.8f),                      // Mirror Hall, chamber 1
            new Row("S05", -31.5f, 8.2f, needs: "M4"),         // Mirror Hall, chamber 2: appears when M4 is solved
            new Row("S06", -42.0f, 9.2f, par: "M6"),           // Mirror Hall finale: par prism
            new Row("S07", 19.9f, 11.0f),                      // Relay Station: east edge
            new Row("S08", 16.0f, 11.0f, needs: "R2"),         // Relay: centre of the room once R2 is solved
            new Row("S09", 18.8f, 9.0f, par: "R3"),            // Relay: par prism over R3
            new Row("S10", 12.4f, 0.5f),                       // Clockwork: west edge
            new Row("S11", 18.8f, -0.9f, par: "C3"),           // Clockwork: par prism over C3
            new Row("S12", -5.0f, 24.7f),                      // Prism Tower: west tip of the cross (the north-west corner is now a solid block)
            new Row("S13", 12.5f, -11.2f, onMap: false),       // Vault: a secret corner (never on the map)
            new Row("S14", 4.4f, -21.4f),                      // South Gallery Center: Sleepers chamber
            new Row("S15", 20.4f, 25.4f, par: "XP3"),          // North-East Crown (Pure Prism Spoke): par prism over XP3
            new Row("S16", 45.8f, 9.8f, needs: "XRP2"),        // East Outer Wing (Relay x Prism intersection)
            new Row("S17", 32.2f, 9.4f, par: "XRC2"),          // East Inner Intersection (Relay x Clockwork): par prism
            new Row("S18", -3.4f, 42.6f, par: "XC1"),          // North Apex (Singularity Core Sanctum): 100/100 Route par prism
            new Row("S19", -23.2f, -34.0f, needs: "SG2"),      // South-West Lattice (Sleepers x Glass intersection)
            new Row("S20", 6.2f, -50.8f, par: "ST3")           // South Apex (3-Way Confluence): 100/100 Branch par prism
        };

        public static void Add(Transform parent)
        {
            var panels = new Dictionary<string, StoryPanel>(StringComparer.Ordinal);
            foreach (StoryPanel p in parent.GetComponentsInChildren<StoryPanel>(true)) panels[p.panelId] = p;

            foreach (Row row in Table)
            {
                var go = new GameObject("Shard_" + row.Id);
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3(row.X, row.Y, 0f);
                var shard = go.AddComponent<StoryShard>();
                shard.shardId = row.Id;
                shard.showOnMap = row.OnMap;
                shard.requires = new StoryPanel[0];

                StoryPanel found;
                if (row.Needs != null)
                {
                    if (panels.TryGetValue(row.Needs, out found)) shard.requires = new[] { found };
                    else Debug.LogWarning("Shard " + row.Id + " needs unknown panel '" + row.Needs + "'; it will always be available.");
                }
                if (row.Par != null)
                {
                    if (panels.TryGetValue(row.Par, out found)) shard.requiresFlawless = found;
                    else Debug.LogWarning("Shard " + row.Id + " needs a flawless solve of unknown panel '" + row.Par + "'; it will always be available.");
                }
            }

            // The Spectrum Wall: along the north wall of the hub, left of the Tower door.
            var wall = new GameObject("SpectrumWall");
            wall.transform.SetParent(parent, false);
            wall.transform.position = new Vector3(-4.0f, 10.9f, 0f);
            wall.AddComponent<SpectrumWall>();
        }
    }
}
