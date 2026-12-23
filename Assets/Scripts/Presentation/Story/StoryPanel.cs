using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A puzzle panel standing in the facility. It is powered when every panel in <see cref="poweredBy"/> is solved, can then be
    /// used (walk up and press E, or click it), and glows green once solved. A powered panel shows a tiny preview of its board,
    /// so players can read it from across the room.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StoryPanel : MonoBehaviour, IStoryReactive
    {
        [Tooltip("Unique id; it is what the save file records.")]
        public string panelId = "P1";
        [Tooltip("Shown above the panel screen while it is open (e.g. the wing name).")]
        public string wing = "";
        public StoryPuzzleAsset puzzle;
        [Tooltip("Panels that must be solved before this one has power.")]
        public StoryPanel[] poweredBy = new StoryPanel[0];
        [Tooltip("Sets that must be completely solved before this panel has power (use this for a set's capstone panel).")]
        public StorySet[] poweredBySets = new StorySet[0];
        [Tooltip("The set this panel belongs to, if any. Shown in the panel screen header.")]
        public StorySet set;
        [Tooltip("Pulse the hint automatically once when the panel opens (the very first panel does). Off by default: players can press the hint button.")]
        public bool showHints;
        [Tooltip("How close (in tiles) the player must be to use the panel.")]
        public float interactRange = 1.8f;

        [Header("Visuals (set up by the facility builder)")]
        [SerializeField] private SpriteRenderer screen;
        [SerializeField] private SpriteRenderer preview;
        [SerializeField] private Light2D glow;

        public static readonly Color OffColor = new Color(0.07f, 0.08f, 0.11f, 1f);
        public static readonly Color PoweredColor = new Color(0.20f, 0.75f, 0.95f, 1f);
        public static readonly Color SolvedColor = new Color(0.30f, 1f, 0.50f, 1f);

        public bool IsSolved { get; private set; }

        private int _flawlessBest = -1;

        /// <summary>
        /// True once the panel has been solved flawlessly: on the first try for a Predict panel, or within par taps for a
        /// Route/Branch panel. Used by par prisms. (The par is worked out once, the first time it is asked for.)
        /// </summary>
        public bool IsFlawless(GameProgress progress)
        {
            int best = progress.GetStoryBest(panelId);
            if (best <= 0 || puzzle == null) return false;
            if (_flawlessBest < 0)
            {
                StoryPanelSpec spec = puzzle.ToSpec();
                _flawlessBest = spec.Kind == StoryPanelKind.Predict ? 1 : Mathf.Max(1, spec.Validate().Par);
            }
            return best <= _flawlessBest;
        }
        public bool IsPowered { get; private set; }
        /// <summary>Fewest tries (Predict) or taps (Route/Branch) the player has needed, 0 if none recorded.</summary>
        public int Best { get; private set; }
        public Vector2 Position { get { return transform.position; } }

        private Coroutine _flash;

        public void Refresh(StoryWorld world, bool animate)
        {
            bool wasSolved = IsSolved;
            IsSolved = world.Progress.IsStorySolved(panelId);
            IsPowered = true;
            if (poweredBy != null)
                foreach (StoryPanel source in poweredBy)
                    if (source != null && !world.Progress.IsStorySolved(source.panelId)) IsPowered = false;
            if (poweredBySets != null)
                foreach (StorySet s in poweredBySets)
                    if (s != null && !s.IsComplete(world.Progress)) IsPowered = false;
            Best = world.Progress.GetStoryBest(panelId);

            if (preview != null)
            {
                if (preview.sprite == null) preview.sprite = BuildPreview();
                preview.enabled = IsPowered && preview.sprite != null;
            }
            if (animate && IsSolved && !wasSolved && isActiveAndEnabled)
            {
                if (_flash != null) StopCoroutine(_flash);
                _flash = StartCoroutine(SolveFlash());
            }
            ApplyColors(1f);
        }

        private void Update()
        {
            // Powered, unsolved panels breathe so they read as "use me".
            if (IsPowered && !IsSolved && _flash == null) ApplyColors(0.75f + 0.25f * Mathf.Sin(Time.time * 2.5f + transform.position.x));
        }

        private void ApplyColors(float pulse)
        {
            Color c = IsSolved ? SolvedColor : IsPowered ? PoweredColor : OffColor;
            if (screen != null) screen.color = IsSolved || !IsPowered ? c : Color.Lerp(OffColor, c, pulse);
            if (glow != null)
            {
                glow.enabled = IsPowered;
                glow.color = c;
                glow.intensity = IsSolved ? 0.7f : 1.1f * pulse;
            }
        }

        private IEnumerator SolveFlash()
        {
            for (float t = 0f; t < 0.8f; t += Time.deltaTime)
            {
                if (glow != null) glow.intensity = Mathf.Lerp(3f, 0.7f, t / 0.8f);
                yield return null;
            }
            _flash = null;
            ApplyColors(1f);
        }

        /// <summary>A pixel-per-cell picture of the board, drawn on the panel's screen.</summary>
        private Sprite BuildPreview()
        {
            if (puzzle == null) return null;
            PuzzleGrid grid;
            try
            {
                grid = puzzle.ToSpec().ParseGrid();
            }
            catch (System.Exception)
            {
                return null;
            }

            int n = grid.Size;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    var p = new Pos(r, c);
                    Cell cell = grid[p];
                    Color color;
                    if (grid.IsCorner(p)) color = new Color(0f, 0f, 0f, 0f);
                    else if (cell.Type == CellType.Entry) color = new Color(1f, 0.6f, 0.2f, 1f);
                    else if (cell.Type == CellType.Exit) color = Theme.Orange;
                    else if (cell.Type.IsPlaceableObject()) color = Color.Lerp(ObjectVisuals.ColorFor(cell.Type, cell.TeleporterIndex), Color.white, 0.3f);
                    else if (grid.IsEdge(p)) color = new Color(0.25f, 0.5f, 0.45f, 1f);
                    else color = new Color(0.12f, 0.10f, 0.22f, 1f);
                    texture.SetPixel(c, n - 1 - r, color);
                }
            }
            texture.Apply(false, false);
            texture.hideFlags = HideFlags.DontSave;
            // Fit the board inside the 0.62-unit screen.
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n / 0.56f);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }
    }
}
