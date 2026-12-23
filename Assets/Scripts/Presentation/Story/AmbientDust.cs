using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A handful of dust motes drifting around the camera view. Motes are world-anchored (wrapped around the camera),
    /// lit by the scene lights so they glow in lit areas. Purely visual; no allocations after Awake.
    /// </summary>
    public sealed class AmbientDust : MonoBehaviour
    {
        public int count = 36;
        public float margin = 1.5f;
        public int sortingOrder = 9;

        private Camera _cam;
        private Transform[] _motes;
        private Vector2[] _seed;   // base position (0..1 in the wrap box)
        private Vector2[] _vel;    // drift (box units per second)
        private float[] _phase;

        private void Start()
        {
            _cam = Camera.main;
            const int n = 16;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt(Mathf.Pow((x + 0.5f) / n * 2f - 1f, 2f) + Mathf.Pow((y + 0.5f) / n * 2f - 1f, 2f));
                    float a = Mathf.Clamp01(1f - d);
                    px[y * n + x] = new Color32(255, 250, 235, (byte)(a * a * 255f));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);

            var rng = new System.Random(1234);
            _motes = new Transform[count];
            _seed = new Vector2[count];
            _vel = new Vector2[count];
            _phase = new float[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Mote");
                go.transform.SetParent(transform, false);
                float s = 0.05f + (float)rng.NextDouble() * 0.08f;
                go.transform.localScale = new Vector3(s, s, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = sortingOrder;
                sr.color = new Color(1f, 1f, 1f, 0.25f + (float)rng.NextDouble() * 0.35f);
                _motes[i] = go.transform;
                _seed[i] = new Vector2((float)rng.NextDouble(), (float)rng.NextDouble());
                _vel[i] = new Vector2(((float)rng.NextDouble() - 0.5f) * 0.01f, 0.004f + (float)rng.NextDouble() * 0.008f);
                _phase[i] = (float)rng.NextDouble() * 6.28f;
            }
        }

        private void LateUpdate()
        {
            if (_cam == null || _motes == null) return;
            Vector3 c = _cam.transform.position;
            float h = _cam.orthographicSize * 2f + margin * 2f;
            float w = h * _cam.aspect;
            float t = Time.time;
            for (int i = 0; i < _motes.Length; i++)
            {
                float u = Frac(_seed[i].x + _vel[i].x * t);
                float v = Frac(_seed[i].y + _vel[i].y * t);
                float wobble = Mathf.Sin(t * 0.6f + _phase[i]) * 0.25f;
                _motes[i].position = new Vector3(c.x + (u - 0.5f) * w + wobble, c.y + (v - 0.5f) * h + wobble * 0.6f, 0f);
            }
        }

        private static float Frac(float x) { return x - Mathf.Floor(x); }
    }
}
