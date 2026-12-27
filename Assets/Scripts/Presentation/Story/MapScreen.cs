using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The facility map (Tab). Shows visited rooms with area name labels, mode-colored panel dots (cyan Predict, orange Route,
    /// violet Branch; green core when solved), shortcut rings, non-secret shard icons, and the player.
    /// </summary>
    public sealed class MapScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private RectTransform content;

        private const float Scale = 20f;

        public bool IsOpen { get { return root != null && root.activeSelf; } }

        private void Awake()
        {
            if (root != null) root.SetActive(false);
        }

        public void Toggle(StoryWorld world)
        {
            if (IsOpen) Close();
            else Open(world);
        }

        public void Close()
        {
            if (root != null) root.SetActive(false);
        }

        public void Open(StoryWorld world)
        {
            if (root == null || content == null) return;
            root.SetActive(true);
            UiFactory.DestroyChildren(content);

            Rect extent = StoryRooms.Extent();
            float scale = Mathf.Min(Scale, 1440f / Mathf.Max(1f, extent.width), 840f / Mathf.Max(1f, extent.height));
            Vector2 center = extent.center;
            var anchor = new Vector2(0.5f, 0.5f);

            var areaBounds = new Dictionary<string, Rect>();
            var areaTints = new Dictionary<string, Color>();

            foreach (StoryRoom room in StoryRooms.All)
            {
                if (!world.Progress.HasVisitedStoryRoom(room.Id)) continue;
                Vector2 p = (room.Bounds.center - center) * scale;
                Color c = room.Tint;
                UiFactory.Panel(content, "Room_" + room.Id, new Color(c.r * 0.48f, c.g * 0.48f, c.b * 0.48f, 0.95f), anchor, p,
                    new Vector2(Mathf.Max(4f, room.Bounds.width * scale - 2f), Mathf.Max(4f, room.Bounds.height * scale - 2f)));

                if (!string.IsNullOrEmpty(room.AreaName))
                {
                    Rect b;
                    if (areaBounds.TryGetValue(room.AreaName, out b))
                    {
                        b = Rect.MinMaxRect(
                            Mathf.Min(b.xMin, room.Bounds.xMin),
                            Mathf.Min(b.yMin, room.Bounds.yMin),
                            Mathf.Max(b.xMax, room.Bounds.xMax),
                            Mathf.Max(b.yMax, room.Bounds.yMax));
                        areaBounds[room.AreaName] = b;
                    }
                    else
                    {
                        areaBounds[room.AreaName] = room.Bounds;
                        areaTints[room.AreaName] = room.Tint;
                    }
                }
            }

            foreach (StoryPanel panel in world.Panels)
            {
                StoryRoom room = StoryRooms.At(panel.Position);
                if (room == null || !world.Progress.HasVisitedStoryRoom(room.Id)) continue;
                Vector2 pos = (panel.Position - center) * scale;
                Color mode = panel.ModeColor;
                if (panel.IsSolved)
                {
                    UiFactory.Panel(content, "DotTrim_" + panel.panelId, mode, anchor, pos, new Vector2(13f, 13f));
                    UiFactory.Panel(content, "Dot_" + panel.panelId, StoryPanel.SolvedColor, anchor, pos, new Vector2(8f, 8f));
                }
                else
                {
                    Color dot = panel.IsPowered ? mode : new Color(mode.r * 0.42f, mode.g * 0.42f, mode.b * 0.42f, 0.85f);
                    UiFactory.Panel(content, "Dot_" + panel.panelId, dot, anchor, pos, new Vector2(11f, 11f));
                }
            }

            foreach (StoryShortcut gate in world.Shortcuts)
            {
                StoryRoom gateRoom = StoryRooms.At(gate.Position);
                if (gateRoom == null || !world.Progress.HasVisitedStoryRoom(gateRoom.Id)) continue;
                RectTransform ring = UiFactory.Place(UiFactory.Create("Gate", content), anchor, (gate.Position - center) * scale, new Vector2(16f, 16f));
                UiFactory.AddImage(ring, gate.IsOpen ? Color.white : new Color(gate.Tint.r, gate.Tint.g, gate.Tint.b, 0.55f),
                    gate.IsOpen ? ProceduralSprites.Dot : ProceduralSprites.DotHollow);
            }

            foreach (StoryShard shard in world.Shards)
            {
                if (!shard.showOnMap) continue;
                StoryRoom shardRoom = StoryRooms.At(shard.Position);
                if (shardRoom == null || !world.Progress.HasVisitedStoryRoom(shardRoom.Id)) continue;
                bool found = world.Progress.HasFoundShard(shard.shardId);
                RectTransform gem = UiFactory.Place(UiFactory.Create("Shard_" + shard.shardId, content), anchor, (shard.Position - center) * scale, new Vector2(15f, 15f));
                UiFactory.AddImage(gem,
                    found ? Color.Lerp(shard.Tint, Color.white, 0.3f) : new Color(shard.Tint.r, shard.Tint.g, shard.Tint.b, 0.55f),
                    found ? ProceduralSprites.Shard : ProceduralSprites.ShardOutline);
            }

            UiFactory.Panel(content, "You", Theme.Yellow, anchor, (world.Player.Position - center) * scale, new Vector2(15f, 15f));

            // Area labels drawn on top with a subtle dark shadow so every discovered wing is legible at a glance.
            Font labelFont = UiFactory.FallbackFont();
            foreach (KeyValuePair<string, Rect> kv in areaBounds)
            {
                Vector2 labelPos = (new Vector2(kv.Value.center.x, kv.Value.yMax - 1.35f) - center) * scale;
                Color labelColor = Color.Lerp(areaTints[kv.Key], Color.white, 0.65f);
                Text txt = UiFactory.Label(content, "Label_" + kv.Key, kv.Key, 13, labelColor, labelFont, anchor, labelPos, new Vector2(240f, 24f), TextAnchor.MiddleCenter, false);
                txt.raycastTarget = false;
                var shadow = txt.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.92f);
                shadow.effectDistance = new Vector2(1.2f, -1.2f);
            }
        }
    }
}
