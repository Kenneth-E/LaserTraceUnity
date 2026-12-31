// Set readability post-pass (DesignNotes/room_layouts.md ideas A1-A8). Runs after every panel, set, cable and door exists and derives
// everything from their final positions, so panel layout changes do not affect it. Everything is procedural and wordless.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using LaserTrace.Presentation;

namespace LaserTrace.EditorTools
{
    internal static class FacilitySetVisuals
    {
        public const string RootName = "SetVisuals";

        private struct Room { public Rect rect; public string name; }

        private sealed class SetInfo
        {
            public StorySet set;
            public StoryPanel[] members;
            public Room room;          // room holding most members
            public bool hasRoom;
            public int indexInRoom;    // A8: 0 or 1... in rooms that hold several sets
            public Vector2 altar;
            public bool hasAltar;
            public float altarW;
            public StorySetGlow glow;
            public List<StorySetGlow.Item> items = new List<StorySetGlow.Item>();
        }

        public static void Apply(Transform env, Sprite white, Sprite cableSprite)
        {
            if (env == null || white == null) return;
            var old = env.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject(RootName).transform;
            root.SetParent(env, false);

            // rooms = big floors (corridors are small and excluded)
            var rooms = new List<Room>();
            foreach (SpriteRenderer sr in env.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr.drawMode != SpriteDrawMode.Tiled || !sr.name.StartsWith("Floor_")) continue;
                if (sr.size.x < 7.5f || sr.size.y < 5.5f) continue;
                Vector2 c = sr.transform.position;
                rooms.Add(new Room { name = sr.name, rect = new Rect(c.x - sr.size.x * 0.5f, c.y - sr.size.y * 0.5f, sr.size.x, sr.size.y) });
            }

            var sets = new List<SetInfo>();
            foreach (StorySet s in env.GetComponentsInChildren<StorySet>(true))
            {
                if (s.members == null || s.members.Length == 0 || s.members.Length > 8) continue;
                var info = new SetInfo { set = s, members = s.members };
                int best = 0;
                foreach (Room r in rooms)
                {
                    int n = 0;
                    foreach (StoryPanel m in s.members) if (m != null && r.rect.Contains(m.transform.position)) n++;
                    if (n > best) { best = n; info.room = r; info.hasRoom = true; }
                }
                sets.Add(info);
            }
            // A8: sets that share a room get distinct notch styles (square / diamond) in order of discovery
            var perRoom = new Dictionary<string, int>();
            foreach (SetInfo si in sets)
            {
                if (!si.hasRoom) continue;
                int idx;
                perRoom.TryGetValue(si.room.name, out idx);
                si.indexInRoom = idx;
                perRoom[si.room.name] = idx + 1;
            }

            var cables = new List<StoryCable>(env.GetComponentsInChildren<StoryCable>(true));
            var allPanels = new List<StoryPanel>(env.GetComponentsInChildren<StoryPanel>(true));
            var doors = new List<StoryDoor>(env.GetComponentsInChildren<StoryDoor>(true));
            var usedAltars = new List<Rect>();

            foreach (SetInfo si in sets)
            {
                var go = new GameObject("SetVisuals_" + si.set.name);
                go.transform.SetParent(root, false);
                si.glow = go.AddComponent<StorySetGlow>();
                si.glow.set = si.set;
                Color tint = si.set.litColor;

                BuildFrames(si, tint, white);
                BuildDais(si, go.transform, tint, white, rooms);
                BuildCableDecor(si, go.transform, cables, tint, white, cableSprite);
                BuildAltar(si, go.transform, tint, white, allPanels, cables, doors, usedAltars);
                BuildDoorways(si, go.transform, tint, white, doors, sets);

                if (si.hasAltar)
                {
                    var lightGo = new GameObject("Aura");
                    lightGo.transform.SetParent(go.transform, false);
                    lightGo.transform.position = new Vector3(si.altar.x, si.altar.y, 0f);
                    var aura = lightGo.AddComponent<Light2D>();
                    aura.lightType = Light2D.LightType.Point;
                    aura.pointLightOuterRadius = 5.5f;
                    aura.pointLightInnerRadius = 0.6f;
                    aura.intensity = 0.9f;
                    aura.color = tint;
                    aura.enabled = false;
                    si.glow.aura = aura;
                }
                si.glow.items = si.items.ToArray();
            }
        }

        // ------------------------------------------------------------------ A1 + A2 + A8

