using System.Collections.Generic;
using LaserTrace.Presentation;
using UnityEditor;
using UnityEngine;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Visual polish for the overworld facility, applied by the scene builder after the environment exists.
    /// Everything here is deterministic (fixed seeds), collider-free and respects the sorting contract
    /// (floor 1, cables 2, walls 3, corner caps 4, kiosks 5-8, laser gates & emitter posts 7-9, player 12).
    /// </summary>
    internal static class FacilityDecor
    {
        private const string SpritesFolder = "Assets/Art/Sprites";

        private struct Rect2 { public float cx, cy, w, h; public string sprite; public bool Horizontal { get { return w >= h; } } }

        public static void Apply(Transform env, Camera cam)
        {
            Sprite shade = Load("Env_ShadeEdge");
            Sprite cap = Load("Decor_WallCap");
            var decals = new[]
            {
                Load("Decor_FloorCrack_A"), Load("Decor_FloorCrack_B"), Load("Decor_FloorStain_A"),
                Load("Decor_FloorStain_B"), Load("Decor_FloorScuff"), Load("Decor_FloorGrate")
            };

            var root = new GameObject("Decor").transform;
            root.SetParent(env, false);

            var floors = new List<SpriteRenderer>();
            var walls = new List<Rect2>();
            var panelPositions = new List<Vector2>();
            foreach (SpriteRenderer sr in env.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr.drawMode != SpriteDrawMode.Tiled || sr.sprite == null) continue;
                if (sr.name.StartsWith("Floor_")) floors.Add(sr);
                else if (sr.name.StartsWith("Wall_"))
                    walls.Add(new Rect2 { cx = sr.transform.position.x, cy = sr.transform.position.y, w = sr.size.x, h = sr.size.y, sprite = sr.sprite.name });
            }
            foreach (StoryPanel p in env.GetComponentsInChildren<StoryPanel>(true)) panelPositions.Add(p.transform.position);

            AddWallShadows(root, walls, shade);
            AddCornerCaps(root, walls, cap);
            AddVoidGrid(root, floors);
            AddFloorPatterns(root, floors);
            AddDoorFrames(root, env);
            ScatterFloorDecals(root, floors, decals, panelPositions);
            AddProps(root, env, floors, panelPositions);
            AddAmbience(env);

            if (cam != null && cam.GetComponentInChildren<AmbientVignette>() == null)
            {
                var v = new GameObject("Vignette");
                v.transform.SetParent(cam.transform, false);
                v.AddComponent<AmbientVignette>();
            }
        }

        // ------------------------------------------------------------ soft inner shadow along walls

        private static void AddWallShadows(Transform root, List<Rect2> walls, Sprite shade)
        {
            const float depth = 0.65f;
            const float spriteW = 0.64f, spriteH = 0.08f;
            foreach (Rect2 w in walls)
            {
                float angle; Vector2 pos; float length;
                switch (w.sprite)
                {
                    case "Env_Wall":   angle = -90f; pos = new Vector2(w.cx, w.cy - w.h * 0.5f - depth * 0.5f); length = Mathf.Max(0.2f, w.w - 0.2f); break;
                    case "Env_Wall_S": angle = 90f;  pos = new Vector2(w.cx, w.cy + w.h * 0.5f + depth * 0.5f); length = Mathf.Max(0.2f, w.w - 0.2f); break;
                    case "Env_Wall_W": angle = 0f;   pos = new Vector2(w.cx + w.w * 0.5f + depth * 0.5f, w.cy); length = Mathf.Max(0.2f, w.h - 0.2f); break;
                    case "Env_Wall_E": angle = 180f; pos = new Vector2(w.cx - w.w * 0.5f - depth * 0.5f, w.cy); length = Mathf.Max(0.2f, w.h - 0.2f); break;
                    default: continue;
                }
                var go = new GameObject("WallShade");
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(pos.x, pos.y, -0.01f);
                go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
                go.transform.localScale = new Vector3(depth / spriteW, length / spriteH, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = shade;
                sr.sortingOrder = 1;
            }
        }

        // ------------------------------------------------------------ posts where perpendicular walls meet (sortingOrder 4 covers all seams)

        private static void AddCornerCaps(Transform root, List<Rect2> walls, Sprite cap)
        {
            const float eps = 0.14f;
            var seen = new HashSet<long>();
            float capUnit = cap != null ? Mathf.Max(0.01f, cap.bounds.size.x) : 0.32f;

            foreach (Rect2 h in walls)
            {
                if (!h.Horizontal) continue;
                float hMin = h.cx - h.w * 0.5f, hMax = h.cx + h.w * 0.5f;
                float hyMin = h.cy - h.h * 0.5f, hyMax = h.cy + h.h * 0.5f;

                foreach (Rect2 v in walls)
                {
                    if (v.Horizontal) continue;
                    float vMin = v.cy - v.h * 0.5f, vMax = v.cy + v.h * 0.5f;
                    float vxMin = v.cx - v.w * 0.5f, vxMax = v.cx + v.w * 0.5f;

                    // Place a corner post at every perpendicular wall intersection / abutting joint so side-wall stripes never bleed into corners.
                    if (vMax < hyMin - eps || vMin > hyMax + eps || hMax < vxMin - eps || hMin > vxMax + eps) continue;

                    long key = ((long)Mathf.RoundToInt(v.cx * 10f) << 32) ^ (uint)Mathf.RoundToInt(h.cy * 10f);
                    if (!seen.Add(key)) continue;

                    float postW = Mathf.Max(0.82f, Mathf.Max(v.w, h.h) + 0.02f);
                    var go = new GameObject("WallCap");
                    go.transform.SetParent(root, false);
                    go.transform.position = new Vector3(v.cx, h.cy, -0.02f);
                    go.transform.localScale = new Vector3(postW / capUnit, postW / capUnit, 1f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = cap;
                    sr.sortingOrder = 4; // Strictly above wall order (3) so corners always show the steel corner cap, never side-wall stripes.
                }
            }
        }

        // ------------------------------------------------------------ floor cracks, stains, grates, scuffs

        private static void ScatterFloorDecals(Transform root, List<SpriteRenderer> floors, Sprite[] decals, List<Vector2> panels)
        {
            foreach (SpriteRenderer f in floors)
            {
                var rng = new System.Random(StableHash(f.name));
                Vector2 c = f.transform.position;
                Vector2 half = f.size * 0.5f - new Vector2(0.9f, 0.9f);
                if (half.x <= 0.2f || half.y <= 0.2f) continue;
                int count = Mathf.RoundToInt(f.size.x * f.size.y / 11f);
                for (int i = 0; i < count; i++)
                {
                    float x = c.x + (float)(rng.NextDouble() * 2 - 1) * half.x;
                    float y = c.y + (float)(rng.NextDouble() * 2 - 1) * half.y;
                    int kind = rng.Next(100);
                    int idx = kind < 22 ? 0 : kind < 40 ? 1 : kind < 55 ? 2 : kind < 68 ? 3 : kind < 92 ? 4 : 5;
                    bool near = false;
                    foreach (Vector2 p in panels) if ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y) < 1.4f) { near = true; break; }
                    if (near) continue;

                    var go = new GameObject("FloorDecal");
                    go.transform.SetParent(root, false);
                    go.transform.position = new Vector3(x, y, -0.005f);
                    float scale = idx == 5 ? 1f : 0.9f + (float)rng.NextDouble() * 0.7f;
                    go.transform.localScale = new Vector3(scale, scale, 1f);
                    go.transform.rotation = Quaternion.Euler(0f, 0f, 90f * rng.Next(4));
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = decals[idx];
                    sr.sortingOrder = 1;
                }
            }
        }

        // ------------------------------------------------------------ integer-snapped blueprint grid, per-wing floor patterns, laser gate emitters

        private static SpriteRenderer MakeTiled(Transform parent, string name, Sprite s, Vector2 pos, Vector2 size, float z, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, z);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingOrder = order;
            return sr;
        }

        private static void AddVoidGrid(Transform root, List<SpriteRenderer> floors)
        {
            if (floors.Count == 0) return;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (SpriteRenderer f in floors)
            {
                Vector2 p = f.transform.position, h = f.size * 0.5f;
                min = Vector2.Min(min, p - h); max = Vector2.Max(max, p + h);
            }
            min -= new Vector2(32f, 32f); max += new Vector2(32f, 32f);
            // Snap min and max to exact multiples of 4.0 units (256px / 64 PPU = 4.0u, 1.0u sub-grid) so every blueprint line aligns with integer rooms.
            min = new Vector2(Mathf.Floor(min.x / 4f) * 4f, Mathf.Floor(min.y / 4f) * 4f);
            max = new Vector2(Mathf.Ceil(max.x / 4f) * 4f, Mathf.Ceil(max.y / 4f) * 4f);
            MakeTiled(root, "VoidGrid", Load("Env_VoidGrid"), (min + max) * 0.5f, max - min, 0.5f, -10);
        }

        private static void AddFloorPatterns(Transform root, List<SpriteRenderer> floors)
        {
            var holder = new GameObject("FloorPatterns").transform;
            holder.SetParent(root, false);
            var cache = new Dictionary<string, Sprite>();
            foreach (SpriteRenderer f in floors)
            {
                string n = f.name, pat = null;
                if (n.StartsWith("Floor_M")) pat = "Mirror";
                else if (n.StartsWith("Floor_Relay") || n.StartsWith("Floor_StarRP")) pat = "Relay";
                else if (n.StartsWith("Floor_Clockwork") || n.StartsWith("Floor_StarRC") || n.StartsWith("Floor_StarCE")) pat = "Clockwork";
                else if (n.StartsWith("Floor_Tower") || n.StartsWith("Floor_StarPrism") || n.StartsWith("Floor_StarCP") || n.StartsWith("Floor_StarCore")) pat = "Tower";
                else if (n.StartsWith("Floor_Vault") || n.StartsWith("Floor_StarSouth")) pat = "Vault";
                else if (n.StartsWith("Floor_Annex")) pat = "Annex";
                else if (n.StartsWith("Floor_Gallery") || n.StartsWith("Floor_StarSG") || n.StartsWith("Floor_StarEG")) pat = "Gallery";
                if (pat == null) continue;
                Sprite s;
                if (!cache.TryGetValue(pat, out s)) { s = Load("Env_FloorPat_" + pat); cache[pat] = s; }
                MakeTiled(holder, "Pat_" + n, s, f.transform.position, f.size, -0.003f, 1);
            }
        }

        private static void AddDoorFrames(Transform root, Transform env)
        {
            Sprite post = Load("Decor_DoorPost"), lamp = Load("Decor_DoorLamp");
            float postUnit = post != null ? Mathf.Max(0.01f, post.bounds.size.x) : 0.32f;
            var holder = new GameObject("DoorFrames").transform;
            holder.SetParent(root, false);
            foreach (Transform t in env)
            {
                if (!t.name.StartsWith("Door_")) continue;
                Transform slab = t.Find("Slab");
                var slabSr = slab != null ? slab.GetComponent<SpriteRenderer>() : null;
                if (slabSr == null) continue;
                Vector2 size = slabSr.drawMode == SpriteDrawMode.Tiled ? slabSr.size : (Vector2)slabSr.bounds.size;
                bool horizontal = size.x >= size.y;
                float half = (horizontal ? size.x : size.y) * 0.5f + 0.08f;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 p = slab.position + (horizontal ? new Vector3(side * half, 0f, 0f) : new Vector3(0f, side * half, 0f));
                    p.z = -0.02f;
                    var go = new GameObject("DoorPost");
                    go.transform.SetParent(holder, false);
                    go.transform.position = p;
                    go.transform.localScale = horizontal ? new Vector3(0.36f / postUnit, 0.82f / postUnit, 1f) : new Vector3(0.82f / postUnit, 0.36f / postUnit, 1f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = post;
                    sr.sortingOrder = 10;

                    var lg = new GameObject("DoorLamp");
                    lg.transform.SetParent(holder, false);
                    lg.transform.position = new Vector3(p.x, p.y, -0.03f);
                    lg.transform.localScale = new Vector3(2.8f, 2.8f, 1f);
                    var lsr = lg.AddComponent<SpriteRenderer>();
                    lsr.sprite = lamp;
                    lsr.sortingOrder = 11;
                    lsr.color = new Color(1f, 0.45f, 0.45f, 0.92f);
                }
            }
        }

        // ------------------------------------------------------------ props: crates, plants, puddles, debris, broken drones

        private static Vector2 Candidate(Vector2 c, float hx, float hy, int i)
        {
            float sx = (i == 0 || i == 3) ? -1f : 1f;
            float sy = (i == 0 || i == 1) ? 1f : -1f;
            if (i < 4) return c + new Vector2(sx * hx, sy * hy);
            if (i < 6) return c + new Vector2(0f, (i == 4 ? -1f : 1f) * hy);
            return c + new Vector2((i == 6 ? -1f : 1f) * hx, 0f);
        }

        private static bool Blocked(Bounds box, Vector2 pos, List<Bounds> avoid, List<Vector2> panels, float panelDistSq)
        {
            foreach (Bounds b in avoid) if (box.Intersects(b)) return true;
            foreach (Vector2 p in panels) if ((p - pos).sqrMagnitude < panelDistSq) return true;
            return false;
        }

        private static void AddProps(Transform root, Transform env, List<SpriteRenderer> floors, List<Vector2> panels)
        {
            Sprite[] setPieces = { Load("Decor_Console"), Load("Decor_Spool"), Load("Decor_Shelf"), Load("Decor_Lamp") };
            Sprite crateA = Load("Decor_CrateA"), crateB = Load("Decor_CrateB"), plant = Load("Decor_Plant");
            Sprite puddle = Load("Decor_Puddle"), debris = Load("Decor_Debris"), drone = Load("Decor_BrokenDrone");

            var avoid = new List<Bounds>();
            foreach (Transform t in env)
            {
                bool structure = t.name.StartsWith("Wall_") && (t.name.Contains("_Block") || t.name.Contains("_Pillar") || t.name.Contains("_Div") || t.name.Contains("_Alc_"));
                if (!(structure || t.name.StartsWith("Aha_") || t.name.StartsWith("Window_") || t.name.StartsWith("Cable_") || t.name.StartsWith("Door_") || t.name == FacilitySetVisuals.RootName)) continue;
                foreach (Renderer r in t.GetComponentsInChildren<Renderer>(true)) avoid.Add(r.bounds);
            }
            foreach (StoryPanel p in env.GetComponentsInChildren<StoryPanel>(true))
                foreach (Renderer r in p.GetComponentsInChildren<Renderer>(true)) avoid.Add(r.bounds);

            var props = new GameObject("Props").transform;
            props.SetParent(root, false);

            foreach (SpriteRenderer f in floors)
            {
                if (f.size.x < 8f || f.size.y < 8f) continue;
                bool overgrown = f.name.Contains("Annex") || f.name.Contains("Tower") || f.name.Contains("Gallery");
                var rng = new System.Random(StableHash(f.name) ^ 0x5bd1);
                Vector2 c = f.transform.position;
                float hx = f.size.x * 0.5f - 0.85f, hy = f.size.y * 0.5f - 0.85f;

                int wanted = f.size.x * f.size.y >= 110f ? 2 : 1;
                int placed = 0;
                int start = rng.Next(8);
                for (int k = 0; k < 8 && placed < wanted; k++)
                {
                    int i = (start + k * 3) % 8;
                    if (rng.Next(100) >= 75) continue;
                    Vector2 pos = Candidate(c, hx, hy, i);
                    var box = new Bounds(new Vector3(pos.x, pos.y, 0f), new Vector3(2.0f, 2.0f, 10f));
                    if (Blocked(box, pos, avoid, panels, 3.4f)) continue;
                    Sprite sp = setPieces[rng.Next(setPieces.Length)];
                    float rot = i < 4 ? (pos.y < c.y ? 180f : 0f) : i == 4 ? 180f : i == 5 ? 0f : i == 6 ? 90f : -90f;
                    var go = new GameObject("Set_" + sp.name);
                    go.transform.SetParent(props, false);
                    go.transform.position = new Vector3(pos.x, pos.y, -0.012f);
                    go.transform.rotation = Quaternion.Euler(0f, 0f, rot);
                    go.transform.localScale = new Vector3(1.9f, 1.9f, 1f);
                    var ssr = go.AddComponent<SpriteRenderer>();
                    ssr.sprite = sp;
                    ssr.sortingOrder = 2;
                    avoid.Add(box);
                    placed++;
                }

                for (int i = 0; i < 8; i++)
                {
                    bool corner = i < 4;
                    Vector2 pos = Candidate(c, hx, hy, i);

                    int roll = rng.Next(100);
                    if (roll >= (corner ? 88 : 58)) continue;
                    int pick = rng.Next(100);

                    Sprite s; float scale, rot; int order; float z;
                    if (corner)
                    {
                        if (pick < (overgrown ? 45 : 22)) { s = plant; scale = 1.5f + (float)rng.NextDouble() * 0.5f; rot = rng.Next(360); order = 2; z = -0.012f; }
                        else if (pick < 60) { s = crateA; scale = 1.3f; rot = (float)(rng.NextDouble() * 24 - 12); order = 2; z = -0.012f; }
                        else if (pick < 75) { s = crateB; scale = 1.3f; rot = (float)(rng.NextDouble() * 24 - 12); order = 2; z = -0.012f; }
                        else if (pick < 88) { s = debris; scale = 1.5f; rot = rng.Next(360); order = 1; z = -0.008f; }
                        else { s = drone; scale = 1.1f; rot = rng.Next(360); order = 2; z = -0.012f; }
                    }
                    else
                    {
                        if (pick < 55) { s = puddle; scale = 1.6f + (float)rng.NextDouble() * 0.8f; rot = rng.Next(360); order = 1; z = -0.007f; }
                        else if (pick < 85) { s = debris; scale = 1.3f; rot = rng.Next(360); order = 1; z = -0.008f; }
                        else { s = plant; scale = 1.2f; rot = rng.Next(360); order = 2; z = -0.012f; }
                    }

                    var box = new Bounds(new Vector3(pos.x, pos.y, 0f), new Vector3(1.3f, 1.3f, 10f));
                    if (Blocked(box, pos, avoid, panels, 2.6f)) continue;

                    var go = new GameObject("Prop_" + s.name);
                    go.transform.SetParent(props, false);
                    go.transform.position = new Vector3(pos.x, pos.y, z);
                    go.transform.rotation = Quaternion.Euler(0f, 0f, rot);
                    go.transform.localScale = new Vector3(scale, scale, 1f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = s;
                    sr.sortingOrder = order;
                }
            }
        }

        // ------------------------------------------------------------ dust motes and breathing wing lights

        private static void AddAmbience(Transform env)
        {
            if (Object.FindFirstObjectByType<AmbientDust>() == null)
            {
                var dust = new GameObject("AmbientDust");
                dust.AddComponent<AmbientDust>();
            }
            foreach (UnityEngine.Rendering.Universal.Light2D l in env.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
            {
                if (!l.name.StartsWith("Light_") || l.GetComponent<AmbientLightBreath>() != null) continue;
                var b = l.gameObject.AddComponent<AmbientLightBreath>();
                b.amount = l.name == "Light_Tower" ? 0.12f : 0.07f;
            }
        }

        // ------------------------------------------------------------ helpers

        private static int StableHash(string s)
        {
            unchecked { int h = 17; foreach (char ch in s) h = h * 31 + ch; return h; }
        }

        private static Sprite Load(string name)
        {
            string path = SpritesFolder + "/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            bool wantGridPpu = name.StartsWith("Env_FloorPat") || name.StartsWith("Env_VoidGrid");
            if (importer != null && wantGridPpu && Mathf.Abs(importer.spritePixelsToUnits - 64f) > 0.01f)
            {
                importer.spritePixelsToUnits = 64f;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;
            if (importer == null) throw new System.IO.FileNotFoundException("Missing decor sprite " + path + " (run Tools/GenEnvDecor.ps1)");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            if (wantGridPpu)
            {
                importer.spritePixelsToUnits = 64f;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Point;
            }
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
