using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The full-screen view of one story panel, with no words at all. Predict panels: pick the exit(s) and confirm (tick); a wrong
    /// guess shows where the laser really went, then the panel resets for another try (no penalty, like The Witness). Route and
    /// Branch panels: turn pieces and fire (play).
    ///
    /// Everything that used to be text is a picture: the header is a row of dots (the panel's set, in its wing's colour), the
    /// buttons are icons, the result is a big tick or cross, and the tap counter is a row of dots against par with a gold star for
    /// a flawless solve. The hint button does not explain anything: it pulses what you can interact with.
    ///
    /// Solved panels can be reopened and replayed as often as you like: replaying never un-solves anything (except that a Branch
    /// panel re-routes the world to whichever exit you pick this time).
    /// </summary>
    public sealed class PanelScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private BoardView board;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Image confirmIcon;
        [SerializeField] private Button clearButton;
        [SerializeField] private Image clearIcon;
        [SerializeField] private Button closeButton;
        [Tooltip("Optional hint button: pulses the entry / the pieces you can turn.")]
        [SerializeField] private Button hintButton;
        [Tooltip("Big tick / cross shown over the board after a shot.")]
        [SerializeField] private Image feedbackIcon;
        [Tooltip("Row of dots at the top: the panel's set (or one dot), tinted with the wing's colour.")]
        [SerializeField] private RectTransform headerRoot;
        [Tooltip("Row of dots at the bottom: taps against par, and a star once you have solved it flawlessly.")]
        [SerializeField] private RectTransform statusRoot;

        private StoryPanel _panel;
        private Action<StoryPanel> _onSolved;
        private Action _onClosed;
        private Puzzle _predictPuzzle;
        private PuzzleRound _predict;
        private RouteRound _route;
        private bool _readOnly;
        private bool _busy;
        private int _attempts;
        private bool _open;
        private CanvasGroup _group;
        private string _statusSignature = "";
        private Color _wingTint = Theme.Cyan;

        /// <summary>For Branch panels, the 0-based exit chosen by the shot that just solved the panel (-1 otherwise). Valid inside the solved callback.</summary>
        public int ResultChoice { get; private set; }
        /// <summary>Tries (Predict) or taps (Route/Branch) used by the run that just solved the panel. Valid inside the solved callback.</summary>
        public int ResultEffort { get; private set; }
        /// <summary>True when the panel that just solved had already been solved before (a replay).</summary>
        public bool ResultWasReplay { get; private set; }

        public bool IsOpen { get { return _open; } }
        /// <summary>True while the laser is animating (the panel cannot be closed mid-shot).</summary>
        public bool IsBusy { get { return _busy; } }
        public StoryPanel Panel { get { return _panel; } }
        public BoardView Board { get { return board; } }
        public PuzzleRound PredictRound { get { return _predict; } }
        public RouteRound RouteRound { get { return _route; } }

        private void Awake()
        {
            if (root != null)
            {
                _group = root.GetComponent<CanvasGroup>();
                if (_group == null) _group = root.AddComponent<CanvasGroup>();
                if (_panel == null) root.SetActive(false);
            }
            // Procedural sprites are generated at runtime, so the icons are assigned here rather than saved in the scene.
            SetIcon(confirmButton, ProceduralSprites.IconCheck);
            SetIcon(clearButton, ProceduralSprites.RotatorCounter);
            SetIcon(closeButton, ProceduralSprites.IconCross);
            SetIcon(hintButton, ProceduralSprites.IconHint);
            UiFactory.SetOnClick(confirmButton, Confirm);
            UiFactory.SetOnClick(clearButton, ClearOrReset);
            UiFactory.SetOnClick(closeButton, Close);
            UiFactory.SetOnClick(hintButton, () => { if (_open && !_busy) StartCoroutine(PulseHint()); });
            if (board != null) board.CellClicked += OnCellClicked;
        }

        private static void SetIcon(Button button, Sprite sprite)
        {
            if (button == null) return;
            Transform icon = button.transform.Find("Icon");
            Image image = icon != null ? icon.GetComponent<Image>() : null;
            if (image != null) image.sprite = sprite;
        }

        public void Open(StoryPanel panel, Action<StoryPanel> onSolved, Action onClosed)
        {
            _panel = panel;
            _onSolved = onSolved;
            _onClosed = onClosed;
            _predict = null;
            _route = null;
            _busy = false;
            _readOnly = false;
            _attempts = 0;
            _statusSignature = "";
            ResultChoice = -1;
            ResultEffort = 0;
            _open = true;
            StopAllCoroutines();
            root.SetActive(true);
            StartCoroutine(Fade(true));
            HideFeedback();

            StoryRoom room = StoryRooms.At(panel.Position);
            _wingTint = room != null ? room.Tint : Theme.Cyan;
            var outline = board != null ? board.GetComponent<Outline>() : null;
            if (outline != null) outline.effectColor = new Color(_wingTint.r, _wingTint.g, _wingTint.b, 0.45f);
            BuildHeader(panel);
            if (board != null) board.BeamColor = Color.Lerp(Theme.Laser, _wingTint, 0.35f);

            StoryPanelSpec spec = panel.puzzle != null ? panel.puzzle.ToSpec() : null;
            StoryPanelValidation validation = spec != null ? spec.Validate() : null;
            if (spec == null || !validation.IsValid)
            {
                // Authoring mistake: log it for the designer, and show a cross rather than a broken board.
                string why = spec == null ? "no puzzle assigned" : string.Join("\n", validation.Errors);
                Debug.LogError("Story panel " + panel.panelId + " cannot be played: " + why, panel);
                ShowBrokenPanel();
                return;
            }

            if (spec.Kind == StoryPanelKind.Predict)
            {
                _predictPuzzle = spec.CreatePredict();
                StartPredict();
            }
            else
            {
                _route = new RouteRound(spec.CreateRoute());
                ShowRouteBoard();
            }
            board.PlayIntro();
            if (confirmIcon != null) confirmIcon.sprite = _route != null ? ProceduralSprites.IconPlay : ProceduralSprites.IconCheck;
            if (clearIcon != null) clearIcon.sprite = ProceduralSprites.RotatorCounter;
            RefreshControls();

            // The very first panel nudges the player once; everywhere else the hint button is there if they want it.
            if (panel.showHints) StartCoroutine(DelayedHint());
        }

        public void Close()
        {
            if (!IsOpen || _busy) return;
            StopAllCoroutines();
            board.ClickFilter = null;
            board.ClearLaser();
            _open = false;
            StartCoroutine(Fade(false));
            Action closed = _onClosed;
            _onClosed = null;
            _panel = null;
            if (closed != null) closed();
        }

        /// <summary>A short fade (with a slight settle-in of the board) so panels glide in and out instead of popping.</summary>
        private IEnumerator Fade(bool fadeIn)
        {
            float seconds = fadeIn ? 0.16f : 0.12f;
            Transform boardTransform = board != null ? board.transform : null;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float f = Mathf.SmoothStep(0f, 1f, t / seconds);
                float a = fadeIn ? f : 1f - f;
                if (_group != null) _group.alpha = a;
                if (boardTransform != null) boardTransform.localScale = Vector3.one * Mathf.Lerp(0.96f, 1f, a);
                yield return null;
            }
            if (_group != null) _group.alpha = fadeIn ? 1f : 0f;
            if (boardTransform != null) boardTransform.localScale = Vector3.one;
            if (!fadeIn && !_open) root.SetActive(false);
        }

        private void Update()
        {
            if (!IsOpen) return;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) Confirm();
                if (keyboard.backspaceKey.wasPressedThisFrame) ClearOrReset();
            }
            RefreshControls();
        }

        // ------------------------------------------------------------------ setup

        private void StartPredict()
        {
            _predict = new PuzzleRound(_predictPuzzle);
            board.ClickFilter = null;
            board.Show(_predictPuzzle);
            board.SetSelection(_predict.Selection);
        }

        private void ShowRouteBoard()
        {
            board.Show(_route.Grid);
            board.ClickFilter = _route.CanRotate;
            board.SetTargets(_route.Puzzle.Targets);
            board.SetTappableBadges(_route.CanRotate);
        }

        private void ShowBrokenPanel()
        {
            _readOnly = true;
            board.ClearLaser();
            ShowFeedback(ProceduralSprites.IconCross, Theme.Red, false);
            confirmButton.gameObject.SetActive(false);
            clearButton.gameObject.SetActive(false);
            if (hintButton != null) hintButton.gameObject.SetActive(false);
            if (statusRoot != null) UiFactory.DestroyChildren(statusRoot);
        }

        /// <summary>A row of dots: one per panel in the set (solved ones lit), tinted with the wing's colour. One dot for a loose panel.</summary>
        private void BuildHeader(StoryPanel panel)
        {
            if (headerRoot == null) return;
            UiFactory.DestroyChildren(headerRoot);
            int total = panel.set != null && panel.set.Total > 0 ? panel.set.Total : 1;
            int solved = panel.set != null && panel.set.Total > 0 ? panel.set.SolvedCount(GameContext.Progress) : 0;
            BuildDotRow(headerRoot, total, 18f, 34f, i =>
            {
                bool lit = panel.set != null && i < solved;
                Color c = lit ? (panel.set != null ? panel.set.litColor : Theme.Green) : _wingTint;
                return new DotStyle { Sprite = lit || panel.set == null ? ProceduralSprites.Dot : ProceduralSprites.DotHollow, Color = lit || panel.set == null ? c : new Color(c.r, c.g, c.b, 0.7f) };
            });
        }

        // ------------------------------------------------------------------ input

        private void OnCellClicked(Pos cell)
        {
            if (!IsOpen || _busy || _readOnly) return;
            if (_route != null)
            {
                if (_route.Rotate(cell))
                {
                    board.GetCell(cell).RotateClockwise();
                    SoundPlayer.PlayTap();
                }
            }
            else if (_predict != null && _predict.Toggle(cell))
            {
                board.SetSelection(_predict.Selection);
            }
        }

        private void ClearOrReset()
        {
            if (!IsOpen || _busy || _readOnly) return;
            if (_route != null)
            {
                if (_route.Moves == 0) return;
                _route.Reset();
                ShowRouteBoard();
            }
            else if (_predict != null)
            {
                _predict.ClearSelection();
                board.SetSelection(_predict.Selection);
            }
        }

        private void Confirm()
        {
            if (!IsOpen || _busy || _readOnly) return;
            if (_route != null)
            {
                _busy = true;
                StartCoroutine(RouteShot(_route.Fire()));
            }
            else if (_predict != null && _predict.CanSubmit)
            {
                _busy = true;
                _attempts++;
                StartCoroutine(PredictAnswer(_predict.Submit()));
            }
        }

        // ------------------------------------------------------------------ flows

        private IEnumerator PredictAnswer(AnswerResult answer)
        {
            HideFeedback();
            yield return board.PlayLaser(answer);
            if (answer.IsCorrect)
            {
                yield return Solved();
                yield break;
            }

            ShowFeedback(ProceduralSprites.IconCross, Theme.Red, true);
            SoundPlayer.PlayAnswer(false);
            yield return WaitForTapOrSeconds(0.8f, 0.25f);
            HideFeedback();
            StartPredict();
            _busy = false;
        }

        private IEnumerator RouteShot(SimulationResult shot)
        {
            HideFeedback();
            yield return board.PlayShot(shot, _route.Puzzle.Targets);
            if (_route.IsSolved)
            {
                yield return Solved();
                yield break;
            }

            ShowFeedback(ProceduralSprites.IconCross, shot.IsValid ? Theme.Orange : Theme.Red, true);
            SoundPlayer.PlayAnswer(false);
            yield return WaitForTapOrSeconds(0.8f, 0.25f);
            HideFeedback();
            ShowRouteBoard();
            _busy = false;
        }

        private IEnumerator Solved()
        {
            ShowFeedback(ProceduralSprites.IconCheck, Theme.Green, true);
            SoundPlayer.PlayFanfare();
            _readOnly = true;
            StoryPanel panel = _panel;
            ResultWasReplay = panel.IsSolved;
            ResultChoice = _route != null ? _route.ChosenTarget : -1;
            ResultEffort = _route != null ? _route.Moves : _attempts;
            // Hold the payoff: the finished beam stays lit so the player can admire the path they made. Any click or key moves on.
            yield return WaitForTapOrSeconds(2.2f, 0.6f);
            _busy = false;
            Action<StoryPanel> solved = _onSolved;
            _onSolved = null;
            Close();
            if (solved != null) solved(panel);
        }

        // ------------------------------------------------------------------ wordless feedback

        private void ShowFeedback(Sprite sprite, Color color, bool animate)
        {
            if (feedbackIcon == null) return;
            feedbackIcon.sprite = sprite;
            feedbackIcon.color = color;
            feedbackIcon.enabled = true;
            if (animate) StartCoroutine(PopFeedback());
            else feedbackIcon.rectTransform.localScale = Vector3.one;
        }

        private void HideFeedback()
        {
            if (feedbackIcon == null) return;
            feedbackIcon.enabled = false;
            feedbackIcon.rectTransform.localScale = Vector3.one;
        }

        /// <summary>The tick or cross pops in with a little overshoot.</summary>
        private IEnumerator PopFeedback()
        {
            RectTransform rt = feedbackIcon.rectTransform;
            const float seconds = 0.22f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float f = t / seconds;
                float overshoot = 1f + 0.18f * Mathf.Sin(f * Mathf.PI);
                rt.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, Mathf.SmoothStep(0f, 1f, f)) * overshoot;
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        /// <summary>Waits <paramref name="seconds"/>, or until the player clicks or presses a key (ignored for the first <paramref name="minimum"/> seconds).</summary>
        private static IEnumerator WaitForTapOrSeconds(float seconds, float minimum)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                if (t > minimum && AnyPress()) yield break;
                yield return null;
            }
        }

        private static bool AnyPress()
        {
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))
                || (keyboard != null && keyboard.anyKey.wasPressedThisFrame);
        }

        private IEnumerator DelayedHint()
        {
            yield return new WaitForSeconds(0.6f);
            if (_open && !_busy) yield return PulseHint();
        }

        /// <summary>
        /// The wordless hint: the cells you can act on swell and settle twice. Predict: the entry (where the light starts).
        /// Route/Branch: every piece you can turn, and the exit marks you are aiming for.
        /// </summary>
        private IEnumerator PulseHint()
        {
            var cells = new List<Transform>();
            if (_route != null)
            {
                foreach (Pos p in RouteSolver.TappablePieces(_route.Grid)) AddCell(cells, p);
                foreach (Pos p in _route.Puzzle.Targets) AddCell(cells, p);
            }
            else if (_predictPuzzle != null)
            {
                AddCell(cells, _predictPuzzle.Grid.Entry);
            }
            if (cells.Count == 0) yield break;

            const float seconds = 0.9f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float swell = 1f + 0.22f * Mathf.Abs(Mathf.Sin(t / seconds * Mathf.PI * 2f));
                foreach (Transform cell in cells) if (cell != null) cell.localScale = Vector3.one * swell;
                yield return null;
            }
            foreach (Transform cell in cells) if (cell != null) cell.localScale = Vector3.one;
        }

        private void AddCell(List<Transform> cells, Pos p)
        {
            CellView view = board.GetCell(p);
            if (view != null) cells.Add(view.transform);
        }

        // ------------------------------------------------------------------ dots

        private struct DotStyle
        {
            public Sprite Sprite;
            public Color Color;
        }

        private static void BuildDotRow(RectTransform parent, int count, float size, float spacing, Func<int, DotStyle> style)
        {
            float width = (count - 1) * spacing;
            for (int i = 0; i < count; i++)
            {
                DotStyle s = style(i);
                RectTransform rt = UiFactory.Place(UiFactory.Create("Dot" + i, parent), new Vector2(0.5f, 0.5f), new Vector2(-width / 2f + i * spacing, 0f), new Vector2(size, size));
                UiFactory.AddImage(rt, s.Color, s.Sprite);
            }
        }

        /// <summary>Taps as dots against par (extra taps are orange), plus a gold star once you have solved it flawlessly.</summary>
        private void RefreshStatus()
        {
            if (statusRoot == null || _panel == null) return;
            int par = _route != null ? _route.Puzzle.Par : 0;
            int moves = _route != null ? _route.Moves : 0;
            bool flawless = _panel.Best > 0 && (_route != null ? _panel.Best <= par : _panel.Best == 1);
            string signature = (_route != null ? "r" : "p") + par + ":" + moves + ":" + (flawless ? 1 : 0) + ":" + (_panel.Best > 0 ? 1 : 0);
            if (signature == _statusSignature) return;
            _statusSignature = signature;

            UiFactory.DestroyChildren(statusRoot);
            int dots = _route != null ? Mathf.Max(par, moves) : 0;
            const float spacing = 34f;
            float width = (dots - 1) * spacing;
            if (dots > 0)
            {
                for (int i = 0; i < dots; i++)
                {
                    bool filled = i < moves;
                    Color c = i >= par ? Theme.Orange : Theme.Cyan;
                    RectTransform rt = UiFactory.Place(UiFactory.Create("Tap" + i, statusRoot), new Vector2(0.5f, 0.5f), new Vector2(-width / 2f + i * spacing - (flawless ? 20f : 0f), 0f), new Vector2(18f, 18f));
                    UiFactory.AddImage(rt, filled ? c : new Color(c.r, c.g, c.b, 0.55f), filled ? ProceduralSprites.Dot : ProceduralSprites.DotHollow);
                }
            }
            if (_panel.Best > 0)
            {
                float starX = dots > 0 ? width / 2f + 44f - (flawless ? 20f : 0f) : 0f;
                RectTransform star = UiFactory.Place(UiFactory.Create("Star", statusRoot), new Vector2(0.5f, 0.5f), new Vector2(starX, 0f), new Vector2(30f, 30f));
                UiFactory.AddImage(star, flawless ? Theme.Yellow : new Color(0.35f, 0.38f, 0.46f, 1f), ProceduralSprites.Star);
            }
        }

        private void RefreshControls()
        {
            if (!IsOpen || _panel == null) return;
            if (closeButton != null) closeButton.interactable = !_busy;
            if (hintButton != null) hintButton.interactable = !_busy && !_readOnly;
            bool interactive = !_busy && !_readOnly;

            if (_readOnly && _route == null && _predict == null) return; // a broken panel: the cross is already up

            if (_readOnly)
            {
                // Just solved; the screen is about to close.
                confirmButton.interactable = false;
                clearButton.interactable = false;
                return;
            }

            confirmButton.gameObject.SetActive(true);
            clearButton.gameObject.SetActive(true);
            if (_route != null)
            {
                confirmButton.interactable = interactive;
                clearButton.interactable = interactive && _route.Moves > 0;
            }
            else
            {
                confirmButton.interactable = interactive && _predict.CanSubmit;
                clearButton.interactable = interactive && _predict.Selection.Count > 0;
            }
            RefreshStatus();
        }
    }
}
