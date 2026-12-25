using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The facility map (Tab). It only shows rooms the player has actually walked into, with a dot for each panel (green solved,
    /// cyan ready, grey unpowered) and the player. Nothing is labelled: it is for finding your way back, not for telling you what to do.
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
            float scale = Mathf.Min(Scale, 1460f / Mathf.Max(1f, extent.width), 860f / Mathf.Max(1f, extent.height));
            Vector2 center = extent.center;
            var anchor = new Vector2(0.5f, 0.5f);

            foreach (StoryRoom room in StoryRooms.All)
            {
                if (!world.Progress.HasVisitedStoryRoom(room.Id)) continue;
                Vector2 p = ((room.Bounds.center - center) * scale);
                Color c = room.Tint;
                UiFactory.Panel(content, "Room_" + room.Id, new Color(c.r * 0.55f, c.g * 0.55f, c.b * 0.55f, 0.95f), anchor, p,
                    new Vector2(Mathf.Max(4f, room.Bounds.width * scale - 2.5f), Mathf.Max(4f, room.Bounds.height * scale - 2.5f)));
            }

            foreach (StoryPanel panel in world.Panels)
            {
                StoryRoom room = StoryRooms.At(panel.Position);
                if (room == null || !world.Progress.HasVisitedStoryRoom(room.Id)) continue;
                Color dot = panel.IsSolved ? StoryPanel.SolvedColor : panel.IsPowered ? StoryPanel.PoweredColor : new Color(0.45f, 0.48f, 0.55f, 1f);
                UiFactory.Panel(content, "Dot_" + panel.panelId, dot, anchor, (panel.Position - center) * scale, new Vector2(12f, 12f));
            }

            foreach (StoryShortcut gate in world.Shortcuts)
            {
                StoryRoom gateRoom = StoryRooms.At(gate.Position);
                if (gateRoom == null || !world.Progress.HasVisitedStoryRoom(gateRoom.Id)) continue;
                RectTransform ring = UiFactory.Place(UiFactory.Create("Gate", content), anchor, (gate.Position - center) * scale, new Vector2(18f, 18f));
                UiFactory.AddImage(ring, gate.IsOpen ? Color.white : new Color(gate.Tint.r, gate.Tint.g, gate.Tint.b, 0.55f),
                    gate.IsOpen ? ProceduralSprites.Dot : ProceduralSprites.DotHollow);
            }

            foreach (StoryShard shard in world.Shards)
            {
                if (!shard.showOnMap) continue;
                StoryRoom shardRoom = StoryRooms.At(shard.Position);
                if (shardRoom == null || !world.Progress.HasVisitedStoryRoom(shardRoom.Id)) continue;
                bool found = world.Progress.HasFoundShard(shard.shardId);
                RectTransform gem = UiFactory.Place(UiFactory.Create("Shard_" + shard.shardId, content), anchor, (shard.Position - center) * scale, new Vector2(16f, 16f));
                UiFactory.AddImage(gem,
                    found ? Color.Lerp(shard.Tint, Color.white, 0.3f) : new Color(shard.Tint.r, shard.Tint.g, shard.Tint.b, 0.55f),
                    found ? ProceduralSprites.Shard : ProceduralSprites.ShardOutline);
            }

            UiFactory.Panel(content, "You", Theme.Yellow, anchor, (world.Player.Position - center) * scale, new Vector2(16f, 16f));
        }
    }
}