        private static void BuildFrames(SetInfo si, Color tint, Sprite white)
        {
            for (int i = 0; i < si.members.Length; i++)
            {
                StoryPanel p = si.members[i];
                if (p == null) continue;
                var frame = p.GetComponent<SpriteRenderer>();
                if (frame != null) frame.color = Color.Lerp(Color.white, tint, 0.5f);

                float top = frame != null && frame.sprite != null ? frame.sprite.bounds.max.y : 0.5f;
                int count = Mathf.Min(i + 1, 6);
                bool diamond = si.indexInRoom % 2 == 1;
                for (int k = 0; k < count; k++)
                {
                    var n = new GameObject("Notch_" + k);
                    n.transform.SetParent(p.transform, false);
                    n.transform.localPosition = new Vector3((k - (count - 1) * 0.5f) * 0.15f, top + 0.07f, 0f);
                    if (diamond) n.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    var sr = n.AddComponent<SpriteRenderer>();
                    sr.sprite = white;
                    sr.drawMode = SpriteDrawMode.Sliced;
                    sr.size = diamond ? new Vector2(0.11f, 0.11f) : new Vector2(0.10f, 0.10f);
                    sr.color = tint;
                    sr.sortingOrder = 6;
                    si.items.Add(new StorySetGlow.Item { renderer = sr, kind = StorySetGlow.Kind.Notch, member = i });
                }
            }
        }

        // ------------------------------------------------------------------ A5 dais per set (per room cluster)

        private static void BuildDais(SetInfo si, Transform parent, Color tint, Sprite white, List<Room> rooms)
        {
            var groups = new Dictionary<int, List<StoryPanel>>();
            foreach (StoryPanel m in si.members)
            {
                if (m == null) continue;
                int ri = -1;
                float bestArea = float.MaxValue;
                for (int r = 0; r < rooms.Count; r++)
                    if (rooms[r].rect.Contains(m.transform.position) && rooms[r].rect.width * rooms[r].rect.height < bestArea)
                    { bestArea = rooms[r].rect.width * rooms[r].rect.height; ri = r; }
                List<StoryPanel> list;
                if (!groups.TryGetValue(ri, out list)) { list = new List<StoryPanel>(); groups[ri] = list; }
                list.Add(m);
            }
            foreach (KeyValuePair<int, List<StoryPanel>> g in groups)
            {
                Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
                foreach (StoryPanel m in g.Value)
                {
                    Vector2 p = m.transform.position;
                    min = Vector2.Min(min, p); max = Vector2.Max(max, p);
                }
                min -= new Vector2(0.85f, 0.75f); max += new Vector2(0.85f, 0.75f);
                if (g.Key >= 0)
                {
                    Rect rr = rooms[g.Key].rect;
                    min = Vector2.Max(min, new Vector2(rr.xMin + 0.35f, rr.yMin + 0.35f));
                    max = Vector2.Min(max, new Vector2(rr.xMax - 0.35f, rr.yMax - 0.35f));
                }
                if (max.x <= min.x || max.y <= min.y) continue;
                // dais: dark plate plus an outline, drawn above the room floor (order 1) and below cables via z
                var go = new GameObject("Dais");
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f, 0.02f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = white;
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = max - min;
                sr.color = tint;
                sr.sortingOrder = 2;
                si.items.Add(new StorySetGlow.Item { renderer = sr, kind = StorySetGlow.Kind.Dais });
            }
        }

        // ------------------------------------------------------------------ A3 inlay + A6 chevrons

        private static void BuildCableDecor(SetInfo si, Transform parent, List<StoryCable> cables, Color tint, Sprite white, Sprite cableSprite)
        {
            Sprite inlaySprite = cableSprite != null ? cableSprite : white;
            for (int mi = 0; mi < si.members.Length; mi++)
            {
                StoryPanel m = si.members[mi];
                if (m == null) continue;
                foreach (StoryCable cable in cables)
                {
                    if (cable.source != m) continue;
                    var segs = new List<SpriteRenderer>();
                    foreach (Transform t in cable.transform)
                    {
                        var sr = t.GetComponent<SpriteRenderer>();
                        if (sr != null && t.name.StartsWith("Seg_")) segs.Add(sr);
                    }
                    if (segs.Count == 0) continue;
                    // only member-to-member cables: the far end lands on another member of the same set
                    Vector2 end = segs[segs.Count - 1].transform.position;
                    bool toMember = false;
                    foreach (StoryPanel o in si.members)
                        if (o != null && o != m && Vector2.Distance(o.transform.position, end) < 1.1f) toMember = true;
                    if (!toMember) continue;

                    for (int s = 0; s < segs.Count; s++)
                    {
                        SpriteRenderer seg = segs[s];
                        var inlay = new GameObject("Inlay");
                        inlay.transform.SetParent(parent, false);
                        inlay.transform.position = new Vector3(seg.transform.position.x, seg.transform.position.y, 0.01f);
                        inlay.transform.rotation = seg.transform.rotation;
                        var isr = inlay.AddComponent<SpriteRenderer>();
                        isr.sprite = inlaySprite;
                        isr.drawMode = SpriteDrawMode.Sliced;
                        isr.size = new Vector2(seg.size.x + 0.06f, 0.42f);
                        isr.color = tint;
                        isr.sortingOrder = 2;
                        si.items.Add(new StorySetGlow.Item { renderer = isr, kind = StorySetGlow.Kind.Inlay, member = mi });

                        // chevrons every other segment (about 1.4 units), skipping spots hugging the panels
                        if (s % 2 != 1 && segs.Count > 1) continue;
                        Vector2 p = seg.transform.position;
                        bool nearPanel = false;
                        foreach (StoryPanel o in si.members)
                            if (o != null && Vector2.Distance(o.transform.position, p) < 0.75f) nearPanel = true;
                        if (nearPanel) continue;
                        MakeChevron(si, parent, p, seg.transform.rotation, tint, white, mi);
                    }
                }
            }
        }

