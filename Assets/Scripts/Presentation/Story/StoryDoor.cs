using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>"Branch panel X must currently be routed to exit N." Used to make a door open for one choice and close for the others.</summary>
    [System.Serializable]
    public struct StoryChoice
    {
        public StoryPanel panel;
        [Tooltip("0-based exit, counted top-to-bottom then left-to-right across the board's X marks.")]
        public int exit;
    }

    /// <summary>
    /// A door that is open while every panel in <see cref="requires"/> is solved, every set in <see cref="requiresSets"/> is complete,
    /// and every Branch panel in <see cref="requiresChoices"/> is routed to the stated exit. When a choice changes the door closes again.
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

        public bool IsOpen { get; private set; }

        public void Refresh(StoryWorld world, bool animate)
        {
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
            if (indicator != null) indicator.color = open ? new Color(0.3f, 1f, 0.5f) : new Color(1f, 0.25f, 0.2f);

            StopAllCoroutines();
            if (animate && isActiveAndEnabled) StartCoroutine(MoveRoutine(open));
            else SetOpenImmediate(open);
        }

        private void SetOpenImmediate(bool open)
        {
            if (blocker != null) blocker.enabled = !open;
            if (slab != null)
            {
                slab.transform.localScale = open ? new Vector3(1f, 0.12f, 1f) : Vector3.one;
                Color c = slab.color;
                slab.color = new Color(c.r, c.g, c.b, open ? 0.35f : 1f);
            }
        }

        private IEnumerator MoveRoutine(bool open)
        {
            const float seconds = 0.7f;
            if (open) { SoundPlayer.PlayThunk(); SoundPlayer.PlayWhoosh(); }
            else SoundPlayer.PlayClunk();
            // Closing blocks the way straight away; opening only frees it once the slab has lifted.
            if (!open && blocker != null) blocker.enabled = true;
            float from = open ? 1f : 0.12f;
            float to = open ? 0.12f : 1f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = Mathf.SmoothStep(0f, 1f, t / seconds);
                if (slab != null)
                {
                    slab.transform.localScale = new Vector3(1f, Mathf.Lerp(from, to, f), 1f);
                    Color c = slab.color;
                    slab.color = new Color(c.r, c.g, c.b, Mathf.Lerp(open ? 1f : 0.35f, open ? 0.35f : 1f, f));
                }
                yield return null;
            }
            SetOpenImmediate(open);
        }
    }
}
