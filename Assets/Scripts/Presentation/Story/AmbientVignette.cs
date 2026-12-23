using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Soft dark-corner vignette for the overworld. Lives as a child of the camera, builds its own radial texture
    /// at startup (no asset needed) and rescales itself to the camera view. Purely visual, no per-frame allocations.
    /// </summary>
    public sealed class AmbientVignette : MonoBehaviour
    {
        [Range(0f, 1f)] public float strength = 0.5f;
        public int sortingOrder = 60;

        private Camera _cam;
        private float _lastSize = -1f, _lastAspect = -1f;

        private void Awake()
        {
            _cam = GetComponentInParent<Camera>();

            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f;
                    float dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy);          // slightly wider than tall
                    float t = Mathf.Clamp01((d - 0.55f) / 0.7f);
                    t = t * t * (3f - 2f * t);
                    pixels[y * n + x] = new Color32(3, 5, 10, (byte)(t * strength * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            var sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            sr.sortingOrder = sortingOrder;
            transform.localPosition = new Vector3(0f, 0f, 5f);
            transform.localRotation = Quaternion.identity;
            Fit();
        }

        private void LateUpdate()
        {
            if (_cam != null && (!Mathf.Approximately(_cam.orthographicSize, _lastSize) || !Mathf.Approximately(_cam.aspect, _lastAspect))) Fit();
        }

        private void Fit()
        {
            if (_cam == null) return;
            _lastSize = _cam.orthographicSize;
            _lastAspect = _cam.aspect;
            float h = _lastSize * 2f * 1.04f;
            transform.localScale = new Vector3(h * _lastAspect, h, 1f);
        }
    }
}