        private static void MakeChevron(SetInfo si, Transform parent, Vector2 pos, Quaternion rot, Color tint, Sprite white, int member)
        {
            var go = new GameObject("Chevron");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.rotation = rot;
            for (int side = -1; side <= 1; side += 2)
            {
                var bar = new GameObject("Bar");
                bar.transform.SetParent(go.transform, false);
                bar.transform.localPosition = new Vector3(-0.03f, 0.06f * side, 0f);
                bar.transform.localRotation = Quaternion.Euler(0f, 0f, -38f * side);
                var sr = bar.AddComponent<SpriteRenderer>();
                sr.sprite = white;
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = new Vector2(0.2f, 0.05f);
                sr.color = tint;
                sr.sortingOrder = 3;
                si.items.Add(new StorySetGlow.Item { renderer = sr, kind = StorySetGlow.Kind.Chevron, member = member });
            }
        }

        // ------------------------------------------------------------------ A4 altar

        private static void BuildAltar(SetInfo si, Transform parent, Color tint, Sprite white, List<StoryPanel> panels,
            List<StoryCable> cables, List<StoryDoor> doors, List<Rect> usedAltars)
        {
            if (!si.hasRoom) return;
            var inRoom = new List<Vector2>();
            foreach (StoryPanel m in si.members)
                if (m != null && si.room.rect.Contains(m.transform.position)) inRoom.Add(m.transform.position);
            if (inRoom.Count == 0) return;
            Vector2 centroid = Vector2.zero;
            foreach (Vector2 v in inRoom) centroid += v;
            centroid /= inRoom.Count;

            float w = Mathf.Max(1.5f, si.members.Length * 0.42f + 0.5f), h = 0.6f;
            si.altarW = w;
            var segPositions = new List<Vector2>();
            foreach (StoryCable c in cables)
                foreach (Transform t in c.transform) segPositions.Add(t.position);

            Rect rr = si.room.rect;
            bool found = false;
            float bestD = float.MaxValue;
            Vector2 best = Vector2.zero;
            for (float y = rr.yMin + 1.3f; y <= rr.yMax - 1.3f; y += 0.5f)
            {
                for (float x = rr.xMin + w * 0.5f + 1.0f; x <= rr.xMax - w * 0.5f - 1.0f; x += 0.5f)
                {
                    var box = new Rect(x - w * 0.5f - 0.5f, y - h * 0.5f - 0.5f, w + 1.0f, h + 1.0f);
                    if (!Free(box, new Vector2(x, y), panels, segPositions, doors, usedAltars)) continue;
                    float d = (new Vector2(x, y) - centroid).sqrMagnitude;
                    if (d < bestD) { bestD = d; best = new Vector2(x, y); found = true; }
                }
            }
            if (!found) return;

            si.altar = best; si.hasAltar = true;
            usedAltars.Add(new Rect(best.x - w * 0.5f - 0.6f, best.y - h * 0.5f - 0.6f, w + 1.2f, h + 1.2f));

            var altar = new GameObject("Altar");
            altar.transform.SetParent(parent, false);
            altar.transform.position = new Vector3(best.x, best.y, 0f);
            MakeBox(altar.transform, "Rim", Vector2.zero, new Vector2(w + 0.12f, h + 0.12f), tint, 3, white, si, StorySetGlow.Kind.Altar);
            MakeBox(altar.transform, "Body", Vector2.zero, new Vector2(w, h), new Color(0.07f, 0.08f, 0.12f, 1f), 4, white, null, StorySetGlow.Kind.Altar);

            // the set's pips move onto the altar (the StorySet object itself relocates; Refresh is unchanged)
            si.set.transform.position = new Vector3(best.x, best.y, 0f);
            int n = si.members.Length;
            for (int i = 0; i < n; i++)
            {
                Transform pip = si.set.transform.Find("Pip_" + i);
                if (pip == null) continue;
                pip.localPosition = new Vector3((i - (n - 1) * 0.5f) * 0.42f, 0f, 0f);
                var psr = pip.GetComponent<SpriteRenderer>();
                if (psr != null) psr.sortingOrder = 6;
            }

            // spurs: a thin set-coloured line from each member in this room to the altar ("all cables lead to the altar")
            for (int i = 0; i < si.members.Length; i++)
            {
                StoryPanel m = si.members[i];
                if (m == null || !rr.Contains(m.transform.position)) continue;
                Vector2 p = m.transform.position;
                Vector2 corner = new Vector2(p.x, best.y);
                MakeSpur(si, parent, p, corner, tint, white, i);
                MakeSpur(si, parent, corner, best, tint, white, i);
            }
        }

