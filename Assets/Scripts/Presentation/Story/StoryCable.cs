using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A power conduit: a line of segments that lights up (in order, like a pulse travelling) once its source panel is solved.
    /// When multiple cables share the same source (e.g. Panel -> Gate and Gate -> NextPanel), downstream cables automatically wait
    /// for upstream segments to arrive so the pulse travels continuously in physical order.
    /// </summary>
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

        public bool HasSegments
        {
            get { return segments != null && segments.Length > 0 && segments[0] != null && segments[segments.Length - 1] != null; }
        }

        public Vector2 StartPoint
        {
            get { return HasSegments ? (Vector2)segments[0].transform.position : (Vector2)transform.position; }
        }

        public Vector2 EndPoint
        {
            get { return HasSegments ? (Vector2)segments[segments.Length - 1].transform.position : (Vector2)transform.position; }
        }

        private float PerSegmentSeconds
        {
            get { return Mathf.Clamp(0.85f / Mathf.Max(1, segments.Length), 0.014f, 0.032f); }
        }

        public float SweepDuration
        {
            get { return segments != null ? segments.Length * PerSegmentSeconds : 0f; }
        }

        public bool ShouldBeLit(StoryWorld world)
        {
            return source != null && world.Progress.IsStorySolved(source.panelId)
                && (onlyWhenExit < 0 || world.Progress.GetStoryChoice(source.panelId) == onlyWhenExit);
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            bool lit = ShouldBeLit(world);
            bool changed = lit != IsLit;
            IsLit = lit;
            StopAllCoroutines();
            if (lit && changed && animate && isActiveAndEnabled)
            {
                float delay = ComputeUpstreamDelay(world);
                StartCoroutine(Sweep(delay));
            }
            else
            {
                SetAll(lit);
            }
        }

        /// <summary>
        /// Finds any upstream cables driven by the same source panel whose end connects into this cable's start,
        /// delaying this sweep until the upstream pulse arrives at the junction / laser gate.
        /// </summary>
        private float ComputeUpstreamDelay(StoryWorld world)
        {
            if (source == null || !HasSegments || transform.parent == null) return 0f;

            var siblings = new List<StoryCable>();
            foreach (StoryCable c in transform.parent.GetComponentsInChildren<StoryCable>(false))
            {
                if (c != null && c.source == source && c.HasSegments && c.ShouldBeLit(world))
                    siblings.Add(c);
            }
            if (siblings.Count <= 1) return 0f;

            Vector2 origin = source.Position;
            var delayOf = new Dictionary<StoryCable, float>(siblings.Count);
            foreach (StoryCable c in siblings) delayOf[c] = 0f;

            // Relax directed chain edges (upstream end near downstream start, and upstream starts closer to source panel).
            int maxPasses = Mathf.Min(8, siblings.Count);
            for (int pass = 0; pass < maxPasses; pass++)
            {
                bool updated = false;
                foreach (StoryCable up in siblings)
                {
                    float upStartDist = Vector2.Distance(origin, up.StartPoint);
                    float upFinish = delayOf[up] + up.SweepDuration;
                    foreach (StoryCable down in siblings)
                    {
                        if (up == down) continue;
                        float junctionDist = Vector2.Distance(up.EndPoint, down.StartPoint);
                        if (junctionDist > 2.2f) continue;
                        float downStartDist = Vector2.Distance(origin, down.StartPoint);
                        if (upStartDist + 0.25f >= downStartDist) continue;
                        if (upFinish > delayOf[down] + 0.001f)
                        {
                            delayOf[down] = upFinish;
                            updated = true;
                        }
                    }
                }
                if (!updated) break;
            }

            float result;
            return delayOf.TryGetValue(this, out result) ? result : 0f;
        }

        private void SetAll(bool lit)
        {
            foreach (SpriteRenderer s in segments) if (s != null) s.color = lit ? OnColor : OffColor;
            if (endLight != null) endLight.enabled = lit;
        }

        private IEnumerator Sweep(float delay)
        {
            SetAll(false);
            if (delay > 0f) yield return new WaitForSeconds(delay);
            float per = PerSegmentSeconds;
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
