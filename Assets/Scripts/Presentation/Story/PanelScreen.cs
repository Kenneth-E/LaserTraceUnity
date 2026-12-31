using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The full-screen view of one story panel. Predict panels: pick the exit(s) and confirm (tick); a wrong guess shows where the
    /// laser really went, then resets for another try. Route and Branch panels: turn pieces and fire (play).
    ///
    /// Color-coded by game mode (<see cref="StoryPanel.ModeColor"/>: Predict = cyan, Route = amber-orange, Branch = violet),
    /// supports stepping directly between sequential panels in the same room without walking, and closes briskly when finishing a
    /// standalone or room-capstone panel.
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
        [Tooltip("Legacy hint button reference (permanently hidden).")]
        [SerializeField] private Button hintButton;
        [Tooltip("Big tick / cross shown over the board after a shot.")]
        [SerializeField] private Image feedbackIcon;
        [Tooltip("Row of dots at the top: the panel's set (or one dot), tinted with the wing/mode colour.")]
        [SerializeField] private RectTransform headerRoot;
        [Tooltip("Row of dots at the bottom: taps against par, and a star once you have solved it flawlessly.")]
        [SerializeField] private RectTransform statusRoot;

        private StoryWorld _world;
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
        private Color _modeTint = StoryPanel.PredictColor;

        private Button _prevPanelButton;
        private Button _nextPanelButton;
        private Button _demoButton;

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

        public void BindWorld(StoryWorld world)
        {
            _world = world;
        }

        private void Awake()
        {
            if (root != null)
            {
                _group = root.GetComponent<CanvasGroup>();
                if (_group == null) _group = root.AddComponent<CanvasGroup>();
                if (_panel == null) root.SetActive(false);
            }
            if (hintButton != null) hintButton.gameObject.SetActive(false);

            SetIcon(confirmButton, ProceduralSprites.IconCheck);
            SetIcon(clearButton, ProceduralSprites.RotatorCounter);
            SetIcon(closeButton, ProceduralSprites.IconCross);
            UiFactory.SetOnClick(confirmButton, Confirm);
            UiFactory.SetOnClick(clearButton, ClearOrReset);
            UiFactory.SetOnClick(closeButton, Close);
            EnsureSequenceNavButtons();
            EnsureDemoButton();
            if (board != null) board.CellClicked += OnCellClicked;
        }

        private void EnsureSequenceNavButtons()
        {
            if (root == null || _prevPanelButton != null) return;
            Transform parent = root.transform;
            _prevPanelButton = MakeSideNavButton(parent, "PrevPanelButton", new Vector2(-478f, 10f), 180f, () => StepSequence(-1));
            _nextPanelButton = MakeSideNavButton(parent, "NextPanelButton", new Vector2(478f, 10f), 0f, () => StepSequence(1));
        }

        private void EnsureDemoButton()
        {
            if (root == null || _demoButton != null) return;
            Text label;
            _demoButton = UiFactory.MakeButton(root.transform, "DemoButton", "", null, 20, Theme.ButtonGrey, new Vector2(0.5f, 0.5f), new Vector2(-900f, 500f), new Vector2(56f, 56f), out label);
            if (label != null) Destroy(label.gameObject);
            RectTransform iconRt = UiFactory.Place(UiFactory.Create("Icon", _demoButton.transform), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32f, 32f));
            UiFactory.AddImage(iconRt, Color.white, ProceduralSprites.IconHint);
            UiFactory.SetOnClick(_demoButton, () => ReplayDemo());
            _demoButton.gameObject.SetActive(false);
        }

        /// <summary>Plays the wordless demo for the open panel again (only for panels that introduce a mechanic).</summary>
        public void ReplayDemo()
        {
            if (!IsOpen || _busy || _readOnly || _panel == null || !StoryDemos.Has(_panel.panelId)) return;
            StartCoroutine(DemoRoutine(_panel));
        }

        /// <summary>
        /// Demonstrates the panel on its real board with the answer given: Predict panels light the right exit and fire the laser;
        /// Route/Branch panels tap the needed pieces, then fire. The board is then reset for the player.
        /// </summary>
        private IEnumerator DemoRoutine(StoryPanel panel)
        {
            _busy = true;
            HideFeedback();
            yield return new WaitForSecondsRealtime(0.55f);
            if (_panel != panel) yield break;

            if (_predictPuzzle != null && _route == null)
            {
                board.SetSelection(_predictPuzzle.Exits);
                SoundPlayer.PlayTick(true);
                yield return new WaitForSecondsRealtime(0.5f);
                yield return board.PlayLaser(new AnswerResult(true, _predictPuzzle.Exits, _predictPuzzle.Exits));
                yield return new WaitForSecondsRealtime(0.9f);
                if (_panel != panel) yield break;
                StartPredict();
            }
            else if (_route != null)
            {
                RoutePuzzle puzzle = _route.Puzzle;
                var demo = new RouteRound(puzzle);
                foreach (Pos p in puzzle.Scrambled)
                {
                    int guard = 0;
                    while (demo.Grid[p].Orientation != puzzle.Solution[p].Orientation && guard++ < 4)
                    {
                        if (!demo.Rotate(p)) break;
                        board.GetCell(p).RotateClockwise();
                        SoundPlayer.PlayTap();
                        yield return new WaitForSecondsRealtime(0.45f);
                    }
                }
                yield return new WaitForSecondsRealtime(0.3f);
                SimulationResult shot = demo.Fire();
                yield return board.PlayShot(shot, puzzle.Targets);
                yield return new WaitForSecondsRealtime(0.9f);
                if (_panel != panel) yield break;
                ShowRouteBoard();
            }
            _busy = false;
            _statusSignature = "";
            RefreshControls();
        }

        private static Button MakeSideNavButton(Transform parent, string name, Vector2 pos, float iconAngle, Action onClick)
        {
            Text label;
            Button btn = UiFactory.MakeButton(parent, name, "", null, 20, Theme.ButtonGrey, new Vector2(0.5f, 0.5f), pos, new Vector2(68f, 112f), out label);
            if (label != null) Destroy(label.gameObject);
            RectTransform iconRt = UiFactory.Place(UiFactory.Create("Icon", btn.transform), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36f, 36f));
            iconRt.localEulerAngles = new Vector3(0f, 0f, iconAngle);
            UiFactory.AddImage(iconRt, Color.white, ProceduralSprites.Arrow);
            UiFactory.SetOnClick(btn, () => onClick());
            return btn;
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
            EnsureSequenceNavButtons();
            if (hintButton != null) hintButton.gameObject.SetActive(false);

            bool alreadyOpen = _open;
            _onSolved = onSolved;
            _onClosed = onClosed;
            _open = true;
            StopAllCoroutines();
            root.SetActive(true);
            if (!alreadyOpen) StartCoroutine(Fade(true));
            else if (_group != null) _group.alpha = 1f;

            LoadPanelIntoView(panel);
        }

        private void LoadPanelIntoView(StoryPanel panel)
        {
            _panel = panel;
            _predict = null;
            _route = null;
            _busy = false;
            _readOnly = false;
            _attempts = 0;
            _statusSignature = "";
            ResultChoice = -1;
            ResultEffort = 0;
            HideFeedback();

            StoryRoom room = StoryRooms.At(panel.Position);
            _wingTint = room != null ? room.Tint : Theme.Cyan;
            _modeTint = panel.ModeColor;

            var outline = board != null ? board.GetComponent<Outline>() : null;
            if (outline != null) outline.effectColor = new Color(_modeTint.r, _modeTint.g, _modeTint.b, 0.80f);
            if (confirmButton != null && confirmButton.targetGraphic != null)
            {
                Color btnColor = panel.Kind == StoryPanelKind.Route
                    ? new Color(0.84f, 0.44f, 0.12f, 1f)
                    : (panel.Kind == StoryPanelKind.Branch
                        ? new Color(0.58f, 0.24f, 0.82f, 1f)
                        : new Color(0.12f, 0.62f, 0.78f, 1f));
                confirmButton.targetGraphic.color = btnColor;
            }

            BuildHeader(panel);
            if (board != null) board.BeamColor = Color.Lerp(Theme.Laser, _modeTint, 0.38f);

            StoryPanelSpec spec = panel.puzzle != null ? panel.puzzle.ToSpec() : null;
            StoryPanelValidation validation = spec != null ? spec.Validate() : null;
            if (spec == null || !validation.IsValid)
            {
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
            if (StoryDemos.Has(panel.panelId) && !panel.IsSolved && GameContext.Progress != null && !GameContext.Progress.HasSeenStoryDemo(panel.panelId))
            {
                GameContext.Progress.MarkStoryDemoSeen(panel.panelId);
                StartCoroutine(DemoRoutine(panel));
            }
            if (confirmIcon != null) confirmIcon.sprite = _route != null ? ProceduralSprites.IconPlay : ProceduralSprites.IconCheck;
            if (clearIcon != null) clearIcon.sprite = ProceduralSprites.RotatorCounter;
            RefreshControls();
        }

        private StoryPanel GetAdjacentPanel(int delta)
        {
            if (_panel == null) return null;
            if (_world != null) return _world.GetSequenceNeighbor(_panel, delta);

            // Fallback when opened without StoryWorld (e.g. direct preview tests): step within same-room StorySet members.
            if (_panel.set == null || _panel.set.members == null) return null;
            int idx = Array.IndexOf(_panel.set.members, _panel);
            if (idx < 0) return null;
            int next = idx + delta;
            if (next < 0 || next >= _panel.set.members.Length) return null;
            StoryPanel candidate = _panel.set.members[next];
            if (candidate == null || !candidate.IsPowered) return null;
            return StoryRooms.At(candidate.Position) == StoryRooms.At(_panel.Position) ? candidate : null;
        }

        private void StepSequence(int delta)
        {
            if (!IsOpen || _busy) return;
            StoryPanel target = GetAdjacentPanel(delta);
            if (target == null) return;
            SoundPlayer.PlayTick(true);
            if (_world != null) _world.MovePlayerNearPanel(target);
            LoadPanelIntoView(target);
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

        private IEnumerator Fade(bool fadeIn)
        {
            float seconds = fadeIn ? 0.14f : 0.10f;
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
            if (keyboard != null && !_busy)
            {
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) Confirm();
                else if (keyboard.backspaceKey.wasPressedThisFrame) ClearOrReset();
                else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame || keyboard.leftBracketKey.wasPressedThisFrame)
                    StepSequence(-1);
                else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame || keyboard.rightBracketKey.wasPressedThisFrame)
                    StepSequence(1);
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
            bool isBranch = _route.Puzzle.AnyTarget;
            board.SetTargets(_route.Puzzle.Targets, isBranch ? StoryPanel.BranchColor : StoryPanel.RouteColor, isBranch);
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
            if (_prevPanelButton != null) _prevPanelButton.gameObject.SetActive(false);
            if (_nextPanelButton != null) _nextPanelButton.gameObject.SetActive(false);
            if (statusRoot != null) UiFactory.DestroyChildren(statusRoot);
        }

        /// <summary>
        /// Header row: one dot per panel in the set, color-coded by each member's game mode (or solved green), with the current
        /// panel enlarged and clickable dots to jump straight between powered panels in the same room.
        /// </summary>
        private void BuildHeader(StoryPanel panel)
        {
            if (headerRoot == null) return;
            UiFactory.DestroyChildren(headerRoot);
            StoryPanel[] members = panel.set != null && panel.set.members != null && panel.set.members.Length > 0
                ? panel.set.members
                : new[] { panel };
            int total = members.Length;
            const float spacing = 36f;
            float width = (total - 1) * spacing;
            StoryRoom curRoom = StoryRooms.At(panel.Position);

            for (int i = 0; i < total; i++)
            {
                StoryPanel m = members[i];
                bool isCurrent = m == panel;
                bool solved = m != null && GameContext.Progress != null && GameContext.Progress.IsStorySolved(m.panelId);
                Color modeC = m != null ? m.ModeColor : _modeTint;
                Color dotColor = isCurrent ? modeC : (solved ? StoryPanel.SolvedColor : new Color(modeC.r, modeC.g, modeC.b, m != null && m.IsPowered ? 0.78f : 0.32f));
                float size = isCurrent ? 24f : 17f;

                RectTransform rt = UiFactory.Place(UiFactory.Create("Dot" + i, headerRoot), new Vector2(0.5f, 0.5f),
                    new Vector2(-width / 2f + i * spacing, 0f), new Vector2(size, size));
                Sprite sp = (solved || isCurrent) ? ProceduralSprites.Dot : ProceduralSprites.DotHollow;
                UiFactory.AddImage(rt, dotColor, sp);

                if (!isCurrent && m != null && m.IsPowered && StoryRooms.At(m.Position) == curRoom)
                {
                    var btn = rt.gameObject.AddComponent<Button>();
                    StoryPanel target = m;
                    UiFactory.SetOnClick(btn, () =>
                    {
                        if (!IsOpen || _busy) return;
                        SoundPlayer.PlayTick(true);
                        if (_world != null) _world.MovePlayerNearPanel(target);
                        LoadPanelIntoView(target);
                    });
                }
            }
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
            yield return WaitForTapOrSeconds(0.65f, 0.2f);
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
            yield return WaitForTapOrSeconds(0.65f, 0.2f);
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
            RefreshStatus(ResultEffort);

            // Snappy post-solve beat (0.55s, skippable after 0.15s) instead of the old 2.2s pause.
            yield return WaitForTapOrSeconds(0.55f, 0.15f);
            _busy = false;

            // Check if this first-time solve unlocks a direct next panel in the same room's sequence; if so, advance directly!
            // World-choice or set-capstone Branch panels (e.g. H1 or HB3) close instead of jumping to an unrelated set/alcove so the
            // player sees the newly powered door conduit sweep across the room.
            if (!ResultWasReplay && _world != null && _onSolved != null && _world.WillUnlockNextInRoom(panel))
            {
                Action<StoryPanel> notify = _onSolved;
                _onSolved = null;
                notify(panel);
                StoryPanel next = _world.NextUnsolvedInRoomSequence(panel);
                bool allowAdvance = panel.Kind != StoryPanelKind.Branch || (panel.set != null && next != null && next.set == panel.set);
                if (allowAdvance && next != null && next.IsPowered)
                {
                    _world.MovePlayerNearPanel(next);
                    _onSolved = notify;
                    LoadPanelIntoView(next);
                    yield break;
                }
                Close();
                yield break;
            }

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

        private IEnumerator PopFeedback()
        {
            RectTransform rt = feedbackIcon.rectTransform;
            const float seconds = 0.18f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float f = t / seconds;
                float overshoot = 1f + 0.18f * Mathf.Sin(f * Mathf.PI);
                rt.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, Mathf.SmoothStep(0f, 1f, f)) * overshoot;
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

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

        // ------------------------------------------------------------------ status dots

        private void RefreshStatus(int justSolvedEffort = 0)
        {
            if (statusRoot == null || _panel == null) return;
            int par = _route != null ? _route.Puzzle.Par : 0;
            int moves = _route != null ? _route.Moves : 0;
            int best = _panel.Best;
            if (justSolvedEffort > 0 && (best <= 0 || justSolvedEffort < best)) best = justSolvedEffort;
            bool hasBest = best > 0;
            bool flawless = hasBest && (_route != null ? best <= par : best == 1);
            int predictTargetCount = _predictPuzzle != null ? _predictPuzzle.ExitCount : 0;
            int predictPicked = _predict != null ? _predict.Selection.Count : 0;

            string signature = (_route != null ? "r" : "p") + par + ":" + moves + ":" + predictTargetCount + ":" + predictPicked + ":" + (flawless ? 1 : 0) + ":" + (hasBest ? 1 : 0);
            if (signature == _statusSignature) return;
            _statusSignature = signature;

            UiFactory.DestroyChildren(statusRoot);
            const float spacing = 34f;

            if (_route != null)
            {
                int dots = Mathf.Max(par, moves);
                float width = (dots - 1) * spacing;
                for (int i = 0; i < dots; i++)
                {
                    bool filled = i < moves;
                    Color c = i >= par ? Theme.Orange : _modeTint;
                    RectTransform rt = UiFactory.Place(UiFactory.Create("Tap" + i, statusRoot), new Vector2(0.5f, 0.5f),
                        new Vector2(-width / 2f + i * spacing - (hasBest ? 20f : 0f), 0f), new Vector2(18f, 18f));
                    UiFactory.AddImage(rt, filled ? c : new Color(c.r, c.g, c.b, 0.55f), filled ? ProceduralSprites.Dot : ProceduralSprites.DotHollow);
                }
                if (hasBest)
                {
                    float starX = dots > 0 ? width / 2f + 44f - 20f : 0f;
                    RectTransform star = UiFactory.Place(UiFactory.Create("Star", statusRoot), new Vector2(0.5f, 0.5f), new Vector2(starX, 0f), new Vector2(30f, 30f));
                    UiFactory.AddImage(star, flawless ? Theme.Yellow : new Color(0.35f, 0.38f, 0.46f, 1f), ProceduralSprites.Star);
                }
            }
            else if (predictTargetCount > 1)
            {
                // Multi-exit Predict (Splitters): show required exit slots so players see how many exits to select.
                float width = (predictTargetCount - 1) * spacing;
                for (int i = 0; i < predictTargetCount; i++)
                {
                    bool filled = i < predictPicked;
                    RectTransform rt = UiFactory.Place(UiFactory.Create("Pick" + i, statusRoot), new Vector2(0.5f, 0.5f),
                        new Vector2(-width / 2f + i * spacing, 0f), new Vector2(18f, 18f));
                    UiFactory.AddImage(rt, filled ? Theme.Yellow : new Color(_modeTint.r, _modeTint.g, _modeTint.b, 0.65f),
                        filled ? ProceduralSprites.Dot : ProceduralSprites.DotHollow);
                }
            }
            else if (hasBest)
            {
                RectTransform star = UiFactory.Place(UiFactory.Create("Star", statusRoot), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30f, 30f));
                UiFactory.AddImage(star, flawless ? Theme.Yellow : new Color(0.35f, 0.38f, 0.46f, 1f), ProceduralSprites.Star);
            }
        }

        private void RefreshControls()
        {
            if (!IsOpen || _panel == null) return;
            if (closeButton != null) closeButton.interactable = !_busy;
            if (_demoButton != null)
            {
                bool hasDemo = StoryDemos.Has(_panel.panelId);
                _demoButton.gameObject.SetActive(hasDemo);
                _demoButton.interactable = hasDemo && !_busy && !_readOnly;
            }
            if (hintButton != null) hintButton.gameObject.SetActive(false);

            StoryPanel prev = GetAdjacentPanel(-1);
            StoryPanel next = GetAdjacentPanel(1);
            if (_prevPanelButton != null)
            {
                _prevPanelButton.gameObject.SetActive(prev != null);
                _prevPanelButton.interactable = !_busy && prev != null;
            }
            if (_nextPanelButton != null)
            {
                _nextPanelButton.gameObject.SetActive(next != null);
                _nextPanelButton.interactable = !_busy && next != null;
            }

            bool interactive = !_busy && !_readOnly;
            if (_readOnly && _route == null && _predict == null) return;

            if (_readOnly)
            {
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
