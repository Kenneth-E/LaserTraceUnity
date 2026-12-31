using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Draws a <see cref="Puzzle"/> as a grid of cells, reports taps, and animates the laser by walking the
    /// puzzle's <see cref="SimulationResult"/>. The laser is a small glowing pellet that hops from cell to cell (one hop
    /// per tick, beams in the engine's turn order), so revisited cells are never cluttered with old beam.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private RectTransform cellsRoot;
        [SerializeField] private RectTransform laserRoot;

        /// <summary>Seconds per pellet hop (shortened automatically for very long paths).</summary>
        public float StepSeconds = 0.14f;
        public float MaxLaserSeconds = 5f;
        private const float GlowAlpha = 0.7f;

        /// <summary>Longest laser animation, in hops; a looping laser is cut off here instead of running for thousands of steps.</summary>
        public int MaxAnimatedTicks = 90;

        public bool Interactable { get; set; }
        public event Action<Pos> CellClicked;

        /// <summary>
        /// Which cells can be clicked. Null (the default) means the answer cells: edge cells other than the entry.
        /// Route it sets this to "pieces the player may rotate".
        /// </summary>
        public Func<Pos, bool> ClickFilter
        {
            get { return _clickFilter; }
            set
            {
                _clickFilter = value;
                if (_cells != null) foreach (CellView cell in _cells) cell.RefreshHighlight();
            }
        }

        private CellView[,] _cells;
        private CanvasGroup _cellsGroup;
        private Puzzle _puzzle;
        private PuzzleGrid _grid;
        private float _cellSize;
        private Pos? _hint;
        private Func<Pos, bool> _clickFilter;
        private readonly List<Pos> _targets = new List<Pos>();
        private bool _targetsAlternate;

        /// <summary>The puzzle on show (null when a bare grid was shown, as in Route it).</summary>
        public Puzzle Puzzle { get { return _puzzle; } }
        public PuzzleGrid Grid { get { return _grid; } }
        /// <summary>True when target markers pulse out of phase ("OR" Branch panels) rather than in unison ("AND" Route panels).</summary>
        public bool TargetsAlternate { get { return _targetsAlternate; } }

        /// <summary>Wires the layers when the view is created in code instead of by the scene builder.</summary>
        public void Configure(RectTransform cells, RectTransform laser)
        {
            cellsRoot = cells;
            laserRoot = laser;
        }

        /// <summary>Rebuilds the board for a new puzzle.</summary>
        public void Show(Puzzle puzzle)
        {
            if (puzzle == null) throw new ArgumentNullException("puzzle");
            Build(puzzle.Grid);
            _puzzle = puzzle;
        }

        /// <summary>Rebuilds the board from a bare grid (no known solution), e.g. a Route it arrangement.</summary>
        public void Show(PuzzleGrid grid)
        {
            if (grid == null) throw new ArgumentNullException("grid");
            Build(grid);
        }

        private void Build(PuzzleGrid grid)
        {
            StopAllCoroutines();
            ClearLaser();
            ClearCovers();
            UiFactory.DestroyChildren(cellsRoot);

            _puzzle = null;
            _grid = grid;
            _hint = null;
            _targets.Clear();
            _targetsAlternate = false;
            int n = grid.Size;
            Rect rect = cellsRoot.rect;
            _cellSize = Mathf.Min(rect.width, rect.height) / n;

            _cells = new CellView[n, n];
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    _cells[r, c] = CellView.Create(this, cellsRoot, new Pos(r, c), grid[r, c], grid, _cellSize);

            SetCellsDim(1f);
            Interactable = true;
        }

        /// <summary>Panel-open ripple: the cells grow in from the middle of the board, with a soft pop.</summary>
        public void PlayIntro()
        {
            if (_cells == null || _grid == null || FeelSettings.ReducedEffects) return;
            SoundPlayer.PlayPop();
            float middle = (_grid.Size - 1) / 2f;
            foreach (CellView cell in _cells)
                cell.PlayIntro(Vector2.Distance(new Vector2(cell.Position.Col, cell.Position.Row), new Vector2(middle, middle)) * 0.035f);
        }

        private void SetCellsDim(float alpha)
        {
            if (cellsRoot == null) return;
            if (_cellsGroup == null)
            {
                _cellsGroup = cellsRoot.GetComponent<CanvasGroup>();
                if (_cellsGroup == null) _cellsGroup = cellsRoot.gameObject.AddComponent<CanvasGroup>();
            }
            _cellsGroup.alpha = alpha;
        }

        /// <summary>
        /// Highlights the cells the laser must reach. Route panels pulse all targets together in amber ("AND");
        /// Branch panels pulse targets alternately in violet ("OR — pick any one").
        /// </summary>
        public void SetTargets(IEnumerable<Pos> targets, Color? targetColor = null, bool alternatePulse = false)
        {
            if (_cells == null) return;
            foreach (Pos p in _targets) _cells[p.Row, p.Col].SetTarget(false);
            _targets.Clear();
            _targetsAlternate = alternatePulse;
            if (targets == null) return;
            Color c = targetColor ?? Theme.Orange;
            foreach (Pos p in targets)
            {
                _targets.Add(p);
                _cells[p.Row, p.Col].SetTarget(true, c);
            }
        }

        /// <summary>Shows the rotate badge on every cell for which <paramref name="tappable"/> is true (null clears them all).</summary>
        public void SetTappableBadges(Func<Pos, bool> tappable)
        {
            if (_cells == null) return;
            foreach (CellView cell in _cells) cell.SetTappable(tappable != null && tappable(cell.Position));
        }

        public void SetSelection(IReadOnlyList<Pos> selection)
        {
            if (_cells == null) return;
            foreach (CellView cell in _cells)
            {
                bool want = false;
                for (int i = 0; i < selection.Count; i++)
                    if (selection[i] == cell.Position) want = true;
                cell.SetSelected(want);
            }
        }

        public void SetHint(Pos? hint)
        {
            if (_cells == null) return;
            if (_hint == hint) return;
            if (_hint.HasValue) _cells[_hint.Value.Row, _hint.Value.Col].SetHint(false);
            _hint = hint;
            if (_hint.HasValue) _cells[_hint.Value.Row, _hint.Value.Col].SetHint(true);
        }

        public CellView GetCell(Pos pos)
        {
            return _cells[pos.Row, pos.Col];
        }

        public void ClearLaser()
        {
            _trailGlows.Clear();
            if (laserRoot != null) UiFactory.DestroyChildren(laserRoot);
        }

        public bool IsClickable(CellView cell)
        {
            if (!Interactable || cell == null) return false;
            return _clickFilter != null ? _clickFilter(cell.Position) : cell.IsSelectable;
        }

        internal void NotifyCellClicked(CellView cell)
        {
            if (!IsClickable(cell)) return;
            Action<Pos> handler = CellClicked;
            if (handler != null) handler(cell.Position);
        }

        private void Update()
        {
            if (_cells == null) return;
            float pulse = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f));
            if (_hint.HasValue) _cells[_hint.Value.Row, _hint.Value.Col].SetHintPulse(pulse);
            for (int i = 0; i < _targets.Count; i++)
            {
                Pos p = _targets[i];
                float targetPulse = pulse;
                if (_targetsAlternate && _targets.Count > 1)
                {
                    float phase = (Time.unscaledTime * 3.8f) - i * (Mathf.PI * 2f / _targets.Count);
                    targetPulse = 0.30f + 0.70f * (0.5f + 0.5f * Mathf.Sin(phase));
                }
                _cells[p.Row, p.Col].SetHintPulse(targetPulse);
            }
        }

        // ------------------------------------------------------------------ hidden block (Deduce it)

        private RectTransform _coverRoot;
        private readonly Dictionary<Pos, GameObject> _covers = new Dictionary<Pos, GameObject>();
        private readonly HashSet<Pos> _guessShown = new HashSet<Pos>();
        private bool _coverAll;

        /// <summary>True when <paramref name="p"/> is under a cover (Deduce it), so nothing about it may be given away.</summary>
        public bool IsCovered(Pos p)
        {
            return _covers.ContainsKey(p);
        }

        /// <summary>
        /// Covers these cells with a "?" block that sits above the laser, so a shot cannot be watched going through them.
        /// Cover is lifted from a cell while it shows a guess (see <see cref="SetGuess"/>), except during a shot.
        /// </summary>
        public void SetCovered(IEnumerable<Pos> cells)
        {
            ClearCovers();
            if (_cells == null || cells == null) return;

            Transform parent = cellsRoot.parent;
            _coverRoot = UiFactory.Create("Cover", parent);
            RectTransform source = laserRoot != null ? laserRoot : cellsRoot;
            _coverRoot.anchorMin = source.anchorMin;
            _coverRoot.anchorMax = source.anchorMax;
            _coverRoot.pivot = source.pivot;
            _coverRoot.anchoredPosition = source.anchoredPosition;
            _coverRoot.sizeDelta = source.sizeDelta;
            _coverRoot.SetAsLastSibling();

            foreach (Pos p in cells)
            {
                RectTransform root = UiFactory.Place(UiFactory.Create("Cover_" + p.Row + "_" + p.Col, _coverRoot), new Vector2(0f, 1f),
                    Center(p), new Vector2(_cellSize - 4f, _cellSize - 4f));
                UiFactory.AddImage(root, new Color(0.11f, 0.07f, 0.22f, 1f));
                UiFactory.AddImage(UiFactory.Stretch(UiFactory.Create("Frame", root)), new Color(0.65f, 0.45f, 1f, 0.75f), ProceduralSprites.Frame);
                Text mark = UiFactory.Label(root, "Mark", "?", Mathf.RoundToInt(_cellSize * 0.6f), new Color(0.85f, 0.75f, 1f, 1f),
                    UiFactory.FallbackFont(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(_cellSize, _cellSize));
                UiFactory.Stretch(mark.rectTransform);
                _covers[p] = root.gameObject;
            }
            RefreshCovers();
        }

        /// <summary>Shows what the player currently thinks is under a covered cell (null: no guess yet, cover stays on).</summary>
        public void SetGuess(Pos p, Cell? guess)
        {
            if (_cells == null || !_covers.ContainsKey(p)) return;
            _cells[p.Row, p.Col].ShowObject(guess ?? Cell.Empty);
            if (guess.HasValue) _guessShown.Add(p);
            else _guessShown.Remove(p);
            RefreshCovers();
        }

        /// <summary>Puts every cover back (a shot is about to play) or restores the normal state.</summary>
        public void SetCoverAll(bool all)
        {
            _coverAll = all;
            RefreshCovers();
        }

        private void RefreshCovers()
        {
            foreach (KeyValuePair<Pos, GameObject> kv in _covers)
                kv.Value.SetActive(_coverAll || !_guessShown.Contains(kv.Key));
        }

        private void ClearCovers()
        {
            _covers.Clear();
            _guessShown.Clear();
            _coverAll = false;
            if (_coverRoot != null)
            {
                Destroy(_coverRoot.gameObject);
                _coverRoot = null;
            }
        }

        /// <summary>Writes a note (rich text) on each cell; cells not in <paramref name="labels"/> are cleared.</summary>
        public void SetLabels(IDictionary<Pos, string> labels)
        {
            if (_cells == null) return;
            foreach (CellView cell in _cells)
            {
                string text;
                cell.SetLabel(labels != null && labels.TryGetValue(cell.Position, out text) ? text : "");
            }
        }

        /// <summary>
        /// Deduce it: plays one test shot with every cover on, then marks where the laser came out
        /// (green) or flags the start cell (red) when it was lost.
        /// </summary>
        public IEnumerator PlayHiddenShot(Pos start, SimulationResult shot)
        {
            SetCoverAll(true);
            yield return AnimateLaser(shot);
            if (!shot.IsValid) _cells[start.Row, start.Col].SetMark(CellMark.Wrong);
            foreach (Pos exit in shot.Exits) _cells[exit.Row, exit.Col].SetMark(CellMark.Exit);
        }

        // ------------------------------------------------------------------ laser animation

        /// <summary>Colour of the beam; the facility tints it with the wing's colour.</summary>
        public Color BeamColor = Theme.Laser;

        /// <summary>One straight run of beam: a soft glow, a bright core and a white-hot centre line, stretched between two points.</summary>
        private sealed class Segment
        {
            public RectTransform Root;
            public RectTransform Glow;
            public RectTransform Core;
            public RectTransform Hot;
        }

        private sealed class Pellet
        {
            public RectTransform Root;
            public Image Glow;
            public Image Core;
            public Image Hot;
            public Vector2 Position;
            public Segment Seg;
            public Vector2 SegStart;
            public Vector2 Dir;
        }

        private struct Hop
        {
            public Pellet Pellet;
            public Vector2 From;
            public Vector2 To;
        }

        private readonly List<Image> _trailGlows = new List<Image>();

        /// <summary>
        /// Sends the laser pellet(s) through the puzzle, reacting at each object (pulse, rotate, sound), then marks the exits
        /// and any wrong picks.
        /// </summary>
        public IEnumerator PlayLaser(AnswerResult answer)
        {
            yield return AnimateLaser(_puzzle.Solution);
            MarkAnswer(answer);
        }

        /// <summary>
        /// Route it: plays one shot through the current arrangement, then marks the result: exits that hit a target turn green,
        /// exits anywhere else turn red.
        /// </summary>
        public IEnumerator PlayShot(SimulationResult shot, IReadOnlyList<Pos> targets)
        {
            yield return AnimateLaser(shot);
            var targetSet = new HashSet<Pos>(targets);
            foreach (Pos exit in shot.Exits)
                _cells[exit.Row, exit.Col].SetMark(targetSet.Contains(exit) ? CellMark.Exit : CellMark.Wrong);
        }

        /// <summary>
        /// Charges, then animates any simulation on the board shown: a bright beam is laid behind the pellet as it hops from cell to
        /// cell (so the finished path stays lit until the next shot or the board is rebuilt), loops are cut off after
        /// <see cref="MaxAnimatedTicks"/>, and the run plays as a melody ending in a chord on the exit.
        /// </summary>
        public IEnumerator AnimateLaser(SimulationResult sim)
        {
            Interactable = false;
            SoundPlayer.ResetSequence();
            ClearLaser();
            IReadOnlyList<Beam> beams = sim.Beams;
            if (beams.Count > 0 && beams[0].Steps.Count > 0) yield return Charge(beams[0].Steps[0].Position);

            // Which animation tick each step happens on. A child beam starts the tick after its parent split,
            // and a teleport arrival shares the tick of its departure.
            var tickOf = new int[beams.Count][];
            int lastTick = 0;
            for (int b = 0; b < beams.Count; b++)
            {
                IReadOnlyList<BeamStep> steps = beams[b].Steps;
                tickOf[b] = new int[steps.Count];
                int tick = beams[b].ParentId < 0 ? 0 : tickOf[beams[b].ParentId][beams[beams[b].ParentId].Steps.Count - 1] + 1;
                for (int s = 0; s < steps.Count; s++)
                {
                    if (s > 0 && steps[s].Event != StepEvent.TeleportArrival) tick++;
                    tickOf[b][s] = tick;
                    lastTick = Mathf.Max(lastTick, tick);
                }
            }

            lastTick = Mathf.Min(lastTick, MaxAnimatedTicks);
            float tickSeconds = Mathf.Min(StepSeconds, MaxLaserSeconds / Mathf.Max(1, lastTick + 1));
            var cursor = new int[beams.Count];
            var pellets = new Pellet[beams.Count];

            for (int tick = 0; tick <= lastTick; tick++)
            {
                var hops = new List<Hop>();
                var snaps = new List<KeyValuePair<Pellet, Pos>>();
                var arrivals = new List<BeamStep>();

                for (int b = 0; b < beams.Count; b++)
                {
                    IReadOnlyList<BeamStep> steps = beams[b].Steps;
                    while (cursor[b] < steps.Count && tickOf[b][cursor[b]] == tick)
                    {
                        int k = cursor[b];
                        BeamStep step = steps[k];

                        if (step.Event == StepEvent.Entry)
                        {
                            pellets[b] = CreatePellet(Center(step.Position));
                        }
                        else
                        {
                            if (k == 0 && beams[b].ParentId >= 0)
                            {
                                // A split: the parent's pellet is replaced by one pellet per child, all starting at the splitter.
                                Pellet parent = pellets[beams[b].ParentId];
                                if (parent != null)
                                {
                                    Destroy(parent.Root.gameObject);
                                    pellets[beams[b].ParentId] = null;
                                }
                                pellets[b] = CreatePellet(Center(beams[beams[b].ParentId].Position));
                            }

                            Pellet pellet = pellets[b];
                            if (step.Event == StepEvent.TeleportArrival)
                                snaps.Add(new KeyValuePair<Pellet, Pos>(pellet, step.Position));
                            else
                                hops.Add(new Hop { Pellet = pellet, From = pellet.Position, To = Center(step.Position) });
                        }

                        arrivals.Add(step);
                        cursor[b]++;
                    }
                }

                foreach (Hop hop in hops) BeginSegment(hop);
                yield return Travel(hops, tickSeconds);

                foreach (KeyValuePair<Pellet, Pos> snap in snaps)
                {
                    SetPelletPosition(snap.Key, Center(snap.Value));
                    snap.Key.Seg = null; // the beam reappears at the twin pad: start a fresh run there
                    StartCoroutine(Flash(snap.Value, new Color(1f, 1f, 1f, 0.9f), 0.9f));
                }
                foreach (BeamStep step in arrivals) React(step);
            }

            // The beam reaches its exits: a chord, then the pellets fade and the finished path settles into a lasting glow.
            if (sim.IsValid)
            {
                int rung = 0;
                foreach (Pos exit in sim.Exits)
                {
                    if (rung++ >= 2) break;
                    if (!_covers.ContainsKey(exit)) SoundPlayer.PlayArrival(exit, _grid.Size);
                }
            }
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(SettleTrail(0.6f));
            yield return FadeOut(pellets, 0.3f);
            SetCellsDim(1f);
        }

        /// <summary>The charge-up before a shot: a whine, a glow gathering on the entry and the board dimming so the beam will pop.</summary>
        private IEnumerator Charge(Pos entry)
        {
            SoundPlayer.PlayCharge();
            if (FeelSettings.ReducedEffects) yield break;

            RectTransform rt = UiFactory.Create("Charge", laserRoot);
            UiFactory.Place(rt, new Vector2(0f, 1f), Center(entry), new Vector2(_cellSize * 1.7f, _cellSize * 1.7f));
            Image image = UiFactory.AddImage(rt, new Color(BeamColor.r, BeamColor.g, BeamColor.b, 0f), ProceduralSprites.Glow);

            const float seconds = 0.3f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = t / seconds;
                float e = f * f;
                image.color = new Color(BeamColor.r, BeamColor.g, BeamColor.b, 0.95f * e);
                rt.localScale = Vector3.one * Mathf.Lerp(0.25f, 1.1f, e);
                SetCellsDim(Mathf.Lerp(1f, 0.78f, f));
                yield return null;
            }
            SetCellsDim(0.78f);
            Destroy(rt.gameObject);
        }

        private IEnumerator SettleTrail(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = t / seconds;
                float alpha = Mathf.Lerp(0.95f, 0.45f, k);
                foreach (Image glow in _trailGlows)
                {
                    if (glow == null) continue;
                    Color c = glow.color;
                    glow.color = new Color(c.r, c.g, c.b, alpha);
                }
                yield return null;
            }
        }

        // ---- the beam itself

        private void BeginSegment(Hop hop)
        {
            Vector2 delta = hop.To - hop.From;
            if (delta.sqrMagnitude < 0.0001f) return;
            Vector2 dir = delta.normalized;
            Pellet p = hop.Pellet;
            if (p.Seg != null && Vector2.Dot(p.Dir, dir) > 0.99f) return; // straight on: keep extending the same run

            if (p.Seg != null) AddJoint(hop.From);
            p.Seg = NewSegment();
            p.SegStart = hop.From;
            p.Dir = dir;
        }

        private Segment NewSegment()
        {
            var seg = new Segment();
            seg.Root = UiFactory.Create("Beam", laserRoot);
            seg.Root.anchorMin = seg.Root.anchorMax = new Vector2(0f, 1f);
            seg.Root.pivot = new Vector2(0.5f, 0.5f);
            seg.Root.SetAsFirstSibling(); // under the pellet

            Color core = Color.Lerp(BeamColor, Color.white, 0.2f);
            seg.Glow = UiFactory.Create("Glow", seg.Root);
            Image glow = UiFactory.AddImage(seg.Glow, new Color(BeamColor.r, BeamColor.g, BeamColor.b, 0.6f), ProceduralSprites.Glow);
            _trailGlows.Add(glow);
            seg.Core = UiFactory.Create("Core", seg.Root);
            UiFactory.AddImage(seg.Core, core, ProceduralSprites.Square);
            seg.Hot = UiFactory.Create("Hot", seg.Root);
            UiFactory.AddImage(seg.Hot, new Color(1f, 0.96f, 0.88f, 0.95f), ProceduralSprites.Square);
            foreach (RectTransform r in new[] { seg.Glow, seg.Core, seg.Hot })
            {
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
                r.pivot = new Vector2(0.5f, 0.5f);
                r.anchoredPosition = Vector2.zero;
            }
            return seg;
        }

        private void AddJoint(Vector2 at)
        {
            float size = _cellSize * 0.15f;
            RectTransform rt = UiFactory.Create("Joint", laserRoot);
            UiFactory.Place(rt, new Vector2(0f, 1f), at, new Vector2(size, size));
            UiFactory.AddImage(rt, Color.Lerp(BeamColor, Color.white, 0.2f), ProceduralSprites.Dot);
            rt.SetAsFirstSibling();
        }

        /// <summary>Stretches the pellet's current run from where it began to where the pellet is now.</summary>
        private void UpdateSegment(Pellet p)
        {
            Segment s = p.Seg;
            if (s == null || s.Root == null) return;
            Vector2 d = p.Position - p.SegStart;
            float length = Mathf.Max(0.01f, d.magnitude);
            float thick = _cellSize * 0.09f;
            s.Root.anchoredPosition = (p.SegStart + p.Position) * 0.5f;
            s.Root.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            s.Root.sizeDelta = new Vector2(length, thick);
            s.Glow.sizeDelta = new Vector2(length + _cellSize * 0.28f, _cellSize * 0.46f);
            s.Core.sizeDelta = new Vector2(length + thick, thick);
            s.Hot.sizeDelta = new Vector2(length + thick * 0.6f, thick * 0.38f);
        }

        // ---- reactions

        /// <summary>The pellet reached a cell: pulse objects, turn things over, make the note.</summary>
        private void React(BeamStep step)
        {
            if (step.Event == StepEvent.Entry) return;
            if (_covers.ContainsKey(step.Position)) return; // under a cover: no pulse, no sound, nothing to give it away

            CellView cell = _cells[step.Position.Row, step.Position.Col];
            if (step.CellType.IsPlaceableObject())
            {
                cell.Pulse();
                SoundPlayer.PlayStep(step.Position, _grid.Size, step.CellType, step.Outgoing);
            }

            switch (step.Event)
            {
                case StepEvent.RotatorTriggered:
                    StartCoroutine(RotateRipple(step.Position, true));
                    break;
                case StepEvent.CounterRotatorTriggered:
                    StartCoroutine(RotateRipple(step.Position, false));
                    break;
                case StepEvent.TeleportDeparture:
                case StepEvent.TeleportArrival:
                    StartCoroutine(Flash(step.Position, ObjectVisuals.ColorFor(CellType.Teleporter, _grid[step.Position].TeleporterIndex), 0.8f));
                    break;
            }

            // Activated bumpers switch on the first time any beam touches them, whichever way the beam turns.
            if (step.CellType == CellType.ActivatedBumper) cell.SetActivated(true);
        }

        /// <summary>
        /// A rotator turning the whole board: a ring pulses out from the button and every piece flips in turn, nearest first,
        /// with a ratchet of clicks. (With reduced effects they all flip at once.)
        /// </summary>
        private IEnumerator RotateRipple(Pos origin, bool clockwise)
        {
            SoundPlayer.PlayRatchet();
            bool reduced = FeelSettings.ReducedEffects;
            if (!reduced) StartCoroutine(Flash(origin, clockwise ? Theme.Green : Theme.Orange, 3.4f));

            var targets = new List<CellView>();
            foreach (CellView other in _cells)
                if (other.IsRotatable) targets.Add(other);
            var from = new Vector2(origin.Col, origin.Row);
            targets.Sort((a, b) => Vector2.Distance(new Vector2(a.Position.Col, a.Position.Row), from)
                .CompareTo(Vector2.Distance(new Vector2(b.Position.Col, b.Position.Row), from)));

            for (int i = 0; i < targets.Count; i++)
            {
                if (clockwise) targets[i].RotateClockwise();
                else targets[i].RotateCounterClockwise();
                if (!reduced && i % 2 == 1) yield return new WaitForSeconds(0.018f);
            }
        }

        private Vector2 Center(Pos p)
        {
            return new Vector2((p.Col + 0.5f) * _cellSize, -(p.Row + 0.5f) * _cellSize);
        }

        private Pellet CreatePellet(Vector2 position)
        {
            RectTransform root = UiFactory.Create("Pellet", laserRoot);
            root.anchorMin = root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = Vector2.zero;

            var pellet = new Pellet { Root = root };

            // A bright head riding the front of the beam; a white-hot centre keeps it bright against any floor colour.
            RectTransform glow = UiFactory.Place(UiFactory.Create("Glow", root), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(_cellSize * 0.72f, _cellSize * 0.72f));
            pellet.Glow = UiFactory.AddImage(glow, new Color(BeamColor.r, BeamColor.g, BeamColor.b, GlowAlpha), ProceduralSprites.Glow);

            RectTransform core = UiFactory.Place(UiFactory.Create("Core", root), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(_cellSize * 0.26f, _cellSize * 0.26f));
            pellet.Core = UiFactory.AddImage(core, Color.Lerp(BeamColor, Color.white, 0.15f), ProceduralSprites.Dot);

            RectTransform hot = UiFactory.Place(UiFactory.Create("Hot", root), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(_cellSize * 0.13f, _cellSize * 0.13f));
            pellet.Hot = UiFactory.AddImage(hot, new Color(1f, 0.95f, 0.85f, 1f), ProceduralSprites.Dot);

            SetPelletPosition(pellet, position);
            return pellet;
        }

        private static void SetPelletPosition(Pellet pellet, Vector2 position)
        {
            pellet.Position = position;
            pellet.Root.anchoredPosition = position;
        }

        private IEnumerator Travel(List<Hop> hops, float seconds)
        {
            if (hops.Count == 0)
            {
                yield return new WaitForSeconds(seconds);
                yield break;
            }

            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = Mathf.Clamp01(t / seconds);
                f = Mathf.Lerp(f, Mathf.SmoothStep(0f, 1f, f), 0.3f); // a little ease per hop gives the run a pulse
                foreach (Hop hop in hops)
                {
                    SetPelletPosition(hop.Pellet, Vector2.Lerp(hop.From, hop.To, f));
                    UpdateSegment(hop.Pellet);
                }
                yield return null;
            }
            foreach (Hop hop in hops)
            {
                SetPelletPosition(hop.Pellet, hop.To);
                UpdateSegment(hop.Pellet);
            }
        }

        private static IEnumerator FadeOut(Pellet[] pellets, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float alpha = 1f - Mathf.Clamp01(t / seconds);
                foreach (Pellet p in pellets) SetPelletAlpha(p, alpha);
                yield return null;
            }
            foreach (Pellet p in pellets)
                if (p != null && p.Root != null) Destroy(p.Root.gameObject);
        }

        private static void SetPelletAlpha(Pellet p, float alpha)
        {
            if (p == null || p.Root == null) return;
            Color glow = p.Glow.color;
            p.Glow.color = new Color(glow.r, glow.g, glow.b, GlowAlpha * alpha);
            Color core = p.Core.color;
            p.Core.color = new Color(core.r, core.g, core.b, alpha);
            Color hot = p.Hot.color;
            p.Hot.color = new Color(hot.r, hot.g, hot.b, alpha);
        }

        /// <summary>A short burst of light on a cell (teleporters, rotator rings); removes itself.</summary>
        private IEnumerator Flash(Pos at, Color color, float sizeInCells)
        {
            RectTransform rt = UiFactory.Create("Flash", laserRoot);
            UiFactory.Place(rt, new Vector2(0f, 1f), Center(at), new Vector2(_cellSize * sizeInCells, _cellSize * sizeInCells));
            Image image = UiFactory.AddImage(rt, color, ProceduralSprites.Glow);

            const float seconds = 0.35f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = t / seconds;
                image.color = new Color(color.r, color.g, color.b, color.a * (1f - f));
                rt.localScale = Vector3.one * (1f + 0.5f * f);
                yield return null;
            }
            Destroy(rt.gameObject);
        }
        private void MarkAnswer(AnswerResult answer)
        {
            for (int i = 0; i < answer.Exits.Count; i++)
                _cells[answer.Exits[i].Row, answer.Exits[i].Col].SetMark(CellMark.Exit);

            for (int i = 0; i < answer.Selected.Count; i++)
            {
                Pos p = answer.Selected[i];
                bool isExit = false;
                for (int e = 0; e < answer.Exits.Count; e++)
                    if (answer.Exits[e] == p) isExit = true;
                if (!isExit) _cells[p.Row, p.Col].SetMark(CellMark.Wrong);
            }
        }
    }
}