        private static bool Free(Rect box, Vector2 c, List<StoryPanel> panels, List<Vector2> segs, List<StoryDoor> doors, List<Rect> used)
        {
            foreach (StoryPanel p in panels)
                if (box.Contains(p.transform.position) || Vector2.Distance(p.transform.position, c) < 1.3f) return false;
            foreach (Vector2 s in segs) if (box.Contains(s)) return false;
            foreach (StoryDoor d in doors) if (Vector2.Distance(d.transform.position, c) < 3.0f) return false;
            foreach (Rect u in used) if (u.Overlaps(box)) return false;
            return true;
        }

        private static void MakeBox(Transform parent, string name, Vector2 local, Vector2 size, Color color, int order, Sprite white,
            SetInfo trackFor, StorySetGlow.Kind kind)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
            sr.color = color;
            sr.sortingOrder = order;
            if (trackFor != null) trackFor.items.Add(new StorySetGlow.Item { renderer = sr, kind = kind });
        }

        private static void MakeSpur(SetInfo si, Transform parent, Vector2 a, Vector2 b, Color tint, Sprite white, int member)
        {
            float len = Vector2.Distance(a, b);
            if (len < 0.05f) return;
            var go = new GameObject("Spur");
            go.transform.SetParent(parent, false);
            Vector2 mid = (a + b) * 0.5f;
            go.transform.position = new Vector3(mid.x, mid.y, 0.015f);
            Vector2 d = (b - a).normalized;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = new Vector2(len, 0.1f);
            sr.color = tint;
            sr.sortingOrder = 2;
            si.items.Add(new StorySetGlow.Item { renderer = sr, kind = StorySetGlow.Kind.Inlay, member = member });
        }

        // ------------------------------------------------------------------ A7 doorway pips

        private static void BuildDoorways(SetInfo si, Transform parent, Color tint, Sprite white, List<StoryDoor> doors, List<SetInfo> allSets)
        {
            if (!si.hasRoom) return;
            Rect r = si.room.rect;
            int n = si.members.Length;
            foreach (StoryDoor d in doors)
            {
                Vector2 dp = d.transform.position;
                var slab = d.transform.Find("Slab");
                var slabSr = slab != null ? slab.GetComponent<SpriteRenderer>() : null;
                Vector2 size = slabSr != null ? slabSr.size : new Vector2(0.6f, 3f);
                bool vertical = size.y > size.x; // a door in a west/east wall
                Vector2 inward, along;
                if (vertical)
                {
                    if (Mathf.Abs(dp.x - r.xMin) < 0.7f && dp.y > r.yMin && dp.y < r.yMax) inward = Vector2.right;
                    else if (Mathf.Abs(dp.x - r.xMax) < 0.7f && dp.y > r.yMin && dp.y < r.yMax) inward = Vector2.left;
                    else continue;
                    along = Vector2.up;
                }
                else
                {
                    if (Mathf.Abs(dp.y - r.yMin) < 0.7f && dp.x > r.xMin && dp.x < r.xMax) inward = Vector2.up;
                    else if (Mathf.Abs(dp.y - r.yMax) < 0.7f && dp.x > r.xMin && dp.x < r.xMax) inward = Vector2.down;
                    else continue;
                    along = Vector2.right;
                }
                float half = (vertical ? size.y : size.x) * 0.5f;
                float side = si.indexInRoom % 2 == 0 ? 1f : -1f; // A8: the second set's pips sit on the other side of the doorway
                float spacing = 0.3f;
                Vector2 start = dp + inward * 0.7f + along * side * (half + 0.45f);
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = start + along * side * (i * spacing);
                    var go = new GameObject("DoorPip_" + d.name + "_" + i);
                    go.transform.SetParent(parent, false);
                    go.transform.position = new Vector3(p.x, p.y, 0f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = white;
                    sr.drawMode = SpriteDrawMode.Sliced;
                    sr.size = new Vector2(0.2f, 0.2f);
                    sr.color = StorySet.PipOffColor;
                    sr.sortingOrder = 3;
                    si.items.Add(new StorySetGlow.Item { renderer = sr, kind = StorySetGlow.Kind.Doorway, pipIndex = i });
                }
            }
        }
    }
}
