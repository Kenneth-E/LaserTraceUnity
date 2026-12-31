using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Facility-focused main menu:
    ///  - Home screen (<see cref="mainPanel"/>): Continue, New Game, Archive, Quit (no subtitle slogan).
    ///  - Archive screen (<see cref="archivePanel"/>): Campaign, Route It, Challenge, Deduce It, Unlock All, Back.
    ///  - Level select (<see cref="levelSelectPanel"/>): serves Campaign, Route It, and Deduce It, returning to Archive on Back.
    /// </summary>
    public sealed class MenuController : MonoBehaviour
    {
        [Header("Home panel (Facility focus)")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueButtonLabel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Text newGameButtonLabel;
        [SerializeField] private Button archiveButton;
        [Tooltip("Legacy alias for New Game if running against an un-rebuilt Menu scene.")]
        [SerializeField] private Button storyButton;
        [SerializeField] private Text storyButtonLabel;
        [SerializeField] private Button quitButton;
        [Tooltip("Opens Panel Studio, the level editor (only visible inside the Unity Editor).")]
        [SerializeField] private Button levelEditorButton;
        [SerializeField] private Button soundButton;
        [SerializeField] private Text soundLabel;

        [Header("Archive panel (non-Facility modes)")]
        [SerializeField] private GameObject archivePanel;
        [SerializeField] private Button campaignButton;
        [SerializeField] private Button routeButton;
        [SerializeField] private Button hiddenButton;
        [SerializeField] private Button challengeButton;
        [SerializeField] private Button unlockAllButton;
        [SerializeField] private Text unlockAllLabel;
        [SerializeField] private Text challengeBestText;
        [SerializeField] private Button archiveBackButton;

        [Header("Level select panel")]
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private Text levelSelectTitle;
        [SerializeField] private RectTransform levelContainer;
        [SerializeField] private Text setText;
        [SerializeField] private Text starsText;
        [SerializeField] private Text hintText;
        [SerializeField] private Button previousSetButton;
        [SerializeField] private Button nextSetButton;
        [SerializeField] private Button backButton;

        [SerializeField] private Font font;

        private int _currentSet;
        private enum SelectKind
        {
            Campaign,
            Route,
            Hidden
        }

        private SelectKind _kind;

        private void Start()
        {
            if (!GameContext.RequireInitialized()) return;

            EnsureUpgradedMenuLayout();

            UiFactory.SetOnClick(continueButton, ContinueStory);
            UiFactory.SetOnClick(newGameButton, StartNewStoryGame);
            UiFactory.SetOnClick(archiveButton, ShowArchive);
            UiFactory.SetOnClick(archiveBackButton, ShowMain);

            UiFactory.SetOnClick(campaignButton, () => ShowLevelSelect(SelectKind.Campaign, FirstOpenCampaignSet()));
            UiFactory.SetOnClick(routeButton, () => ShowLevelSelect(SelectKind.Route, FirstOpenRouteSet()));
            UiFactory.SetOnClick(hiddenButton, () => ShowLevelSelect(SelectKind.Hidden, FirstOpenHiddenSet()));
            UiFactory.SetOnClick(challengeButton, StartChallenge);
            UiFactory.SetOnClick(quitButton, Quit);
            ConfigureLevelEditorButton();
            ConfigurePlaceButton();
            UiFactory.SetOnClick(unlockAllButton, ToggleUnlockAll);
            UiFactory.SetOnClick(soundButton, SoundPlayer.Toggle);
            SoundPlayer.Changed += RefreshSoundLabel;
            RefreshSoundLabel();
            UiFactory.SetOnClick(previousSetButton, () => ShowLevelSelect(_kind, _currentSet - 1));
            UiFactory.SetOnClick(nextSetButton, () => ShowLevelSelect(_kind, _currentSet + 1));
            UiFactory.SetOnClick(backButton, ShowArchive);

            if (routeButton != null && GameContext.Catalog.RouteLevelCount == 0) routeButton.gameObject.SetActive(false);
            if (hiddenButton != null && GameContext.Catalog.HiddenLevelCount == 0) hiddenButton.gameObject.SetActive(false);

#if UNITY_WEBGL
            if (quitButton != null) quitButton.gameObject.SetActive(false);
#endif

            if (GameContext.OpenLevelSelect)
            {
                GameContext.OpenLevelSelect = false;
                if (GameContext.Mode == GameMode.Route)
                    ShowLevelSelect(SelectKind.Route, (GameContext.RouteLevel - 1) / GameContext.Progress.Rules.LevelsPerSet);
                else if (GameContext.Mode == GameMode.Hidden)
                    ShowLevelSelect(SelectKind.Hidden, (GameContext.HiddenLevel - 1) / GameContext.Progress.Rules.LevelsPerSet);
                else
                    ShowLevelSelect(SelectKind.Campaign, GameContext.Progress.SetOfLevel(GameContext.CampaignLevel));
            }
            else
            {
                ShowMain();
            }
        }

        /// <summary>
        /// Dynamically upgrades legacy pre-rebuild Menu scenes at runtime if <see cref="archivePanel"/> has not been baked yet,
        /// so the simplified Home + Archive layout works immediately even before running Build MVP Scenes.
        /// </summary>
        private void EnsureUpgradedMenuLayout()
        {
            if (mainPanel != null)
            {
                Transform subtitle = mainPanel.transform.Find("Subtitle");
                if (subtitle != null) subtitle.gameObject.SetActive(false);
            }

            if (archivePanel != null && continueButton != null && newGameButton != null && archiveButton != null) return;
            if (mainPanel == null) return;

            Font f = font != null ? font : UiFactory.FallbackFont();
            var center = new Vector2(0.5f, 0.5f);
            Transform canvasRoot = mainPanel.transform.parent;

            // Create ArchivePanel and move arcade mode controls onto it.
            RectTransform archRt = UiFactory.Stretch(UiFactory.Create("ArchivePanel", canvasRoot));
            archivePanel = archRt.gameObject;
            Text archTitle = UiFactory.Label(archRt, "Title", "ARCHIVE", 110, Theme.Yellow, f, center, new Vector2(0f, 340f), new Vector2(1400f, 150f));
            UiFactory.AddGlow(archTitle, new Color(1f, 0.5f, 0.1f, 0.7f));

            MoveToArchive(campaignButton, archRt, new Vector2(-185f, 95f), new Vector2(340f, 92f));
            MoveToArchive(routeButton, archRt, new Vector2(185f, 95f), new Vector2(340f, 92f));
            MoveToArchive(challengeButton, archRt, new Vector2(-185f, -20f), new Vector2(340f, 92f));
            MoveToArchive(hiddenButton, archRt, new Vector2(185f, -20f), new Vector2(340f, 92f));
            if (challengeBestText != null)
            {
                challengeBestText.transform.SetParent(archRt, false);
                ((RectTransform)challengeBestText.transform).anchoredPosition = new Vector2(0f, -125f);
            }
            if (unlockAllButton != null)
            {
                unlockAllButton.transform.SetParent(archRt, false);
                var urt = (RectTransform)unlockAllButton.transform;
                urt.anchorMin = urt.anchorMax = urt.pivot = center;
                urt.anchoredPosition = new Vector2(0f, -205f);
                urt.sizeDelta = new Vector2(540f, 68f);
            }
            Text backLbl;
            archiveBackButton = UiFactory.MakeButton(archRt, "ArchiveBackButton", "BACK", f, 44, Theme.ButtonRed, center, new Vector2(0f, -330f), new Vector2(420f, 92f), out backLbl);

            // Repurpose / create Continue, New Game, Archive, and reposition Quit on MainPanel.
            RectTransform mainRt = (RectTransform)mainPanel.transform;
            if (storyButton != null) storyButton.gameObject.SetActive(false);

            continueButton = UiFactory.MakeButton(mainRt, "ContinueButton", "CONTINUE", f, 46, Theme.ButtonGreen, center, new Vector2(0f, 85f), new Vector2(560f, 94f), out continueButtonLabel);
            newGameButton = UiFactory.MakeButton(mainRt, "NewGameButton", "NEW GAME", f, 46, Theme.ButtonBlue, center, new Vector2(0f, -25f), new Vector2(560f, 94f), out newGameButtonLabel);
            Text archBtnLbl;
            archiveButton = UiFactory.MakeButton(mainRt, "ArchiveButton", "ARCHIVE", f, 40, new Color(0.32f, 0.24f, 0.58f, 1f), center, new Vector2(0f, -135f), new Vector2(560f, 86f), out archBtnLbl);

            if (quitButton != null)
            {
                var qrt = (RectTransform)quitButton.transform;
                qrt.anchoredPosition = new Vector2(0f, -240f);
                qrt.sizeDelta = new Vector2(560f, 78f);
            }
            archivePanel.SetActive(false);
        }

        private static void MoveToArchive(Button btn, RectTransform archiveRoot, Vector2 pos, Vector2 size)
        {
            if (btn == null) return;
            btn.transform.SetParent(archiveRoot, false);
            var rt = (RectTransform)btn.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private void OnDestroy()
        {
            SoundPlayer.Changed -= RefreshSoundLabel;
        }

        private void RefreshSoundLabel()
        {
            if (soundLabel != null) soundLabel.text = "SOUND: " + (SoundPlayer.Enabled ? "ON" : "OFF");
        }

        private void Update()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (levelSelectPanel != null && levelSelectPanel.activeSelf) ShowArchive();
                else if (archivePanel != null && archivePanel.activeSelf) ShowMain();
            }
            if (keyboard.mKey.wasPressedThisFrame) SoundPlayer.Toggle();
        }

        // ------------------------------------------------------------------ main & archive

        private void ShowMain()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (archivePanel != null) archivePanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            RefreshMain();
        }

        private void ShowArchive()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (archivePanel != null) archivePanel.SetActive(true);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            RefreshArchive();
        }

        private void RefreshMain()
        {
            bool hasStory = GameContext.Progress.HasStory;
            if (continueButton != null)
            {
                continueButton.interactable = hasStory;
                if (continueButton.targetGraphic != null)
                    continueButton.targetGraphic.color = hasStory ? Theme.ButtonGreen : Theme.ButtonGrey;
            }
            if (continueButtonLabel != null)
                continueButtonLabel.color = hasStory ? Color.white : Theme.Grey;
            if (newGameButton != null && newGameButton.targetGraphic != null)
                newGameButton.targetGraphic.color = hasStory ? Theme.ButtonBlue : Theme.ButtonGreen;
        }

        private void RefreshArchive()
        {
            ProgressData data = GameContext.Progress.Data;
            if (challengeBestText != null)
            {
                challengeBestText.text = data.ChallengeHighScore > 0
                    ? "CHALLENGE BEST: " + data.ChallengeHighScore + (data.ChallengeBestStreak > 0 ? "   BEST STREAK: " + data.ChallengeBestStreak : "")
                    : "";
            }
            if (unlockAllLabel != null)
                unlockAllLabel.text = "UNLOCK ALL LEVELS: " + (GameContext.Progress.UnlockAllLevels ? "ON" : "OFF");
        }

        private static void ContinueStory()
        {
            if (!GameContext.Progress.HasStory) return;
            SceneManager.LoadScene(SceneNames.Facility);
        }

        private static void StartNewStoryGame()
        {
            GameContext.Progress.StartNewStory();
            SceneManager.LoadScene(SceneNames.Facility);
        }

        private void ToggleUnlockAll()
        {
            GameContext.Progress.UnlockAllLevels = !GameContext.Progress.UnlockAllLevels;
            RefreshArchive();
        }

        private static void StartChallenge()
        {
            GameContext.StartChallenge();
            SceneManager.LoadScene(SceneNames.Game);
        }

        /// <summary>"Place it": drag objects from a bag into highlighted slots. Built in code so it needs no scene rebuild.</summary>
        private void ConfigurePlaceButton()
        {
            if (mainPanel == null || mainPanel.transform.Find("PlaceButton") != null) return;
            Text label;
            Button place = UiFactory.MakeButton(mainPanel.transform, "PlaceButton", "PLACE IT", font != null ? font : UiFactory.FallbackFont(), 28,
                new Color(0.10f, 0.50f, 0.46f, 1f), new Vector2(0f, 1f), new Vector2(40f, -40f), new Vector2(340f, 64f), out label);
            ((RectTransform)place.transform).pivot = new Vector2(0f, 1f);
            UiFactory.SetOnClick(place, () =>
            {
                mainPanel.SetActive(false);
                PlaceScreen.Open(() => ShowMain());
            });
        }

        private void ConfigureLevelEditorButton()
        {
            if (levelEditorButton == null) return;
#if UNITY_EDITOR
            UiFactory.SetOnClick(levelEditorButton, () => UnityEditor.EditorApplication.ExecuteMenuItem("LaserTrace/Panel Studio"));
#else
            levelEditorButton.gameObject.SetActive(false);
#endif
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ------------------------------------------------------------------ level select

        private static int FirstOpenCampaignSet()
        {
            GameProgress progress = GameContext.Progress;
            for (int set = progress.SetCount - 1; set >= 0; set--)
                if (progress.IsSetUnlocked(set) && progress.GetStarsForSet(set) < progress.MaxStarsForSet(set)) return set;
            return 0;
        }

        private static int FirstOpenRouteSet()
        {
            GameProgress progress = GameContext.Progress;
            int furthest = 1;
            for (int level = 1; level <= GameContext.Catalog.RouteLevelCount; level++)
                if (progress.IsRouteLevelUnlocked(level)) furthest = level;
            return (furthest - 1) / progress.Rules.LevelsPerSet;
        }

        private static int FirstOpenHiddenSet()
        {
            GameProgress progress = GameContext.Progress;
            int furthest = 1;
            for (int level = 1; level <= GameContext.Catalog.HiddenLevelCount; level++)
                if (progress.IsHiddenLevelUnlocked(level)) furthest = level;
            return (furthest - 1) / progress.Rules.LevelsPerSet;
        }

        private void ShowLevelSelect(SelectKind kind, int set)
        {
            GameProgress progress = GameContext.Progress;
            _kind = kind;
            int setCount = kind == SelectKind.Route ? progress.RouteSetCount : kind == SelectKind.Hidden ? progress.HiddenSetCount : progress.SetCount;
            _currentSet = Mathf.Clamp(set, 0, Mathf.Max(0, setCount - 1));

            if (mainPanel != null) mainPanel.SetActive(false);
            if (archivePanel != null) archivePanel.SetActive(false);
            levelSelectPanel.SetActive(true);

            if (levelSelectTitle != null)
                levelSelectTitle.text = kind == SelectKind.Route ? "ROUTE IT" : kind == SelectKind.Hidden ? "DEDUCE IT" : "SELECT LEVEL";
            setText.text = "SET " + (_currentSet + 1) + " OF " + setCount;

            if (kind == SelectKind.Route)
            {
                int levels = progress.RouteLevelsInSet(_currentSet).Count;
                starsText.text = "STARS " + progress.GetRouteStarsForSet(_currentSet) + "/" + levels * 3;
                hintText.text = "ROTATE THE PIECES TO STEER THE LASER INTO THE TARGET";
            }
            else if (kind == SelectKind.Hidden)
            {
                int levels = progress.HiddenLevelsInSet(_currentSet).Count;
                starsText.text = "STARS " + progress.GetHiddenStarsForSet(_currentSet) + "/" + levels * 3;
                hintText.text = "FIRE FROM DIFFERENT CELLS TO WORK OUT WHAT IS HIDDEN";
            }
            else
            {
                starsText.text = "STARS " + progress.GetStarsForSet(_currentSet) + "/" + progress.MaxStarsForSet(_currentSet);
                if (_currentSet > 0 && !progress.IsSetUnlocked(_currentSet))
                {
                    int needed = progress.Rules.StarsRequiredPerSet - progress.GetStarsForSet(_currentSet - 1);
                    hintText.text = "NEED " + needed + " MORE STARS FROM SET " + _currentSet + " TO UNLOCK";
                }
                else
                {
                    hintText.text = "";
                }
            }

            previousSetButton.interactable = _currentSet > 0;
            nextSetButton.interactable = _currentSet < setCount - 1;

            BuildLevelButtons();
        }

        private void BuildLevelButtons()
        {
            UiFactory.DestroyChildren(levelContainer);
            GameProgress progress = GameContext.Progress;
            List<int> levels = _kind == SelectKind.Route ? progress.RouteLevelsInSet(_currentSet)
                : _kind == SelectKind.Hidden ? progress.HiddenLevelsInSet(_currentSet)
                : progress.LevelsInSet(_currentSet);

            const float width = 260f, height = 340f, spacing = 40f;
            float total = levels.Count * width + (levels.Count - 1) * spacing;

            for (int i = 0; i < levels.Count; i++)
            {
                int level = levels[i];
                bool unlocked = _kind == SelectKind.Route ? progress.IsRouteLevelUnlocked(level)
                    : _kind == SelectKind.Hidden ? progress.IsHiddenLevelUnlocked(level)
                    : progress.IsLevelUnlocked(level);
                int stars = _kind == SelectKind.Route ? progress.GetRouteStars(level)
                    : _kind == SelectKind.Hidden ? progress.GetHiddenStars(level)
                    : progress.GetStars(level);
                float x = -total / 2f + width / 2f + i * (width + spacing);

                Text label;
                Color colour = !unlocked ? Theme.ButtonGrey
                    : _kind == SelectKind.Route ? Theme.ButtonGreen
                    : _kind == SelectKind.Hidden ? new Color(0.45f, 0.20f, 0.60f, 1f)
                    : Theme.ButtonBlue;
                Button button = UiFactory.MakeButton(levelContainer, "Level" + level, level.ToString(), font, 120,
                    colour, new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(width, height), out label);
                label.rectTransform.anchorMin = new Vector2(0f, 0.35f);
                label.rectTransform.anchorMax = new Vector2(1f, 1f);
                label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
                label.color = unlocked ? Theme.Yellow : Theme.Grey;

                RectTransform starRow = UiFactory.Place(UiFactory.Create("Stars", button.transform), new Vector2(0.5f, 0f),
                    new Vector2(0f, 62f), new Vector2(width, 70f));
                if (unlocked)
                {
                    UiFactory.BuildStars(starRow, stars, 62f, 10f);
                    int best = _kind == SelectKind.Campaign ? progress.GetBestScore(level) : 0;
                    if (best > 0)
                        UiFactory.Label(button.transform, "Best", "BEST " + best, 26, Theme.Cyan, font, new Vector2(0.5f, 0f), new Vector2(0f, 126f), new Vector2(width, 40f));
                }
                else
                {
                    UiFactory.Label(button.transform, "Locked", "LOCKED", 34, Theme.Grey, font, new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(width, 50f));
                }

                button.interactable = unlocked;
                int captured = level;
                SelectKind kind = _kind;
                UiFactory.SetOnClick(button, () => StartLevel(kind, captured));
            }
        }

        private static void StartLevel(SelectKind kind, int level)
        {
            if (kind == SelectKind.Route) GameContext.StartRoute(level);
            else if (kind == SelectKind.Hidden) GameContext.StartHidden(level);
            else GameContext.StartCampaign(level);
            SceneManager.LoadScene(SceneNames.Game);
        }
    }
}
