using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>A power conduit: a line of segments that lights up (in order, like a pulse travelling) once its source panel is solved.</summary>
    [DisallowMultipleComponent]
    public sealed class StoryCable : MonoBehaviour, IStoryReactive
    {
        public StoryPanel source;
        [Tooltip("For a Branch source panel: only light when it is routed to this exit (0-based). -1 = light whenever the panel is solved.")]
        public int onlyWhenExit = -1;

        [Header("Visuals (set up by the facility builder)")]
        [SerializeField] private SpriteRenderer[] segments = new SpriteRenderer[0];
        [Tooltip("Optional light at the far end, lit with the cable.")]
        [SerializeField] private Light2D endLight;

        public static readonly Color OffColor = new Color(0.13f, 0.15f, 0.20f, 1f);
        public static readonly Color OnColor = new Color(0.35f, 0.95f, 1f, 1f);

        public bool IsLit { get; private set; }

        public void Refresh(StoryWorld world, bool animate)
        {
            bool lit = source != null && world.Progress.IsStorySolved(source.panelId)
                && (onlyWhenExit < 0 || world.Progress.GetStoryChoice(source.panelId) == onlyWhenExit);
            bool changed = lit != IsLit;
            IsLit = lit;
            StopAllCoroutines();
            if (lit && changed && animate && isActiveAndEnabled) StartCoroutine(Sweep());
            else SetAll(lit);
        }

        private void SetAll(bool lit)
        {
            foreach (SpriteRenderer s in segments) if (s != null) s.color = lit ? OnColor : OffColor;
            if (endLight != null) endLight.enabled = lit;
        }

        private IEnumerator Sweep()
        {
            SetAll(false);
            float per = Mathf.Clamp(1.2f / Mathf.Max(1, segments.Length), 0.05f, 0.25f);
            foreach (SpriteRenderer s in segments)
            {
                if (s == null) continue;
                for (float t = 0f; t < per; t += Time.deltaTime)
                {
                    s.color = Color.Lerp(OffColor, Color.white, t / per);
                    yield return null;
                }
                s.color = OnColor;
            }
            if (endLight != null) endLight.enabled = true;
        }
    }
}
