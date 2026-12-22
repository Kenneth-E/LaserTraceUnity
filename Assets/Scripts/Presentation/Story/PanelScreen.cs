using System;
using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The full-screen view of one story panel. Predict panels: pick the exit(s) and confirm; a wrong guess shows where the laser
    /// really went, then the panel resets for another try (no penalty, like The Witness). Route panels: turn pieces and fire.
    /// Solved panels can be reopened and replayed as often as you like: replaying never un-solves anything (except that a Branch
    /// panel re-routes the world to whichever exit you pick this time). Instruction text is hidden unless the panel asks for it or
    /// the player presses the ? button.
    /// </summary>
    public sealed class PanelScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private BoardView board;
        [SerializeField] private Text wingText;
        [SerializeField] private Text kindText;
        [SerializeField] private Text instructionText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Text confirmLabel;
        [SerializeField] private Button clearButton;
        [SerializeField] private Text clearLabel;
        [SerializeField] private Button closeButton;
        [Tooltip("Optional '?' button that shows or hides the instruction text.")]
        [SerializeField] private Button hintButton;

        private StoryPanel _panel;
        private Action<StoryPanel> _onSolved;
        private Action _onClosed;
        private Puzzle _predictPuzzle;
        private PuzzleRound _predict;
        private RouteRound _route;
        private bool _readOnly;
        private bool _busy;
        private bool _showHints;
        private int _attempts;
        private bool _open;
        private CanvasGroup _group;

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
            UiFactory.SetOnClick(confirmButton, Confirm);
            UiFactory.SetOnClick(clearButton, ClearOrReset);
            UiFactory.SetOnClick(closeButton, Close);
            UiFactory.SetOnClick(hintButton, () => { _showHints = !_showHints; });
            if (board != null) board.CellClicked += OnCellClicked;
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
            _showHints = panel.showHints;
            ResultChoice = -1;
            ResultEffort = 0;
            _open = true;
            StopAllCoroutines();
            root.SetActive(true);
            StartCoroutine(Fade(true));
            feedbackText.text = "";
            string header = string.IsNullOrEmpty(panel.wing) ? "" : panel.wing.ToUpperInvariant();
            if (panel.set != null && !string.IsNullOrEmpty(panel.set.title) && panel.set.Total > 0)
                header = panel.set.title.ToUpperInvariant() + "  " + panel.set.SolvedCount(GameContext.Progress) + "/" + panel.set.Total;
            wingText.text = header;

            StoryPanelSpec spec = panel.puzzle != null ? panel.puzzle.ToSpec() : null;
            StoryPanelValidation validation = spec != null ? spec.Validate() : null;
            kindText.text = spec == null ? "" : spec.Kind == StoryPanelKind.Predict ? "PREDICT" : spec.Kind == StoryPanelKind.Branch ? "BRANCH" : "ROUTE";

            if (spec == null || !validation.IsValid)
            {
                // Authoring mistake: say so plainly rather than failing silently.
                string why = spec == null ? "no puzzle assigned" : string.Join("\n", validation.Errors);
                Debug.LogError("Story panel " + panel.panelId + " cannot be played: " + why, panel);
                ShowBrokenPanel(why);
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
            RefreshControls();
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

        private void ShowBrokenPanel(string why)
        {
            _readOnly = true;
            _showHints = true;
            board.ClearLaser();
            instructionText.text = "THIS PANEL IS BROKEN\n" + why;
            statusText.text = "";
            confirmButton.gameObject.SetActive(false);
            clearButton.gameObject.SetActive(false);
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
            feedbackText.text = "";
            yield return board.PlayLaser(answer);
            if (answer.IsCorrect)
            {
                yield return Solved();
                yield break;
            }

            Feedback("NOT QUITE", Theme.Red);
            SoundPlayer.PlayAnswer(false);
            yield return new WaitForSeconds(1.4f);
            feedbackText.text = "";
            StartPredict();
            _busy = false;
        }

        private IEnumerator RouteShot(SimulationResult shot)
        {
            feedbackText.text = "";
            yield return board.PlayShot(shot, _route.Puzzle.Targets);
            if (_route.IsSolved)
            {
                yield return Solved();
                yield break;
            }

            Feedback(shot.IsValid ? "MISSED" : "LASER LOST", shot.IsValid ? Theme.Orange : Theme.Red);
            SoundPlayer.PlayAnswer(false);
            yield return new WaitForSeconds(1.2f);
            feedbackText.text = "";
            ShowRouteBoard();
            _busy = false;
        }

        private IEnumerator Solved()
        {
            Feedback("SOLVED", Theme.Green);
            SoundPlayer.PlayFanfare();
            _readOnly = true;
            StoryPanel panel = _panel;
            ResultWasReplay = panel.IsSolved;
            ResultChoice = _route != null ? _route.ChosenTarget : -1;
            ResultEffort = _route != null ? _route.Moves : _attempts;
            yield return new WaitForSeconds(0.9f);
            _busy = false;
            Action<StoryPanel> solved = _onSolved;
            _onSolved = null;
            Close();
            if (solved != null) solved(panel);
        }

        private void Feedback(string text, Color color)
        {
            feedbackText.text = text;
            feedbackText.color = color;
        }

        private void RefreshControls()
        {
            if (!IsOpen || _panel == null) return;
            if (closeButton != null) closeButton.interactable = !_busy;
            bool interactive = !_busy && !_readOnly;

            if (instructionText != null) instructionText.enabled = _showHints;
            if (kindText != null) kindText.enabled = _showHints;
            if (hintButton != null) hintButton.gameObject.SetActive(!(_readOnly && _route == null && _predict == null));

            if (_readOnly && _route == null && _predict == null) return; // a broken panel: the message is already up

            if (_readOnly)
            {
                // Just solved; the screen is about to close.
                confirmButton.interactable = false;
                clearButton.interactable = false;
                return;
            }

            string best = _panel.Best > 0 ? "     BEST " + _panel.Best : "";
            confirmButton.gameObject.SetActive(true);
            clearButton.gameObject.SetActive(true);
            if (_route != null)
            {
                int targets = _route.Puzzle.Targets.Count;
                confirmLabel.text = "FIRE";
                clearLabel.text = "RESET";
                if (_route.Puzzle.AnyTarget) instructionText.text = "Turn the pieces. Send the light to any orange mark. Each one leads somewhere different.";
                else instructionText.text = targets == 1 ? "Turn the pieces. Send the light to the orange mark." : "Turn the pieces. Send light to both orange marks.";
                statusText.text = "TAPS " + _route.Moves + "     SHOTS " + _route.Fires + best;
                confirmButton.interactable = interactive;
                clearButton.interactable = interactive && _route.Moves > 0;
            }
            else
            {
                int exits = _predictPuzzle.ExitCount;
                confirmLabel.text = "CONFIRM";
                clearLabel.text = "CLEAR";
                instructionText.text = exits == 1 ? "Where does the light leave?" : "The light splits. Where do both beams leave?";
                statusText.text = _panel.Best > 0 ? "BEST " + _panel.Best : "";
                confirmButton.interactable = interactive && _predict.CanSubmit;
                clearButton.interactable = interactive && _predict.Selection.Count > 0;
            }
        }
    }
}
