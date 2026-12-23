using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The Spectrum Wall in the hub: one glass column per wing colour that fills with light as shards of that colour are
    /// collected, while the whole wall (and the hub around it) glows brighter. It is the permanent, wordless record of how much
    /// of the facility you have found. The columns are built at runtime from the shards in the scene.
    /// </summary>
    public sealed class SpectrumWall : MonoBehaviour, IStoryReactive
    {
        private sealed class Column
        {
            public Color Tint;
            public int Total;
            public int Found;
            public float Fill;      // animated 0..1
            public Transform FillBar;
            public SpriteRenderer FillRenderer;
            public SpriteRenderer Cap;
        }

        private const float Width = 0.30f;
        private const float Height = 1.15f;

        private readonly List<Column> _columns = new List<Column>();
        private Light2D _light;
        private bool _built;
        private float _overall;
        private float _overallShown;

        private void Build(StoryWorld world)
        {
            _built = true;
            var byColour = new Dictionary<string, Column>();
            foreach (StoryShard shard in world.Shards)
            {
                string key = ColorUtility.ToHtmlStringRGB(shard.Tint);
                Column column;
                if (!byColour.TryGetValue(key, out column))
                {
                    column = new Column { Tint = shard.Tint };
                    byColour[key] = column;
                    _columns.Add(column);
                }
                column.Total++;
            }
            // A stable, pleasant order: by hue, like a spectrum.
            _columns.Sort((a, b) => Hue(a.Tint).CompareTo(Hue(b.Tint)));

            float spacing = Mathf.Min(0.42f, 3.2f / Mathf.Max(1, _columns.Count));
            float left = -(_columns.Count - 1) * spacing / 2f;
            for (int i = 0; i < _columns.Count; i++)
            {
                Column c = _columns[i];
                float x = left + i * spacing;

                // frame, dark glass, and the fill that rises inside it
                MakeBar("Frame", new Vector2(x, Height / 2f), new Vector2(Width + 0.07f, Height + 0.07f), new Color(0.05f, 0.06f, 0.09f, 1f), 5);
                MakeBar("Glass", new Vector2(x, Height / 2f), new Vector2(Width, Height), new Color(c.Tint.r * 0.25f, c.Tint.g * 0.25f, c.Tint.b * 0.25f, 0.9f), 6);
                SpriteRenderer fill = MakeBar("Fill", new Vector2(x, 0f), new Vector2(Width, 0.001f), Color.Lerp(c.Tint, Color.white, 0.15f), 7);
                c.FillBar = fill.transform;
                c.FillRenderer = fill;
                c.Cap = MakeBar("Cap", new Vector2(x, 0f), new Vector2(Width, 0.05f), Color.white, 8);
                c.Cap.enabled = false;
            }

            var lightGo = new GameObject("WallGlow");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, Height / 2f, 0f);
            _light = lightGo.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.pointLightOuterRadius = 7f;
            _light.pointLightInnerRadius = 0.5f;
            _light.color = Color.white;
            _light.intensity = 0.1f;
        }

        private static float Hue(Color c)
        {
            float h, s, v;
            Color.RGBToHSV(c, out h, out s, out v);
            return h;
        }

        private SpriteRenderer MakeBar(string name, Vector2 center, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.sortingOrder = order;
            sr.color = color;
            go.transform.localPosition = new Vector3(center.x, center.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);   // the square sprite is exactly one unit
            return sr;
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            if (!_built) Build(world);
            var counts = new Dictionary<string, int>();
            int found = 0, total = 0;
            foreach (StoryShard shard in world.Shards)
            {
                total++;
                if (!world.Progress.HasFoundShard(shard.shardId)) continue;
                found++;
                string key = ColorUtility.ToHtmlStringRGB(shard.Tint);
                int n;
                counts.TryGetValue(key, out n);
                counts[key] = n + 1;
            }
            foreach (Column c in _columns)
            {
                int n;
                counts.TryGetValue(ColorUtility.ToHtmlStringRGB(c.Tint), out n);
                c.Found = n;
                if (!animate) c.Fill = c.Total > 0 ? n / (float)c.Total : 0f;
            }
            _overall = total > 0 ? found / (float)total : 0f;
            if (!animate) _overallShown = _overall;
        }

        private void Update()
        {
            if (!_built) return;
            foreach (Column c in _columns)
            {
                float target = c.Total > 0 ? c.Found / (float)c.Total : 0f;
                c.Fill = Mathf.MoveTowards(c.Fill, target, Time.deltaTime * 0.45f);
                float h = Mathf.Max(0.001f, Height * c.Fill);
                c.FillBar.localScale = new Vector3(Width, h, 1f);
                c.FillBar.localPosition = new Vector3(c.FillBar.localPosition.x, h / 2f, 0f);
                bool filling = c.Fill > 0.001f;
                c.Cap.enabled = filling;
                if (filling)
                {
                    c.Cap.transform.localPosition = new Vector3(c.FillBar.localPosition.x, h, 0f);
                    float shimmer = 0.6f + 0.4f * Mathf.Sin(Time.time * 4f + c.FillBar.localPosition.x * 9f);
                    c.Cap.color = new Color(1f, 1f, 1f, shimmer);
                }
            }
            _overallShown = Mathf.MoveTowards(_overallShown, _overall, Time.deltaTime * 0.35f);
            if (_light != null) _light.intensity = 0.1f + 1.0f * _overallShown;
        }
    }
}
