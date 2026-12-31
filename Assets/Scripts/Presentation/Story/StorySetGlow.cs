using System;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Wordless set readability visuals: floor inlay, chevrons, dais, altar, member notches and doorway pips all dim until the
    /// matching member is solved, and the whole set glows (pulses) once every member is solved. Built by FacilitySetVisuals.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StorySetGlow : MonoBehaviour, IStoryReactive
    {
        public enum Kind { Inlay, Chevron, Notch, Dais, Altar, Doorway }

        [Serializable]
        public sealed class Item
        {
            public SpriteRenderer renderer;
            public Kind kind;
            /// <summary>Member index (0-based) this item belongs to, or -1 when it follows the whole set.</summary>
            public int member = -1;
            /// <summary>Doorway items only: the order of the pip (lit when solved count is above it).</summary>
            public int pipIndex = -1;
        }

        public StorySet set;
        public Item[] items = new Item[0];
        public Light2D aura;

        private bool _complete;
        private bool[] _solved = new bool[0];
        private int _solvedCount;

        public void Refresh(StoryWorld world, bool animate)
        {
            if (set == null || set.members == null) return;
            _solved = new bool[set.members.Length];
            _solvedCount = 0;
            for (int i = 0; i < set.members.Length; i++)
            {
                _solved[i] = set.members[i] != null && world.Progress.IsStorySolved(set.members[i].panelId);
                if (_solved[i]) _solvedCount++;
            }
            _complete = _solved.Length > 0 && _solvedCount == _solved.Length;
            Apply(1f);
        }

        private void Update()
        {
            if (!_complete) return;
            Apply(0.8f + 0.2f * Mathf.Sin(Time.time * 2.4f));
        }

        private void Apply(float pulse)
        {
            Color tint = set.litColor;
            if (aura != null)
            {
                aura.enabled = _complete;
                aura.color = tint;
                aura.intensity = 0.9f * pulse;
            }
            if (items == null) return;
            foreach (Item it in items)
            {
                if (it == null || it.renderer == null) continue;
                bool memberSolved = it.member >= 0 && it.member < _solved.Length && _solved[it.member];
                Color c;
                switch (it.kind)
                {
                    case Kind.Inlay:
                    case Kind.Chevron:
                        c = _complete ? Scale(tint, 1.15f * pulse, 1f)
                            : memberSolved ? Scale(tint, 0.75f, 0.85f) : Scale(tint, 0.22f, 0.55f);
                        break;
                    case Kind.Notch:
                        c = memberSolved ? Scale(tint, _complete ? pulse : 1f, 1f) : Scale(tint, 0.3f, 1f);
                        break;
                    case Kind.Dais:
                        c = Scale(tint, _complete ? 0.8f * pulse : 0.28f, _complete ? 0.55f : 0.22f);
                        break;
                    case Kind.Altar:
                        c = _complete ? Scale(tint, pulse, 1f) : Scale(tint, 0.35f, 1f);
                        break;
                    default: // Doorway pip
                        c = it.pipIndex >= 0 && it.pipIndex < _solvedCount ? tint : StorySet.PipOffColor;
                        break;
                }
                it.renderer.color = c;
            }
        }

        private static Color Scale(Color tint, float brightness, float alpha)
        {
            return new Color(Mathf.Clamp01(tint.r * brightness), Mathf.Clamp01(tint.g * brightness), Mathf.Clamp01(tint.b * brightness), alpha);
        }
    }
}
