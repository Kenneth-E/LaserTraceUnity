using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Runs one play session in the Game scene: a campaign level, a challenge run, a Route it puzzle or a Deduce it puzzle. Feeds input and the
    /// clock to the Core session and drives the board, HUD, feedback and result panel.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField] private BoardView board;

        [Header("HUD")]
        [SerializeField] private Text levelText;
        [SerializeField] private Text progressText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text timeText;
        [SerializeField] private Text streakText;
        [SerializeField] private Text instructionText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Text confirmLabel;
        [SerializeField] private Button clearButton;
        [SerializeField] private Text clearLabel;
        [SerializeField] private Button quitButton;
        [SerializeField] private Text quitLabel;
        [SerializeField] private Button soundButton;
        [SerializeField] private Text soundLabel;

        [Header("Result panel")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultLine1;
        [SerializeField] private Text resultLine2;
        [SerializeField] private Text resultLine3;
        [SerializeField] private RectTransform starsRoot;
        [SerializeField] private Button primaryButton;
        [SerializeField] private Text primaryLabel;
        [SerializeField] private Button secondaryButton;
        [SerializeField] private Text secondaryLabel;
        [SerializeField] private Button tertiaryButton;
        [SerializeField] private Text tertiaryLabel;

        private enum Phase
        {
            Playing,
            Animating,
            Result
        }

        private Phase _phase = Phase.Result;
        private GameMode _mode;
        private LevelSession _level;
        private ChallengeSession _challenge;
        private RouteRound _route;
        private int _routeLevel;
        private HiddenRound _hidden;
        private int _hiddenLevel;
        private string _hiddenNote;
        private bool _ready;

        private string _timeFlash;
        private float _timeFlashUntil;
        private Coroutine _streakPulse;

        // ------------------------------------------------------------------ lifecycle

        private void Start()
        {
            if (!GameContext.RequireInitialized()) return;

            _mode = GameContext.Mode;
            int seed = GameContext.NewSeed();
            try
            {
                switch (_mode)
                {
                    case GameMode.Challenge:
                        _challenge = new ChallengeSession(GameContext.Catalog, seed, GameContext.Progress);
                        break;
                    case GameMode.Route:
                        _routeLevel = GameContext.RouteLevel;
                        _route = new RouteRound(RouteGenerator.ForLevel(GameContext.Catalog, _routeLevel));
                        break;
                    case GameMode.Hidden:
                        _hiddenLevel = GameContext.HiddenLevel;
                        _hidden = new HiddenRound(HiddenGenerator.ForLevel(GameContext.Catalog, _hiddenLevel));
                        break;
                    default:
                        _level = new LevelSession(GameContext.Catalog, GameContext.CampaignLevel, seed, GameContext.Progress);
                        break;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                ExitToMenu(false);
                return;
            }

            board.CellClicked += OnCellClicked;
            UiFactory.SetOnClick(confirmButton, Confirm);
            UiFactory.SetOnClick(clearButton, ClearOrReset);
            UiFactory.SetOnClick(quitButton, Quit);
            UiFactory.SetOnClick(soundButton, SoundPlayer.Toggle);
            SoundPlayer.Changed += RefreshSoundLabel;
            RefreshSoundLabel();

            quitLabel.text = _mode == GameMode.Challenge ? "END RUN" : "QUIT";
            SetText(confirmLabel, _mode == GameMode.Route ? "FIRE" : _mode == GameMode.Hidden ? "SUBMIT" : "CONFIRM");
            SetText(clearLabel, _mode == GameMode.Route ? "RESET" : "CLEAR");
            SetText(streakText, "");

            resultPanel.SetActive(false);
            feedbackText.text = "";
            if (_mode == GameMode.Route) ShowRouteBoard();
            else if (_mode == GameMode.Hidden) ShowHiddenBoard(false);
            else LoadRound();
            _phase = Phase.Playing;
            _ready = true;
            RefreshHud();
        }

        private void OnDestroy()
        {
            SoundPlayer.Changed -= RefreshSoundLabel;
        }

        private void RefreshSoundLabel()
        {
            SetText(soundLabel, "SOUND: " + (SoundPlayer.Enabled ? "ON" : "OFF"));
        }

        private void Update()
        {
            if (!_ready) return;

            if (_phase != Phase.Result)
            {
                if (_mode == GameMode.Challenge) _challenge.Tick(Time.deltaTime);
                else if (_mode == GameMode.Campaign) _level.Tick(Time.deltaTime);
            }

            if (_mode == GameMode.Challenge && _challenge.IsGameOver && _phase == Phase.Playing) ShowChallengeOver();

            if (_mode == GameMode.Campaign && _phase == Phase.Playing && !_level.IsComplete)
                board.SetHint(_level.TutorialHint);

            HandleKeyboard();
            RefreshHud();
        }

        private void HandleKeyboard()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) Confirm();
            if (keyboard.backspaceKey.wasPressedThisFrame) ClearOrReset();
            if (keyboard.mKey.wasPressedThisFrame) SoundPlayer.Toggle();
            if (keyboard.escapeKey.wasPressedThisFrame) Quit();
        }

        // ------------------------------------------------------------------ campaign / challenge rounds

        private PuzzleRound Round
        {
            get { return _mode == GameMode.Challenge ? _challenge.Round : _level.Round; }
        }

        private void LoadRound()
        {
            board.ClickFilter = null;
            board.Show(Round.Puzzle);
            board.SetSelection(Round.Selection);
            feedbackText.text = "";
        }

        // ------------------------------------------------------------------ route rounds

        /// <summary>Draws the current Route it arrangement with its targets and tap badges.</summary>
        private void ShowRouteBoard()
        {
            board.Show(_route.Grid);
            board.ClickFilter = _route.CanRotate;
            board.SetTargets(_route.Puzzle.Targets);
            board.SetTappableBadges(_route.CanRotate);
        }

        // ------------------------------------------------------------------ hidden block rounds

        /// <summary>
        /// Draws the Deduce it board: the laser at the chosen start, covers over the hidden block (lifted where the player has
        /// made a guess), and the test log written on the edge cells. While a shot is still playing its own result is held back.
        /// </summary>
        private void ShowHiddenBoard(bool holdBackLatestTest)
        {
            board.Show(_hidden.ViewGrid);
            board.ClickFilter = p => _hidden.IsHidden(p) ? !_hidden.IsSolved : _hidden.CanTest(p);
            board.SetCovered(_hidden.Puzzle.HiddenCells);
            foreach (Pos p in _hidden.Puzzle.HiddenCells) board.SetGuess(p, _hidden.GuessAt(p));
            board.SetLabels(BuildTestLabels(holdBackLatestTest ? _hidden.Tests.Count - 1 : _hidden.Tests.Count));
        }

        private const string StartColour = "#40E6FF";
        private const string ExitColour = "#FFDB33";

        /// <summary>Numbers each test: cyan on the cell it started from, yellow on the cell(s) the laser left through (x = lost).</summary>
        private Dictionary<Pos, string> BuildTestLabels(int count)
        {
            var notes = new Dictionary<Pos, List<string>>();
            for (int i = 0; i < count; i++)
            {
                HiddenTest test = _hidden.Tests[i];
                AddNote(notes, test.Start, "<color=" + StartColour + ">" + (i + 1) + (test.IsValid ? "" : "x") + "</color>");
                foreach (Pos exit in test.Exits) AddNote(notes, exit, "<color=" + ExitColour + ">" + (i + 1) + "</color>");
            }
            var labels = new Dictionary<Pos, string>();
            foreach (KeyValuePair<Pos, List<string>> kv in notes) labels[kv.Key] = string.Join(" ", kv.Value);
            return labels;
        }

        private static void AddNote(Dictionary<Pos, List<string>> notes, Pos at, string note)
        {
            List<string> list;
            if (!notes.TryGetValue(at, out list))
            {
                list = new List<string>();
                notes[at] = list;
            }
            list.Add(note);
        }

        private void OnHiddenCellClicked(Pos cell)
        {
            if (_hidden.IsHidden(cell))
            {
                if (!_hidden.CycleGuess(cell)) return;
                _hiddenNote = null;
                board.SetGuess(cell, _hidden.GuessAt(cell));
                SoundPlayer.PlayTap();
                return;
            }

            if (!_hidden.CanTest(cell)) return;
            _hiddenNote = null;
            SimulationResult shot = _hidden.Test(cell);
            ShowHiddenBoard(true);
            _phase = Phase.Animating;
            StartCoroutine(HiddenShotRoutine(cell, shot));
        }

        // ------------------------------------------------------------------ input

        private void OnCellClicked(Pos cell)
        {
            if (_phase != Phase.Playing) return;

            if (_mode == GameMode.Hidden)
            {
                OnHiddenCellClicked(cell);
                return;
            }

            if (_mode == GameMode.Route)
            {
                if (_route.Rotate(cell))
                {
                    board.GetCell(cell).RotateClockwise();
                    SoundPlayer.PlayTap();
                }
                return;
            }

            bool changed = _mode == GameMode.Challenge ? _challenge.ToggleCell(cell) : _level.ToggleCell(cell);
            if (changed) board.SetSelection(Round.Selection);
        }

        private void ClearOrReset()
        {
            if (_phase != Phase.Playing) return;
            if (_mode == GameMode.Hidden)
            {
                if (_hidden.GuessedCount == 0) return;
                _hidden.ClearGuesses();
                _hiddenNote = null;
                ShowHiddenBoard(false);
                return;
            }
            if (_mode == GameMode.Route)
            {
                if (_route.Moves == 0) return;
                _route.Reset();
                ShowRouteBoard();
                return;
            }
            Round.ClearSelection();
            board.SetSelection(Round.Selection);
        }

        private void Confirm()
        {
            if (_phase != Phase.Playing) return;

            if (_mode == GameMode.Hidden)
            {
                if (!_hidden.CanSubmit) return;
                bool right = _hidden.Submit();
                _hiddenNote = null;
                _phase = Phase.Animating;
                StartCoroutine(HiddenAnswerRoutine(right));
                return;
            }

            if (_mode == GameMode.Route)
            {
                SimulationResult shot = _route.Fire();
                _phase = Phase.Animating;
                StartCoroutine(RouteShotRoutine(shot));
                return;
            }

            if (!(_mode == GameMode.Challenge ? _challenge.CanSubmit : _level.CanSubmit)) return;
            int multiplierBefore = _mode == GameMode.Challenge ? _challenge.CurrentMultiplier : 1;
            AnswerResult answer = _mode == GameMode.Challenge ? _challenge.Submit() : _level.Submit();
            _phase = Phase.Animating;
            board.SetHint(null);
            StartCoroutine(AnswerRoutine(answer, multiplierBefore));
        }

        private void Quit()
        {
            if (_phase == Phase.Animating) return;
            if (_mode == GameMode.Challenge)
            {
                if (_phase == Phase.Playing)
                {
                    _challenge.Quit();
                    ShowChallengeOver();
                }
            }
            else
            {
                ExitToMenu(true);
            }
        }

        private static void ExitToMenu(bool openLevelSelect)
        {
            GameContext.OpenLevelSelect = openLevelSelect;
            SceneManager.LoadScene(SceneNames.Menu);
        }

        // ------------------------------------------------------------------ answer flow (campaign / challenge)

        private IEnumerator AnswerRoutine(AnswerResult answer, int multiplierBefore)
        {
            feedbackText.text = "";
            // The beam plays first; the verdict lands when it arrives (anticipation, then payoff).
            yield return board.PlayLaser(answer);


            if (_mode == GameMode.Challenge)
            {
                feedbackText.text = answer.IsCorrect ? "+" + _challenge.LastPoints : "INCORRECT";
                FlashTime(_challenge.LastTimeChange);
                if (answer.IsCorrect && _challenge.CurrentMultiplier > multiplierBefore)
                {
                    // Reached a new multiplier: make it an event.
                    SoundPlayer.PlayFanfare();
                    PulseStreak();
                }
                else
                {
                    SoundPlayer.PlayAnswer(answer.IsCorrect);
                }
            }
            else
            {
                feedbackText.text = answer.IsCorrect ? "CORRECT" : "INCORRECT";
                SoundPlayer.PlayAnswer(answer.IsCorrect);
            }
            feedbackText.color = answer.IsCorrect ? Theme.Green : Theme.Red;

            yield return new WaitForSeconds(1.0f);
            feedbackText.text = "";

            if (_mode == GameMode.Challenge)
            {
                if (_challenge.IsGameOver)
                {
                    ShowChallengeOver();
                    yield break;
                }
                _challenge.Advance();
                LoadRound();
                _phase = Phase.Playing;
            }
            else if (_level.Advance())
            {
                LoadRound();
                _phase = Phase.Playing;
            }
            else
            {
                ShowLevelComplete();
            }
        }

        // ------------------------------------------------------------------ shot flow (route)

        private IEnumerator RouteShotRoutine(SimulationResult shot)
        {
            feedbackText.text = "";
            yield return board.PlayShot(shot, _route.Puzzle.Targets);

            if (_route.IsSolved)
            {
                feedbackText.text = "ROUTED!";
                feedbackText.color = Theme.Green;
                SoundPlayer.PlayFanfare();
                yield return new WaitForSeconds(0.9f);
                ShowRouteComplete();
                yield break;
            }

            feedbackText.text = shot.IsValid ? "MISSED" : "LASER LOST";
            feedbackText.color = shot.IsValid ? Theme.Orange : Theme.Red;
            SoundPlayer.PlayAnswer(false);
            yield return new WaitForSeconds(1.2f);
            feedbackText.text = "";

            // Rebuild the board so anything the shot changed (rotator turns, lit bumpers) goes back to the player's arrangement.
            ShowRouteBoard();
            _phase = Phase.Playing;
        }

        // ------------------------------------------------------------------ shot flow (deduce it)

        private IEnumerator HiddenShotRoutine(Pos start, SimulationResult shot)
        {
            feedbackText.text = "";
            yield return board.PlayHiddenShot(start, shot);

            if (!shot.IsValid)
            {
                feedbackText.text = "LASER LOST";
                feedbackText.color = Theme.Red;
                SoundPlayer.PlayAnswer(false);
            }
            yield return new WaitForSeconds(shot.IsValid ? 0.7f : 1.2f);
            feedbackText.text = "";

            // Rebuild so anything the shot changed goes back, the guesses show again, and the new result joins the log.
            ShowHiddenBoard(false);
            _phase = Phase.Playing;
        }

        private IEnumerator HiddenAnswerRoutine(bool right)
        {
            board.SetCoverAll(true);
            if (right)
            {
                feedbackText.text = "DEDUCED!";
                feedbackText.color = Theme.Green;
                SoundPlayer.PlayFanfare();
                board.Show(_hidden.RevealedGrid);
                board.ClickFilter = p => false;
                board.SetLabels(BuildTestLabels(_hidden.Tests.Count));
                yield return new WaitForSeconds(1.4f);
                ShowHiddenComplete();
                yield break;
            }

            feedbackText.text = "NOT QUITE";
            feedbackText.color = Theme.Orange;
            SoundPlayer.PlayAnswer(false);
            int starts = _hidden.Puzzle.Starts.Count;
            _hiddenNote = "Your guess sends the laser the wrong way from " + _hidden.LastMismatches + " of " + starts + " start cells.";
            yield return new WaitForSeconds(1.2f);
            feedbackText.text = "";
            ShowHiddenBoard(false);
            _phase = Phase.Playing;
        }

        // ------------------------------------------------------------------ HUD

        private void RefreshHud()
        {
            bool playing = _phase == Phase.Playing;

            switch (_mode)
            {
                case GameMode.Hidden:
                {
                    int par = _hidden.Puzzle.Par;
                    levelText.text = "DEDUCE " + _hiddenLevel;
                    progressText.text = "PAR " + par + (par == 1 ? " SHOT" : " SHOTS");
                    scoreText.text = "SHOTS " + _hidden.Tests.Count;
                    scoreText.color = _hidden.Tests.Count > par ? Theme.Orange : Theme.White;
                    timeText.text = "GUESSES " + _hidden.Submissions;
                    timeText.color = Theme.White;
                    instructionText.text = _hiddenNote ?? "Tap an edge cell to fire the laser from there. Tap the ? blocks to guess what is hidden, then SUBMIT.";
                    confirmButton.interactable = playing && _hidden.CanSubmit;
                    clearButton.interactable = playing && _hidden.GuessedCount > 0;
                    break;
                }

                case GameMode.Route:
                {
                    int targets = _route.Puzzle.Targets.Count;
                    levelText.text = "ROUTE " + _routeLevel;
                    progressText.text = "PAR " + _route.Puzzle.Par + (_route.Puzzle.Par == 1 ? " TAP" : " TAPS");
                    scoreText.text = "TAPS " + _route.Moves;
                    scoreText.color = _route.Moves > _route.Puzzle.Par ? Theme.Orange : Theme.White;
                    timeText.text = "SHOTS " + _route.Fires;
                    timeText.color = Theme.White;
                    instructionText.text = "Tap pieces to rotate them, then FIRE. Steer the laser into " +
                                           (targets == 1 ? "the orange target." : "both orange targets.");
                    confirmButton.interactable = playing;
                    clearButton.interactable = playing && _route.Moves > 0;
                    break;
                }

                case GameMode.Challenge:
                {
                    levelText.text = "CHALLENGE";
                    progressText.text = "LEVEL " + _challenge.ChallengeLevel;
                    scoreText.text = "SCORE " + _challenge.Score;
                    scoreText.color = Theme.White;
                    timeText.text = "TIME LEFT " + _challenge.TimeRemaining + CurrentTimeFlash();
                    timeText.color = _challenge.TimeRemaining <= 10 ? Theme.Red : Theme.White;
                    if (streakText != null)
                    {
                        int mult = _challenge.CurrentMultiplier;
                        streakText.text = "STREAK " + _challenge.Streak + "   x" + mult;
                        streakText.color = mult >= 4 ? Theme.Orange : mult >= 2 ? Theme.Yellow : Theme.Grey;
                    }
                    RefreshAnswerInstructions(playing);
                    break;
                }

                default:
                {
                    levelText.text = "LEVEL " + _level.LevelIndex;
                    progressText.text = "PUZZLE " + (_level.SubLevelIndex + 1) + " / " + _level.SubLevelCount;
                    scoreText.text = "SCORE " + _level.Score;
                    scoreText.color = Theme.White;
                    timeText.text = "TIME " + _level.ElapsedSeconds + "s";
                    timeText.color = Theme.White;
                    RefreshAnswerInstructions(playing);
                    break;
                }
            }

            quitButton.interactable = _phase != Phase.Animating;
        }

        private void RefreshAnswerInstructions(bool playing)
        {
            PuzzleRound round = Round;
            int exits = round.Puzzle.ExitCount;
            instructionText.text = exits == 1
                ? "Click the edge cell where the laser leaves the board."
                : "The beam splits! Select all " + exits + " exits (" + round.Selection.Count + "/" + exits + ").";
            confirmButton.interactable = playing && round.CanSubmit;
            clearButton.interactable = playing && round.Selection.Count > 0;
        }

        /// <summary>Shows "+5" / "-5" next to the challenge clock for a moment.</summary>
        private void FlashTime(int change)
        {
            if (change == 0) return;
            _timeFlash = change > 0 ? "  (+" + change + ")" : "  (" + change + ")";
            _timeFlashUntil = Time.unscaledTime + 1.6f;
        }

        private string CurrentTimeFlash()
        {
            return _timeFlash != null && Time.unscaledTime < _timeFlashUntil ? _timeFlash : "";
        }

        private void PulseStreak()
        {
            if (streakText == null) return;
            if (_streakPulse != null) StopCoroutine(_streakPulse);
            _streakPulse = StartCoroutine(PulseRoutine(streakText.rectTransform));
        }

        private static IEnumerator PulseRoutine(RectTransform rt)
        {
            const float seconds = 0.5f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = t / seconds;
                rt.localScale = Vector3.one * (1f + 0.5f * Mathf.Sin(f * Mathf.PI));
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ results

        private void ShowLevelComplete()
        {
            _phase = Phase.Result;
            LevelResult result = _level.Result;
            LevelCompletion completion = _level.Completion;
            GameProgress progress = GameContext.Progress;

            resultPanel.SetActive(true);
            resultTitle.text = "LEVEL COMPLETE";
            resultTitle.color = Theme.Green;
            resultLine1.text = "SCORE " + result.Score + (completion != null && completion.IsNewBestScore ? "   NEW BEST!" : "");
            resultLine2.text = "CORRECT " + result.CorrectAnswers + " / " + result.TotalSubLevels + "     TIME " + result.ElapsedSeconds + "s   (BONUS " + result.TimeBonus + ")";
            resultLine3.text = completion != null && completion.NewlyUnlockedLevel > 0 && GameContext.Catalog.HasLevel(completion.NewlyUnlockedLevel)
                ? "LEVEL " + completion.NewlyUnlockedLevel + " UNLOCKED"
                : "";
            UiFactory.BuildStars(starsRoot, result.Stars, 96f, 24f);

            int next = _level.LevelIndex + 1;
            bool hasNext = progress.IsLevelUnlocked(next);
            SetButton(primaryButton, primaryLabel, "NEXT LEVEL", Theme.ButtonGreen, hasNext, () => PlayLevel(next));
            SetButton(secondaryButton, secondaryLabel, "REPLAY", Theme.ButtonBlue, true, () => PlayLevel(_level.LevelIndex));
            SetButton(tertiaryButton, tertiaryLabel, "LEVEL SELECT", Theme.ButtonGrey, true, () => ExitToMenu(true));
        }

        private void ShowChallengeOver()
        {
            _phase = Phase.Result;
            ChallengeResult result = _challenge.Result;
            ProgressData data = GameContext.Progress.Data;

            resultPanel.SetActive(true);
            resultTitle.text = "TIME UP";
            resultTitle.color = Theme.Orange;
            resultLine1.text = "SCORE " + result.Score + (_challenge.IsNewHighScore ? "   NEW HIGH SCORE!" : "");
            resultLine2.text = "CORRECT " + result.CorrectAnswers + "   INCORRECT " + result.IncorrectAnswers + "   BEST STREAK " + result.BestStreak;
            resultLine3.text = "REACHED LEVEL " + result.LevelReached + "     BEST " + data.ChallengeHighScore;
            UiFactory.DestroyChildren(starsRoot);

            SetButton(primaryButton, primaryLabel, "PLAY AGAIN", Theme.ButtonGreen, true, () =>
            {
                GameContext.StartChallenge();
                SceneManager.LoadScene(SceneNames.Game);
            });
            SetButton(secondaryButton, secondaryLabel, "", Theme.ButtonGrey, false, null);
            SetButton(tertiaryButton, tertiaryLabel, "MAIN MENU", Theme.ButtonGrey, true, () => ExitToMenu(false));
        }

        private void ShowRouteComplete()
        {
            _phase = Phase.Result;
            GameProgress progress = GameContext.Progress;
            int stars = _route.Stars;
            bool firstSolve = progress.GetRouteStars(_routeLevel) == 0;
            bool improved = progress.RecordRouteResult(_routeLevel, stars);

            resultPanel.SetActive(true);
            resultTitle.text = "ROUTED!";
            resultTitle.color = Theme.Green;
            resultLine1.text = "SHOTS " + _route.Fires + "     TAPS " + _route.Moves + " (PAR " + _route.Puzzle.Par + ")" +
                               (improved && !firstSolve ? "   NEW BEST!" : "");
            resultLine2.text = "3 STARS: FIRST SHOT IN PAR     2 STARS: WITHIN " + RouteScoring.TwoStarFires + " SHOTS";
            int next = _routeLevel + 1;
            bool hasNext = progress.IsRouteLevelUnlocked(next);
            resultLine3.text = firstSolve && GameContext.Catalog.HasRouteLevel(next) ? "ROUTE " + next + " UNLOCKED" : "";
            UiFactory.BuildStars(starsRoot, stars, 96f, 24f);

            SetButton(primaryButton, primaryLabel, "NEXT ROUTE", Theme.ButtonGreen, hasNext, () => PlayRoute(next));
            SetButton(secondaryButton, secondaryLabel, "RETRY", Theme.ButtonBlue, true, () => PlayRoute(_routeLevel));
            SetButton(tertiaryButton, tertiaryLabel, "ROUTE SELECT", Theme.ButtonGrey, true, () => ExitToMenu(true));
        }

        private void ShowHiddenComplete()
        {
            _phase = Phase.Result;
            GameProgress progress = GameContext.Progress;
            int stars = _hidden.Stars;
            bool firstSolve = progress.GetHiddenStars(_hiddenLevel) == 0;
            bool improved = progress.RecordHiddenResult(_hiddenLevel, stars);

            resultPanel.SetActive(true);
            resultTitle.text = "DEDUCED!";
            resultTitle.color = Theme.Green;
            resultLine1.text = "SHOTS " + _hidden.Tests.Count + " (PAR " + _hidden.Puzzle.Par + ")     GUESSES " + _hidden.Submissions +
                               (improved && !firstSolve ? "   NEW BEST!" : "");
            resultLine2.text = "3 STARS: FIRST GUESS IN PAR     2 STARS: WITHIN " + HiddenScoring.TwoStarSubmissions + " GUESSES";
            int next = _hiddenLevel + 1;
            bool hasNext = progress.IsHiddenLevelUnlocked(next);
            resultLine3.text = firstSolve && GameContext.Catalog.HasHiddenLevel(next) ? "DEDUCE " + next + " UNLOCKED" : "";
            UiFactory.BuildStars(starsRoot, stars, 96f, 24f);

            SetButton(primaryButton, primaryLabel, "NEXT LEVEL", Theme.ButtonGreen, hasNext, () => PlayHidden(next));
            SetButton(secondaryButton, secondaryLabel, "RETRY", Theme.ButtonBlue, true, () => PlayHidden(_hiddenLevel));
            SetButton(tertiaryButton, tertiaryLabel, "LEVEL SELECT", Theme.ButtonGrey, true, () => ExitToMenu(true));
        }

        private static void PlayHidden(int level)
        {
            GameContext.StartHidden(level);
            SceneManager.LoadScene(SceneNames.Game);
        }

        private static void PlayLevel(int level)
        {
            GameContext.StartCampaign(level);
            SceneManager.LoadScene(SceneNames.Game);
        }

        private static void PlayRoute(int level)
        {
            GameContext.StartRoute(level);
            SceneManager.LoadScene(SceneNames.Game);
        }

        private static void SetButton(Button button, Text label, string text, Color color, bool visible, UnityAction onClick)
        {
            button.gameObject.SetActive(visible);
            if (!visible) return;
            label.text = text;
            button.targetGraphic.color = color;
            UiFactory.SetOnClick(button, onClick);
        }

        private static void SetText(Text label, string text)
        {
            if (label != null) label.text = text;
        }
    }
}
