using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A prism shard: a collectible gem lying in the facility, in the colour of the wing it is in. Walk into it to pick it up
    /// (<see cref="StoryWorld"/> notices, saves it and throws the celebration). Some shards are hidden until you do something:
    /// they show as a faint outline ("not yet") and wake up with a soft chime when the panels they wait for are solved, or
    /// when a keystone panel is solved flawlessly (a "par prism").
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StoryShard : MonoBehaviour, IStoryReactive
    {
        [Tooltip("Unique id; it is what the save file records.")]
        public string shardId = "S00";
        [Tooltip("Panels that must all be solved before the shard appears (a faint outline shows until then).")]
        public StoryPanel[] requires = new StoryPanel[0];
        [Tooltip("A par prism: appears when this panel has been solved flawlessly (first try / par taps).")]
        public StoryPanel requiresFlawless;
        [Tooltip("Show this shard on the map once its room has been visited. Secret shards switch this off.")]
        public bool showOnMap = true;

        /// <summary>The wing colour (taken from the room the shard lies in).</summary>
        public Color Tint { get; private set; }
        public bool Collected { get; private set; }
        public bool Available { get; private set; }
        public Vector2 Position { get { return _home; } }

        private Vector3 _home;
        private float _phase;
        private SpriteRenderer _body;
        private SpriteRenderer _halo;
        private SpriteRenderer _ghost;
        private Light2D _light;
        private bool _built;

        private void Awake()
        {
            Build();
        }

        private void Build()
        {
            if (_built) return;
            _built = true;
            _home = transform.position;
            _phase = Mathf.Abs(_home.x * 1.7f + _home.y * 2.3f);
            StoryRoom room = StoryRooms.At(_home);
            Tint = room != null ? room.Tint : Theme.Cyan;

            _halo = MakeSprite("Halo", ProceduralSprites.Glow, new Color(Tint.r, Tint.g, Tint.b, 0.5f), 8, 1.7f);
            _body = MakeSprite("Body", ProceduralSprites.Shard, Color.Lerp(Tint, Color.white, 0.3f), 9, 0.55f);
            _ghost = MakeSprite("Ghost", ProceduralSprites.ShardOutline, new Color(Tint.r, Tint.g, Tint.b, 0.4f), 8, 0.55f);

            var lightGo = new GameObject("Glow");
            lightGo.transform.SetParent(transform, false);
            _light = lightGo.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.pointLightOuterRadius = 2.8f;
            _light.pointLightInnerRadius = 0.2f;
            _light.color = Tint;
            _light.intensity = 1f;
        }

        private SpriteRenderer MakeSprite(string name, Sprite sprite, Color color, int order, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            Build();
            GameProgress progress = world.Progress;
            Collected = progress.HasFoundShard(shardId);

            bool ready = true;
            if (requires != null)
                foreach (StoryPanel panel in requires)
                    if (panel != null && !progress.IsStorySolved(panel.panelId)) ready = false;
            if (requiresFlawless != null && !requiresFlawless.IsFlawless(progress)) ready = false;

            bool woke = ready && !Available && !Collected;
            Available = ready && !Collected;
            if (woke && animate && isActiveAndEnabled)
            {
                SoundPlayer.PlayShardReveal();
                ShardBurst.Ring(_home, Tint, 2.6f);
            }
            Apply();
        }

        private void Apply()
        {
            bool visible = !Collected;
            _body.enabled = visible && Available;
            _halo.enabled = visible && Available;
            _light.enabled = visible && Available;
            _ghost.enabled = visible && !Available;
        }

        private void Update()
        {
            if (Collected || !Available) return;
            float t = Time.time + _phase;
            transform.position = _home + Vector3.up * (0.09f * Mathf.Sin(t * 2.2f));
            // A fake spin about the vertical axis, so the gem catches the light.
            float spin = Mathf.Max(0.22f, Mathf.Abs(Mathf.Cos(t * 1.5f)));
            _body.transform.localScale = new Vector3(0.55f * spin, 0.55f, 1f);
            float pulse = 0.5f + 0.5f * Mathf.Sin(t * 3f);
            _halo.color = new Color(Tint.r, Tint.g, Tint.b, 0.35f + 0.3f * pulse);
            _light.intensity = 0.8f + 0.5f * pulse;
        }
    }

    /// <summary>
    /// The pickup celebration, drawn in the world: the shard leaps up spinning, bursts into sparks with a ring of light and a
    /// flash, then everything fades. Procedural (no particle assets) and cleans itself up.
    /// </summary>
    public sealed class ShardBurst : MonoBehaviour
    {
        public static void Spawn(Vector3 position, Color tint)
        {
            var go = new GameObject("ShardBurst");
            go.transform.position = position;
            go.AddComponent<ShardBurst>().StartCoroutine(go.GetComponent<ShardBurst>().Run(tint));
        }

        /// <summary>Just an expanding ring of light (a shard waking up).</summary>
        public static void Ring(Vector3 position, Color tint, float size)
        {
            var go = new GameObject("ShardRing");
            go.transform.position = position;
            var burst = go.AddComponent<ShardBurst>();
            burst.StartCoroutine(burst.RingOnly(tint, size));
        }

        private IEnumerator RingOnly(Color tint, float size)
        {
            SpriteRenderer ring = NewSprite("Ring", ProceduralSprites.Glow, new Color(tint.r, tint.g, tint.b, 0.8f), 11);
            for (float t = 0f; t < 0.7f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.7f;
                ring.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, size, 1f - (1f - k) * (1f - k));
                ring.color = new Color(tint.r, tint.g, tint.b, 0.8f * (1f - k));
                yield return null;
            }
            Destroy(gameObject);
        }

        private struct Spark
        {
            public Transform T;
            public SpriteRenderer R;
            public Vector2 Velocity;
            public float Life;
        }

        private SpriteRenderer NewSprite(string name, Sprite sprite, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        private IEnumerator Run(Color tint)
        {
            bool reduced = FeelSettings.ReducedEffects;
            Color bright = Color.Lerp(tint, Color.white, 0.45f);

            SpriteRenderer gem = NewSprite("Gem", ProceduralSprites.Shard, Color.Lerp(tint, Color.white, 0.3f), 12);
            SpriteRenderer halo = NewSprite("Halo", ProceduralSprites.Glow, new Color(tint.r, tint.g, tint.b, 0.7f), 11);
            SpriteRenderer ring = NewSprite("Ring", ProceduralSprites.Glow, new Color(tint.r, tint.g, tint.b, 0f), 11);

            var lightGo = new GameObject("Flash");
            lightGo.transform.SetParent(transform, false);
            Light2D flash = lightGo.AddComponent<Light2D>();
            flash.lightType = Light2D.LightType.Point;
            flash.pointLightOuterRadius = 6f;
            flash.pointLightInnerRadius = 0.5f;
            flash.color = bright;
            flash.intensity = 1.2f;

            Vector3 start = transform.position;

            // 1) the gem leaps up, spinning faster and growing
            const float rise = 0.42f;
            for (float t = 0f; t < rise; t += Time.unscaledDeltaTime)
            {
                float k = t / rise;
                float e = 1f - (1f - k) * (1f - k);
                transform.position = start + Vector3.up * (1.0f * e);
                float s = Mathf.Lerp(0.55f, 1.0f, e);
                float spin = Mathf.Max(0.12f, Mathf.Abs(Mathf.Cos(t * 38f)));
                gem.transform.localScale = new Vector3(s * spin, s, 1f);
                halo.transform.localScale = Vector3.one * Mathf.Lerp(1.7f, 3.2f, e);
                flash.intensity = Mathf.Lerp(1.2f, 3f, e);
                yield return null;
            }

            // 2) it bursts: sparks, a ring and a flash
            gem.enabled = false;
            int count = reduced ? 8 : 26;
            var sparks = new List<Spark>();
            for (int i = 0; i < count; i++)
            {
                float angle = (i / (float)count) * Mathf.PI * 2f + Random.Range(-0.15f, 0.15f);
                float speed = Random.Range(2.2f, 5.2f);
                SpriteRenderer sr = NewSprite("Spark", ProceduralSprites.Dot, Color.Lerp(bright, Color.white, Random.value * 0.5f), 12);
                float size = Random.Range(0.07f, 0.17f);
                sr.transform.localScale = Vector3.one * size;
                sparks.Add(new Spark { T = sr.transform, R = sr, Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed, Life = Random.Range(0.55f, 0.95f) });
            }

            const float burst = 0.95f;
            for (float t = 0f; t < burst; t += Time.unscaledDeltaTime)
            {
                float k = t / burst;
                ring.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 6.5f, 1f - (1f - k) * (1f - k));
                ring.color = new Color(tint.r, tint.g, tint.b, 0.85f * (1f - k));
                halo.color = new Color(tint.r, tint.g, tint.b, 0.7f * (1f - k));
                flash.intensity = Mathf.Lerp(4f, 0f, Mathf.Sqrt(k));
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < sparks.Count; i++)
                {
                    Spark s = sparks[i];
                    float life = Mathf.Clamp01(1f - t / s.Life);
                    s.Velocity *= Mathf.Pow(0.06f, dt);   // drag: they fly out fast and drift to a stop
                    s.Velocity += Vector2.down * (1.2f * dt);
                    s.T.position += (Vector3)(s.Velocity * dt);
                    s.R.color = new Color(s.R.color.r, s.R.color.g, s.R.color.b, life);
                    sparks[i] = s;
                }
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
