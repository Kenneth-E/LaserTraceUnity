using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The wordless collection row at the top-left of the screen: one gem slot per shard in the facility, in wing colours, empty
    /// outlines until found. It fades in when you pick something up: the shard you just collected flies from where you stood
    /// into its slot, which pops and chimes. It never shows a number.
    /// </summary>
    public sealed class ShardHud : MonoBehaviour
    {
        private const float SlotSize = 30f;
        private const float Spacing = 36f;

        private StoryWorld _world;
        private RectTransform _root;
        private CanvasGroup _group;
        private readonly Dictionary<string, Image> _slots = new Dictionary<string, Image>();
        private readonly List<StoryShard> _order = new List<StoryShard>();
        private float _visibleUntil;

        /// <summary>Builds the row on the scene's canvas. Returns null when there is nothing to collect or no canvas.</summary>
        public static ShardHud Create(StoryWorld world)
        {
            if (world.Shards.Count == 0) return null;
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null) return null;

            var go = new GameObject("ShardHud", typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(canvas.transform, false);
            ShardHud hud = go.AddComponent<ShardHud>();
            hud.Init(world);
            return hud;
        }

        private void Init(StoryWorld world)
        {
            _world = world;
            _root = (RectTransform)transform;
            _root.anchorMin = _root.anchorMax = new Vector2(0f, 1f);
            _root.pivot = new Vector2(0f, 1f);
            _root.anchoredPosition = new Vector2(36f, -30f);
            _group = gameObject.AddComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            Rebuild();
        }

        /// <summary>Re-creates the slots from the current save (after a reset, or on start).</summary>
        public void Rebuild()
        {
            StopAllCoroutines();   // a flying gem or a popping slot must not outlive the slots it belongs to
            UiFactory.DestroyChildren(_root);
            _slots.Clear();
            _order.Clear();
            _order.AddRange(_world.Shards);
            // Group by wing colour, then by id, so each wing's gems sit together.
            _order.Sort((a, b) =>
            {
                int byColour = string.CompareOrdinal(ColorUtility.ToHtmlStringRGB(a.Tint), ColorUtility.ToHtmlStringRGB(b.Tint));
                return byColour != 0 ? byColour : string.CompareOrdinal(a.shardId, b.shardId);
            });

            for (int i = 0; i < _order.Count; i++)
            {
                StoryShard shard = _order[i];
                RectTransform rt = UiFactory.Place(UiFactory.Create("Slot_" + shard.shardId, _root), new Vector2(0f, 1f),
                    new Vector2(SlotSize / 2f + i * Spacing, -SlotSize / 2f), new Vector2(SlotSize, SlotSize));
                Image image = UiFactory.AddImage(rt, Color.white);
                _slots[shard.shardId] = image;
                Style(shard, image, _world.Progress.HasFoundShard(shard.shardId));
            }
        }

        private static void Style(StoryShard shard, Image image, bool found)
        {
            image.sprite = found ? ProceduralSprites.Shard : ProceduralSprites.ShardOutline;
            Color c = shard.Tint;
            image.color = found ? Color.Lerp(c, Color.white, 0.25f) : new Color(c.r, c.g, c.b, 0.3f);
        }

        /// <summary>The player just picked up <paramref name="shard"/> while standing at <paramref name="worldPosition"/>.</summary>
        public void OnCollected(StoryShard shard, Vector3 worldPosition)
        {
            _visibleUntil = Time.unscaledTime + 4.5f;
            StartCoroutine(FlyToSlot(shard, worldPosition));
        }

        private IEnumerator FlyToSlot(StoryShard shard, Vector3 worldPosition)
        {
            Image slot;
            if (!_slots.TryGetValue(shard.shardId, out slot)) yield break;

            // Where the gem starts: the shard's place on screen, converted into the HUD's own space.
            Camera cam = Camera.main;
            Vector2 start = _root.InverseTransformPoint(slot.rectTransform.position);
            if (cam != null)
            {
                Vector2 screen = cam.WorldToScreenPoint(worldPosition);
                Vector2 local;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, screen, null, out local)) start = local;
            }
            Vector2 end = _root.InverseTransformPoint(slot.rectTransform.position);

            RectTransform flyer = UiFactory.Place(UiFactory.Create("Flyer", _root), new Vector2(0f, 1f), start, new Vector2(70f, 70f));
            flyer.anchoredPosition = start;
            Image flyImage = UiFactory.AddImage(flyer, Color.Lerp(shard.Tint, Color.white, 0.3f), ProceduralSprites.Shard);
            RectTransform glow = UiFactory.Place(UiFactory.Create("Glow", flyer), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 150f));
            UiFactory.AddImage(glow, new Color(shard.Tint.r, shard.Tint.g, shard.Tint.b, 0.55f), ProceduralSprites.Glow);
            glow.SetAsFirstSibling();

            // The anchor of the root is its top-left, so InverseTransformPoint values are relative to its pivot; flyer shares that space.
            Vector2 control = new Vector2((start.x + end.x) / 2f, Mathf.Max(start.y, end.y) + 160f);
            const float seconds = 0.8f;
            yield return null;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = t / seconds;
                float e = k * k * (3f - 2f * k);
                Vector2 a = Vector2.Lerp(start, control, e);
                Vector2 b = Vector2.Lerp(control, end, e);
                flyer.anchoredPosition = Vector2.Lerp(a, b, e);
                flyer.localScale = Vector3.one * Mathf.Lerp(1.5f, 0.45f, e);
                flyer.localEulerAngles = new Vector3(0f, 0f, 360f * e);
                yield return null;
            }
            Destroy(flyer.gameObject);
            if (slot == null) yield break;

            // Land: the slot fills in with a pop and a chime.
            Style(shard, slot, true);
            SoundPlayer.PlayShardSlot(_world.Progress.FoundShardCount);
            _visibleUntil = Time.unscaledTime + 3.2f;
            const float pop = 0.35f;
            for (float t = 0f; t < pop; t += Time.unscaledDeltaTime)
            {
                if (slot == null) yield break;
                float k = t / pop;
                slot.rectTransform.localScale = Vector3.one * (1f + 1.1f * (1f - k) * (1f - k) * Mathf.Cos(k * Mathf.PI * 0.5f));
                yield return null;
            }
            if (slot != null) slot.rectTransform.localScale = Vector3.one;
        }

        private void Update()
        {
            if (_group == null) return;
            bool show = Time.unscaledTime < _visibleUntil;
            _group.alpha = Mathf.MoveTowards(_group.alpha, show ? 1f : 0f, Time.unscaledDeltaTime * (show ? 4f : 1.2f));
        }
    }
}
