using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>"Branch panel X must currently be routed to exit N." Used to make a gate open for one choice and close for the others.</summary>
    [System.Serializable]
    public struct StoryChoice
    {
        public StoryPanel panel;
        [Tooltip("0-based exit, counted top-to-bottom then left-to-right across the board's X marks.")]
        public int exit;
    }

    /// <summary>
    /// A laser barrier gate that deactivates (opens) while every panel in <see cref="requires"/> is solved, every set in
    /// <see cref="requiresSets"/> is complete, and every Branch panel in <see cref="requiresChoices"/> is routed to the stated exit.
    /// When a choice changes, the laser barrier reactivates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StoryDoor : MonoBehaviour, IStoryReactive
    {
        public StoryPanel[] requires = new StoryPanel[0];
        public StorySet[] requiresSets = new StorySet[0];
        public StoryChoice[] requiresChoices = new StoryChoice[0];

        [Header("Visuals (set up by the facility builder)")]
        [SerializeField] private SpriteRenderer slab;
        [SerializeField] private Collider2D blocker;
        [SerializeField] private Light2D indicator;

        private static readonly Color HaloColor = new Color(1.00f, 0.14f, 0.22f, 0.42f);
        private static readonly Color CoreColor = new Color(1.00f, 0.28f, 0.26f, 0.94f);
        private static readonly Color HotColor = new Color(1.00f, 0.92f, 0.92f, 1.00f);

        private SpriteRenderer _coreSr;
        private SpriteRenderer _hotSr;
        private Vector2 _fullSpan;
        private bool _horizontal;
        private bool _visualsReady;
        private bool _animating;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            EnsureLaserVisuals();
        }

        private void EnsureLaserVisuals()
        {
            if (_visualsReady || slab == null) return;
            _visualsReady = true;

            _fullSpan = slab.drawMode == SpriteDrawMode.Simple ? (Vector2)slab.transform.localScale : slab.size;
            if (_fullSpan.sqrMagnitude < 0.01f) _fullSpan = new Vector2(3f, 0.6f);
            _horizontal = _fullSpan.x >= _fullSpan.y;
            float length = _horizontal ? _fullSpan.x : _fullSpan.y;

            // Convert the base slab into the soft outer laser halo (keeping BoxCollider2D on slab intact).
            slab.drawMode = SpriteDrawMode.Simple;
            slab.sprite = ProceduralSprites.Square;
            slab.transform.localScale = Vector3.one;
            Vector2 haloScale = _horizontal ? new Vector2(length, 0.48f) : new Vector2(0.48f, length);
            slab.transform.localScale = new Vector3(haloScale.x / slab.sprite.bounds.size.x, haloScale.y / slab.sprite.bounds.size.y, 1f);
            slab.color = HaloColor;
            slab.sortingOrder = 7;

            if (blocker is BoxCollider2D box)
            {
                // Ensure the collider still spans the full doorway even after rescaling slab's transform.
                Vector3 ls = slab.transform.localScale;
                box.size = new Vector2(_fullSpan.x / Mathf.Max(0.01f, ls.x), _fullSpan.y / Mathf.Max(0.01f, ls.y));
            }

            _coreSr = MakeBeamLayer("LaserCore", 8);
            _hotSr = MakeBeamLayer("LaserHot", 9);
            ApplyBeamThickness(1f, 1f);
        }

        private SpriteRenderer MakeBeamLayer(string childName, int order)
        {
            Transform existing = transform.Find(childName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(childName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr == null) sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.sortingOrder = order;
            return sr;
        }

        private void ApplyBeamThickness(float thicknessFactor, float alphaFactor, bool flashWhite = false)
        {
            if (slab == null || slab.sprite == null) return;
            float length = _horizontal ? _fullSpan.x : _fullSpan.y;
            float unit = Mathf.Max(0.001f, slab.sprite.bounds.size.x);

            SetLayer(slab, length, 0.48f * thicknessFactor, unit, flashWhite ? Color.white : HaloColor, alphaFactor);
            if (_coreSr != null) SetLayer(_coreSr, length, 0.19f * thicknessFactor, unit, flashWhite ? Color.white : CoreColor, alphaFactor);
            if (_hotSr != null) SetLayer(_hotSr, length, 0.065f * thicknessFactor, unit, HotColor, alphaFactor);

            if (blocker is BoxCollider2D box && slab.transform.localScale.x > 0.001f && slab.transform.localScale.y > 0.001f)
            {
                Vector3 ls = slab.transform.localScale;
                box.size = new Vector2(_fullSpan.x / ls.x, _fullSpan.y / ls.y);
            }
        }

        private void SetLayer(SpriteRenderer sr, float length, float thick, float spriteUnit, Color baseColor, float alpha)
        {
            sr.enabled = alpha > 0.005f && thick > 0.002f;
            if (!sr.enabled) return;
            float t = Mathf.Max(0.01f, thick);
            Vector2 worldSize = _horizontal ? new Vector2(length, t) : new Vector2(t, length);
            sr.transform.localScale = new Vector3(worldSize.x / spriteUnit, worldSize.y / spriteUnit, 1f);
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * alpha);
        }

        private void Update()
        {
            if (IsOpen || _animating || !_visualsReady) return;
            // Subtle high-frequency laser hum shimmer while the barrier is active.
            float hum = 0.90f + 0.10f * Mathf.Sin(Time.time * 22f + transform.position.x * 2.3f + transform.position.y * 1.7f);
            ApplyBeamThickness(hum, 0.92f + 0.08f * hum);
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            EnsureLaserVisuals();

            bool open = true;
            if (requires != null)
                foreach (StoryPanel panel in requires)
                    if (panel != null && !world.Progress.IsStorySolved(panel.panelId)) open = false;
            if (requiresSets != null)
                foreach (StorySet s in requiresSets)
                    if (s != null && !s.IsComplete(world.Progress)) open = false;
            if (requiresChoices != null)
                foreach (StoryChoice choice in requiresChoices)
                    if (choice.panel != null && world.Progress.GetStoryChoice(choice.panel.panelId) != choice.exit) open = false;

            if (open == IsOpen && (blocker == null || blocker.enabled != open)) return;
            IsOpen = open;
            UpdateIndicator(open);

            StopAllCoroutines();
            _animating = false;
            if (animate && isActiveAndEnabled) StartCoroutine(SwitchRoutine(open));
            else SetOpenImmediate(open);
        }

        private void UpdateIndicator(bool open)
        {
            if (indicator == null) return;
            indicator.color = open ? new Color(0.25f, 0.95f, 0.72f) : new Color(1f, 0.18f, 0.22f);
            indicator.intensity = open ? 0.35f : 1.55f;
        }

        private void SetOpenImmediate(bool open)
        {
            if (blocker != null) blocker.enabled = !open;
            if (_visualsReady)
            {
                ApplyBeamThickness(open ? 0f : 1f, open ? 0f : 1f);
            }
            else if (slab != null)
            {
                slab.enabled = !open;
            }
        }

        private IEnumerator SwitchRoutine(bool open)
        {
            _animating = true;
            const float seconds = 0.16f;
            if (open)
            {
                // Deactivating the laser wall: free the collider right away and snap the beam thin with a brief white-hot flash.
                if (blocker != null) blocker.enabled = false;
                SoundPlayer.PlayTick(false);
                for (float t = 0f; t < seconds; t += Time.deltaTime)
                {
                    float f = t / seconds;
                    bool flash = f < 0.22f;
                    ApplyBeamThickness(Mathf.Lerp(1.25f, 0.02f, f), 1f - f * f, flash);
                    yield return null;
                }
            }
            else
            {
                // Reactivating the laser wall: block immediately and ignite from a razor filament to full barrier.
                if (blocker != null) blocker.enabled = true;
                SoundPlayer.PlayTick(true);
                for (float t = 0f; t < seconds; t += Time.deltaTime)
                {
                    float f = t / seconds;
                    ApplyBeamThickness(Mathf.Lerp(0.05f, 1.1f, Mathf.SmoothStep(0f, 1f, f)), Mathf.Clamp01(f * 1.6f), f < 0.25f);
                    yield return null;
                }
            }
            _animating = false;
            SetOpenImmediate(open);
        }
    }
}
