using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A shortcut gate: a glowing archway that links two far-apart places (the far end of a wing and the spot near its
    /// entrance). It stays shut until every shard of its wing has been collected, then opens (a big chord, a ring of light)
    /// and works in both directions: step into either gate and a flash of light carries you to the other. The shards it needs are
    /// drawn above it as little gems, so you can see what is missing without a word of text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StoryShortcut : MonoBehaviour, IStoryReactive
    {
        [Tooltip("The gate at the other end.")]
        public StoryShortcut partner;
        [Tooltip("Ids of the shards that must all be found before the gate opens.")]
        public string[] requiredShardIds = new string[0];
        [Tooltip("Where you step out, relative to this gate (so you do not land inside the arch).")]
        public Vector2 exitOffset = new Vector2(0f, -1.4f);

        public Color Tint { get; private set; }
        public bool IsOpen { get; private set; }
        public Vector2 Position { get { return transform.position; } }
        public Vector2 ExitPoint { get { return (Vector2)transform.position + exitOffset; } }

        private SpriteRenderer _curtain;
        private SpriteRenderer[] _bars;
        private SpriteRenderer[] _gems;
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
            StoryRoom room = StoryRooms.At(transform.position);
            Tint = room != null ? room.Tint : Theme.Cyan;
            Color steel = new Color(0.16f, 0.19f, 0.26f, 1f);

            MakeBar("PostL", new Vector2(-0.66f, 0f), new Vector2(0.2f, 1.35f), steel, 7);
            MakeBar("PostR", new Vector2(0.66f, 0f), new Vector2(0.2f, 1.35f), steel, 7);
            MakeBar("Lintel", new Vector2(0f, 0.7f), new Vector2(1.56f, 0.2f), steel, 7);
            MakeBar("LampL", new Vector2(-0.66f, 0.7f), new Vector2(0.12f, 0.12f), Tint, 8);
            MakeBar("LampR", new Vector2(0.66f, 0.7f), new Vector2(0.12f, 0.12f), Tint, 8);

            var curtain = new GameObject("Curtain");
            curtain.transform.SetParent(transform, false);
            curtain.transform.localScale = new Vector3(1.0f, 1.0f, 1f);
            _curtain = curtain.AddComponent<SpriteRenderer>();
            _curtain.sprite = ProceduralSprites.Glow;
            _curtain.sortingOrder = 6;

            // Closed: three bars across the opening.
            _bars = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
                _bars[i] = MakeBar("Bar" + i, new Vector2(0f, -0.4f + i * 0.4f), new Vector2(1.12f, 0.06f), new Color(1f, 0.35f, 0.3f, 0.9f), 8);

            // The wing's shards, as gems above the arch.
            _gems = new SpriteRenderer[requiredShardIds.Length];
            float width = (requiredShardIds.Length - 1) * 0.36f;
            for (int i = 0; i < _gems.Length; i++)
            {
                var gem = new GameObject("Gem" + i);
                gem.transform.SetParent(transform, false);
                gem.transform.localPosition = new Vector3(-width / 2f + i * 0.36f, 1.15f, 0f);
                gem.transform.localScale = Vector3.one * 0.26f;
                _gems[i] = gem.AddComponent<SpriteRenderer>();
                _gems[i].sprite = ProceduralSprites.ShardOutline;
                _gems[i].sortingOrder = 9;
            }

            var lightGo = new GameObject("Glow");
            lightGo.transform.SetParent(transform, false);
            _light = lightGo.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.pointLightOuterRadius = 4f;
            _light.pointLightInnerRadius = 0.3f;
            _light.color = Tint;
            _light.intensity = 0.2f;
        }

        private SpriteRenderer MakeBar(string name, Vector2 center, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(center.x, center.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            Build();
            bool open = true;
            for (int i = 0; i < requiredShardIds.Length; i++)
            {
                bool found = world.Progress.HasFoundShard(requiredShardIds[i]);
                if (!found) open = false;
                StoryShard shard = FindShard(world, requiredShardIds[i]);
                Color gem = shard != null ? shard.Tint : Tint;
                _gems[i].sprite = found ? ProceduralSprites.Shard : ProceduralSprites.ShardOutline;
                _gems[i].color = found ? Color.Lerp(gem, Color.white, 0.3f) : new Color(gem.r, gem.g, gem.b, 0.5f);
            }

            bool opened = open && !IsOpen;
            IsOpen = open;
            foreach (SpriteRenderer bar in _bars) bar.enabled = !open;
            _light.intensity = open ? 1.1f : 0.2f;
            if (opened && animate && isActiveAndEnabled)
            {
                SoundPlayer.PlayWingComplete();
                ShardBurst.Ring(transform.position, Tint, 4.5f);
            }
        }

        private static StoryShard FindShard(StoryWorld world, string id)
        {
            foreach (StoryShard s in world.Shards) if (s.shardId == id) return s;
            return null;
        }

        private void Update()
        {
            if (!_built) return;
            float t = Time.time + transform.position.x;
            if (IsOpen)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(t * 2.6f);
                _curtain.transform.localScale = new Vector3(1.5f, 1.65f, 1f);
                _curtain.color = new Color(Tint.r, Tint.g, Tint.b, 0.45f + 0.25f * pulse);
                _light.intensity = 0.9f + 0.5f * pulse;
            }
            else
            {
                _curtain.transform.localScale = new Vector3(1.2f, 1.3f, 1f);
                _curtain.color = new Color(0.5f, 0.12f, 0.12f, 0.16f);
            }
        }
    }

    /// <summary>A white flash that covers the screen and fades, used to hide the jump through a shortcut gate.</summary>
    public static class ScreenFlash
    {
        /// <summary>Flashes in, calls <paramref name="atPeak"/>, then fades out.</summary>
        public static IEnumerator Run(float fadeIn, float fadeOut, Action atPeak)
        {
            Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            Image image = null;
            if (canvas != null)
            {
                var go = new GameObject("ScreenFlash", typeof(RectTransform));
                go.layer = 5;
                go.transform.SetParent(canvas.transform, false);
                UiFactory.Stretch((RectTransform)go.transform);
                image = UiFactory.AddImage((RectTransform)go.transform, new Color(1f, 1f, 1f, 0f));
                image.raycastTarget = false;
                go.transform.SetAsLastSibling();
            }

            for (float t = 0f; t < fadeIn; t += Time.unscaledDeltaTime)
            {
                if (image != null) image.color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 0.95f, t / fadeIn));
                yield return null;
            }
            if (image != null) image.color = new Color(1f, 1f, 1f, 0.95f);
            if (atPeak != null) atPeak();
            yield return null;
            for (float t = 0f; t < fadeOut; t += Time.unscaledDeltaTime)
            {
                if (image != null) image.color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0.95f, 0f, t / fadeOut));
                yield return null;
            }
            if (image != null) UnityEngine.Object.Destroy(image.gameObject);
        }
    }
}
