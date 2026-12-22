using LaserTrace.Core;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A group of related panels that teach one idea together (e.g. a chamber's two panels). A row of small lights on the wall shows
    /// how many are solved, with no text. Doors and panels can depend on a whole set (see <see cref="StoryDoor.requiresSets"/> and
    /// <see cref="StoryPanel.poweredBySets"/>), which is how a set gets a reward or a capstone panel.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StorySet : MonoBehaviour, IStoryReactive
    {
        [Tooltip("Shown in the panel screen header with the progress (e.g. 1/2).")]
        public string title = "";
        [Tooltip("The panels in this set. A capstone panel must NOT list its own set here.")]
        public StoryPanel[] members = new StoryPanel[0];
        public Color litColor = new Color(0.30f, 1f, 0.50f, 1f);

        [Header("Visuals (set up by the facility builder)")]
        [SerializeField] private SpriteRenderer[] pips = new SpriteRenderer[0];

        public static readonly Color PipOffColor = new Color(0.12f, 0.14f, 0.20f, 1f);

        public int Total { get { return members == null ? 0 : members.Length; } }

        public int SolvedCount(GameProgress progress)
        {
            int n = 0;
            if (members != null)
                foreach (StoryPanel m in members)
                    if (m != null && progress.IsStorySolved(m.panelId)) n++;
            return n;
        }

        public bool IsComplete(GameProgress progress)
        {
            return Total > 0 && SolvedCount(progress) == Total;
        }

        public void Refresh(StoryWorld world, bool animate)
        {
            int solved = SolvedCount(world.Progress);
            for (int i = 0; i < pips.Length; i++)
                if (pips[i] != null) pips[i].color = i < solved ? litColor : PipOffColor;
        }
    }
}
