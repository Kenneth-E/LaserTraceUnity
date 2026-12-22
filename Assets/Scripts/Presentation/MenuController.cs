using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>Main menu and level select (two panels in one scene). Level select serves both the campaign and Route it.</summary>
    public sealed class MenuController : MonoBehaviour
    {
        [Header("Main panel")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private Button storyButton;
        [SerializeField] private Text storyButtonLabel;
        [SerializeField] private Button campaignButton;
        [SerializeField] private Button routeButton;
        [SerializeField] private Button challengeButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button unlockAllButton;
        [SerializeField] private Text unlockAllLabel;
        [SerializeField] private Button soundButton;
        [SerializeField] private Text soundLabel;
        [SerializeField] private Text challengeBestText;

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
        /// <summary>True while level select is showing Route it levels rather than the campaign.</summary>
        private bool _routeSelect;

        private void Start()
        {
            if (!GameContext.RequireInitialized()) return;

            UiFactory.SetOnClick(storyButton, StartStory);
            UiFactory.SetOnClick(campaignButton, () => ShowLevelSelect(false, FirstOpenCampaignSet()));
            UiFactory.SetOnClick(routeButton, () => ShowLevelSelect(true, FirstOpenRouteSet()));
            UiFactory.SetOnClick(challengeButton, StartChallenge);
            UiFactory.SetOnClick(quitButton, Quit);
            UiFactory.SetOnClick(unlockAllButton, ToggleUnlockAll);
            UiFactory.SetOnClick(soundButton, SoundPlayer.Toggle);
            SoundPlayer.Changed += RefreshSoundLabel;
            RefreshSoundLabel();
            UiFactory.SetOnClick(previousSetButton, () => ShowLevelSelect(_routeSelect, _currentSet - 1));
            UiFactory.SetOnClick(nextSetButton, () => ShowLevelSelect(_routeSelect, _currentSet + 1));
            UiFactory.SetOnClick(backButton, ShowMain);

            if (routeButton != null && GameContext.Catalog.RouteLevelCount == 0) routeButton.gameObject.SetActive(false);

#if UNITY_WEBGL
            quitButton.gameObject.SetActive(false);
#endif

            if (GameContext.OpenLevelSelect)
            {
                GameContext.OpenLevelSelect = false;
                if (GameContext.Mode == GameMode.Route)
                    ShowLevelSelect(true, (GameContext.RouteLevel - 1) / GameContext.Progress.Rules.LevelsPerSet);
                else
                    ShowLevelSelect(false, GameContext.Progress.SetOfLevel(GameContext.CampaignLevel));
            }
            else
            {
                ShowMain();
            }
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
            if (keyboard.escapeKey.wasPressedThisFrame && levelSelectPanel.activeSelf) ShowMain();
            if (keyboard.mKey.wasPressedThisFrame) SoundPlayer.Toggle();
        }

        // ------------------------------------------------------------------ main

        private void ShowMain()
        {
            mainPanel.SetActive(true);
            levelSelectPanel.SetActive(false);
            RefreshMain();
        }

        private void RefreshMain()
        {
            ProgressData data = GameContext.Progress.Data;
            if (storyButtonLabel != null)
                storyButtonLabel.text = GameContext.Progress.HasStory ? "CONTINUE FACILITY" : "EXPLORE FACILITY";
            challengeBestText.text = data.ChallengeHighScore > 0
                ? "CHALLENGE BEST: " + data.ChallengeHighScore + (data.ChallengeBestStreak > 0 ? "   BEST STREAK: " + data.ChallengeBestStreak : "")
                : "";
            unlockAllLabel.text = "UNLOCK ALL LEVELS: " + (GameContext.Progress.UnlockAllLevels ? "ON" : "OFF");
        }

        private void StartStory()
        {
            if (!GameContext.Progress.HasStory) GameContext.Progress.StartNewStory();
            SceneManager.LoadScene(SceneNames.Facility);
        }

        private void ToggleUnlockAll()
        {
            GameContext.Progress.UnlockAllLevels = !GameContext.Progress.UnlockAllLevels;
            RefreshMain();
        }

        private void StartChallenge()
        {
            GameContext.StartChallenge();
            SceneManager.LoadScene(SceneNames.Game);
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

        /// <summary>The set containing the first level the player has not finished (so the menu opens where they are up to).</summary>
        private static int FirstOpenCampaignSet()
        {
            GameProgress progress = GameContext.Progress;
            for (int set = progress.SetCount - 1; set >= 0; set--)
                if (progress.IsSetUnlocked(set) && progress.GetStarsForSet(set) < progress.MaxStarsForSet(set)) return set;
            return 0;
        }

        /// <summary>The set containing the furthest unlocked route level.</summary>
        private static int FirstOpenRouteSet()
        {
            GameProgress progress = GameContext.Progress;
            int furthest = 1;
            for (int level = 1; level <= GameContext.Catalog.RouteLevelCount; level++)
                if (progress.IsRouteLevelUnlocked(level)) furthest = level;
            return (furthest - 1) / progress.Rules.LevelsPerSet;
        }

        private void ShowLevelSelect(bool route, int set)
        {
            GameProgress progress = GameContext.Progress;
            _routeSelect = route;
            int setCount = route ? progress.RouteSetCount : progress.SetCount;
            _currentSet = Mathf.Clamp(set, 0, Mathf.Max(0, setCount - 1));

            mainPanel.SetActive(false);
            levelSelectPanel.SetActive(true);

            if (levelSelectTitle != null) levelSelectTitle.text = route ? "ROUTE IT" : "SELECT LEVEL";
            setText.text = "SET " + (_currentSet + 1) + " OF " + setCount;

            if (route)
            {
                int levels = progress.RouteLevelsInSet(_currentSet).Count;
                starsText.text = "STARS " + progress.GetRouteStarsForSet(_currentSet) + "/" + levels * 3;
                hintText.text = "ROTATE THE PIECES TO STEER THE LASER INTO THE TARGET";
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
            List<int> levels = _routeSelect ? progress.RouteLevelsInSet(_currentSet) : progress.LevelsInSet(_currentSet);

            const float width = 260f, height = 340f, spacing = 40f;
            float total = levels.Count * width + (levels.Count - 1) * spacing;

            for (int i = 0; i < levels.Count; i++)
            {
                int level = levels[i];
                bool unlocked = _routeSelect ? progress.IsRouteLevelUnlocked(level) : progress.IsLevelUnlocked(level);
                int stars = _routeSelect ? progress.GetRouteStars(level) : progress.GetStars(level);
                float x = -total / 2f + width / 2f + i * (width + spacing);

                Text label;
                Color colour = !unlocked ? Theme.ButtonGrey : _routeSelect ? Theme.ButtonGreen : Theme.ButtonBlue;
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
                    int best = _routeSelect ? 0 : progress.GetBestScore(level);
                    if (best > 0)
                        UiFactory.Label(button.transform, "Best", "BEST " + best, 26, Theme.Cyan, font, new Vector2(0.5f, 0f), new Vector2(0f, 126f), new Vector2(width, 40f));
                }
                else
                {
                    UiFactory.Label(button.transform, "Locked", "LOCKED", 34, Theme.Grey, font, new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(width, 50f));
                }

                button.interactable = unlocked;
                int captured = level;
                bool route = _routeSelect;
                UiFactory.SetOnClick(button, () => StartLevel(route, captured));
            }
        }

        private static void StartLevel(bool route, int level)
        {
            if (route) GameContext.StartRoute(level);
            else GameContext.StartCampaign(level);
            SceneManager.LoadScene(SceneNames.Game);
        }
    }
}
