using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// A puzzle panel standing in the facility. It is powered when every panel in <see cref="poweredBy"/> is solved, can then be
    /// used (walk up and press E, or click it), and is color-coded by its game mode (<see cref="StoryPanelKind.Predict"/> = cyan,
    /// <see cref="StoryPanelKind.Route"/> = amber-orange, <see cref="StoryPanelKind.Branch"/> = royal violet), with an emerald
    /// screen glow once solved.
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
        [Tooltip("Legacy field (hints removed); kept serialized for asset compatibility.")]
        public bool showHints;
        [Tooltip("How close (in tiles) the player must be to use the panel.")]
        public float interactRange = 1.35f;

        [Header("Visuals (set up by the facility builder)")]
        [SerializeField] private SpriteRenderer screen;
        [SerializeField] private SpriteRenderer preview;
        [SerializeField] private Light2D glow;
        [SerializeField] private SpriteRenderer modeTrim;

        public static readonly Color OffColor = new Color(0.07f, 0.08f, 0.11f, 1f);
        public static readonly Color PredictColor = new Color(0.20f, 0.82f, 1.00f, 1f);
        public static readonly Color RouteColor = new Color(1.00f, 0.58f, 0.16f, 1f);
        public static readonly Color BranchColor = new Color(0.84f, 0.38f, 1.00f, 1f);
        public static readonly Color PoweredColor = PredictColor;
        public static readonly Color SolvedColor = new Color(0.30f, 1f, 0.50f, 1f);

        public static Color ColorForKind(StoryPanelKind kind)
        {
            if (kind == StoryPanelKind.Route) return RouteColor;
            if (kind == StoryPanelKind.Branch) return BranchColor;
            return PredictColor;
        }

        public StoryPanelKind Kind
        {
            get { return puzzle != null ? puzzle.kind : StoryPanelKind.Predict; }
        }

        public Color ModeColor
        {
            get { return ColorForKind(Kind); }
        }

        public bool IsSolved { get; private set; }
        public bool IsPowered { get; private set; }
        /// <summary>Fewest tries (Predict) or taps (Route/Branch) the player has needed, 0 if none recorded.</summary>
        public int Best { get; private set; }
        public Vector2 Position { get { return transform.position; } }

        private int _flawlessBest = -1;
        private Coroutine _flash;

        private void Awake()
        {
            EnsureTightColliderAndModeTrim();
        }

        private void EnsureTightColliderAndModeTrim()
        {
            // Keep physical collision tight to the pedestal footprint even on scenes baked before a rebuild.
            var col = GetComponent<BoxCollider2D>();
            if (col != null && (col.size.x > 0.6f || col.size.y > 0.6f))
            {
                col.size = new Vector2(0.46f, 0.36f);
                col.offset = new Vector2(0f, -0.10f);
            }

            if (modeTrim == null && screen != null)
            {
                Transform existing = transform.Find("ModeTrim");
                GameObject trimGo = existing != null ? existing.gameObject : new GameObject("ModeTrim");
                trimGo.transform.SetParent(transform, false);
                trimGo.transform.localPosition = screen.transform.localPosition;
                modeTrim = trimGo.GetComponent<SpriteRenderer>();
                if (modeTrim == null) modeTrim = trimGo.AddComponent<SpriteRenderer>();
                modeTrim.sprite = ProceduralSprites.Square;
                float unit = Mathf.Max(0.001f, modeTrim.sprite.bounds.size.x);
                modeTrim.transform.localScale = new Vector3(0.76f / unit, 0.56f / unit, 1f);
                modeTrim.sortingOrder = screen.sortingOrder;
                screen.sortingOrder = modeTrim.sortingOrder + 1;
                if (preview != null) preview.sortingOrder = screen.sortingOrder + 1;
            }
        }

        /// <summary>
        /// True once the panel has been solved flawlessly: on the first try for a Predict panel, or within par taps for a
        /// Route/Branch panel. Used by par prisms.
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

        public void Refresh(StoryWorld world, bool animate)
        {
            EnsureTightColliderAndModeTrim();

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
            if (IsPowered && !IsSolved && _flash == null)
                ApplyColors(0.75f + 0.25f * Mathf.Sin(Time.time * 2.5f + transform.position.x));
        }

        private void ApplyColors(float pulse)
        {
            Color mode = ModeColor;
            Color screenTarget = IsSolved ? SolvedColor : (IsPowered ? mode : OffColor);
            if (screen != null)
                screen.color = IsSolved ? Color.Lerp(SolvedColor, mode, 0.22f) : (!IsPowered ? OffColor : Color.Lerp(OffColor, screenTarget, pulse));

            if (modeTrim != null)
            {
                modeTrim.color = !IsPowered
                    ? new Color(mode.r * 0.35f, mode.g * 0.35f, mode.b * 0.35f, 0.85f)
                    : (IsSolved ? mode : Color.Lerp(mode * 0.55f, mode, pulse));
            }

            if (glow != null)
            {
                glow.enabled = IsPowered;
                glow.color = IsSolved ? Color.Lerp(SolvedColor, mode, 0.35f) : mode;
                glow.intensity = IsSolved ? 0.75f : 1.15f * pulse;
            }
        }

        private IEnumerator SolveFlash()
        {
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                if (glow != null) glow.intensity = Mathf.Lerp(2.8f, 0.75f, t / 0.6f);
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
            Color edgeTint = Color.Lerp(new Color(0.20f, 0.42f, 0.40f, 1f), ModeColor, 0.35f);
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    var p = new Pos(r, c);
                    Cell cell = grid[p];
                    Color color;
                    if (cell.Type == CellType.Void || grid.IsCorner(p)) color = new Color(0f, 0f, 0f, 0f);
                    else if (cell.Type == CellType.Entry) color = new Color(1f, 0.6f, 0.2f, 1f);
                    else if (cell.Type == CellType.Exit) color = Kind == StoryPanelKind.Branch ? BranchColor : Theme.Orange;
                    else if (cell.Type.IsPlaceableObject()) color = Color.Lerp(ObjectVisuals.ColorFor(cell.Type, cell.TeleporterIndex), Color.white, 0.3f);
                    else if (grid.IsEdge(p)) color = edgeTint;
                    else color = new Color(0.12f, 0.10f, 0.22f, 1f);
                    texture.SetPixel(c, n - 1 - r, color);
                }
            }
            texture.Apply(false, false);
            texture.hideFlags = HideFlags.DontSave;
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n / 0.56f);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }
    }
}
