using LaserTrace.Core;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A hand-authored story panel puzzle. Create with Assets > Create > LaserTrace > Story Puzzle, then paint the board in the
    /// Inspector (the custom editor validates it as you go). Route panels mark their target exit(s) with X.
    /// </summary>
    [CreateAssetMenu(menuName = "LaserTrace/Story Puzzle", fileName = "Puzzle", order = 0)]
    public sealed class StoryPuzzleAsset : ScriptableObject
    {
        public StoryPanelKind kind = StoryPanelKind.Predict;

        [Tooltip("Designer note: what this panel is meant to teach. Never shown to the player.")]
        [TextArea(2, 5)]
        public string note;

        [Tooltip("The board, one row per line, cells separated by spaces (see GridText for tokens).")]
        public string[] rows = GridText.Blank(5);

        public StoryPanelSpec ToSpec()
        {
            return new StoryPanelSpec(kind, rows ?? new string[0]);
        }
    }

    /// <summary>Anything in the facility that changes when panels are solved.</summary>
    public interface IStoryReactive
    {
        /// <param name="animate">False when the world first loads (snap to state), true right after a solve.</param>
        void Refresh(StoryWorld world, bool animate);
    }
}
