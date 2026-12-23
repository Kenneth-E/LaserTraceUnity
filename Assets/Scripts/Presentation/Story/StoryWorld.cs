using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Runs the facility: finds every panel, door and cable in the scene, applies the saved progress, places the player, shows the
    /// "use panel" prompt, opens panels, records solves and saves where the player is. Esc pauses.
    /// </summary>
    public sealed class StoryWorld : MonoBehaviour
    {
        [SerializeField] private StoryPlayer player;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private CameraFollow cameraFollow;
        [SerializeField] private PanelScreen panelScreen;

        [Header("HUD")]
        [SerializeField] private Text promptText;
        [SerializeField] private Text toastText;
        [Tooltip("Control reminder; hidden as soon as the player has solved a panel.")]
        [SerializeField] private Text controlsHint;
        [SerializeField] private MapScreen mapScreen;

        [Header("Pause menu")]
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button soundButton;
        [SerializeField] private Text soundLabel;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button menuButton;

        private readonly List<StoryPanel> _panels = new List<StoryPanel>();
        private readonly List<IStoryReactive> _reactives = new List<IStoryReactive>();
        private readonly List<StoryShard> _shards = new List<StoryShard>();
        private ShardHud _hud;
        private readonly List<StoryShortcut> _shortcuts = new List<StoryShortcut>();
        private bool _travelling;
        private float _shortcutReadyAt;
        private float _nextAutosave;
        private Coroutine _toast;

        public GameProgress Progress { get { return GameContext.Progress; } }
        public IReadOnlyList<StoryPanel> Panels { get { return _panels; } }
        public IReadOnlyList<StoryShard> Shards { get { return _shards; } }
        public IReadOnlyList<StoryShortcut> Shortcuts { get { return _shortcuts; } }
        /// <summary>True during the flash of light while stepping through a shortcut gate.</summary>
        public bool IsTravelling { get { return _travelling; } }
        public StoryPlayer Player { get { return player; } }
        public PanelScreen Screen { get { return panelScreen; } }
        public bool IsPaused { get { return pauseMenu != null && pauseMenu.activeSelf; } }
        public bool IsReady { get; private set; }

        private void Start()
        {
            if (!GameContext.RequireInitialized()) return;

            foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var reactive = behaviour as IStoryReactive;
                if (reactive != null) _reactives.Add(reactive);
                var panel = behaviour as StoryPanel;
                if (panel != null) _panels.Add(panel);
                var shard = behaviour as StoryShard;
                if (shard != null) _shards.Add(shard);
                var gate = behaviour as StoryShortcut;
                if (gate != null) _shortcuts.Add(gate);
            }
            CheckIds();

            player.Bind(this);
            Vector2 defaultSpawn = spawnPoint != null ? (Vector2)spawnPoint.position : new Vector2(0f, -8f);
            if (Progress.Data.StoryHasPosition && IsInsideFacility(new Vector2((float)Progress.Data.StoryX, (float)Progress.Data.StoryY)))
            {
                player.Teleport(new Vector2((float)Progress.Data.StoryX, (float)Progress.Data.StoryY));
            }
            else
            {
                player.Teleport(defaultSpawn);
                Progress.SaveStoryPosition(defaultSpawn.x, defaultSpawn.y);
            }
            if (!Progress.HasStory) Progress.StartNewStory();
            if (cameraFollow != null) cameraFollow.SnapToTarget();

            UiFactory.SetOnClick(resumeButton, () => SetPaused(false));
            UiFactory.SetOnClick(soundButton, SoundPlayer.Toggle);
            UiFactory.SetOnClick(resetButton, ResetFacility);
            UiFactory.SetOnClick(menuButton, QuitToMenu);
            SoundPlayer.Changed += RefreshSoundLabel;
            RefreshSoundLabel();
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (toastText != null) toastText.text = "";
            if (controlsHint != null) controlsHint.gameObject.SetActive(Progress.StorySolvedCount == 0);
            DiscoverRoom();

            RefreshAll(false);
            _hud = ShardHud.Create(this);
            _nextAutosave = Time.time + 10f;
            IsReady = true;
        }

        private void OnDestroy()
        {
            SoundPlayer.Changed -= RefreshSoundLabel;
        }

        private void RefreshSoundLabel()
        {
            if (soundLabel != null) soundLabel.text = "SOUND: " + (SoundPlayer.Enabled ? "ON" : "OFF");
        }

        private void CheckIds()
        {
            var seen = new Dictionary<string, StoryPanel>();
            foreach (StoryPanel panel in _panels)
            {
                if (string.IsNullOrEmpty(panel.panelId)) Debug.LogError("Story panel without an id", panel);
                else if (seen.ContainsKey(panel.panelId)) Debug.LogError("Duplicate story panel id '" + panel.panelId + "'", panel);
                else seen[panel.panelId] = panel;
            }
        }

        private void Update()
        {
            if (!IsReady) return;

            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            var gamepad = UnityEngine.InputSystem.Gamepad.current;
            bool back = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) || (gamepad != null && gamepad.startButton.wasPressedThisFrame);
            bool mapOpen = mapScreen != null && mapScreen.IsOpen;
            if (back)
            {
                if (panelScreen.IsOpen) panelScreen.Close();
                else if (mapOpen) mapScreen.Close();
                else SetPaused(!IsPaused);
            }
            if (keyboard != null && keyboard.mKey.wasPressedThisFrame) SoundPlayer.Toggle();
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame)
            {
                FeelSettings.Toggle();
                Toast(FeelSettings.ReducedEffects ? "EFFECTS: REDUCED" : "EFFECTS: FULL");
            }
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame && mapScreen != null && !panelScreen.IsOpen && !IsPaused) mapScreen.Toggle(this);

            player.Frozen = panelScreen.IsOpen || IsPaused || _travelling || (mapScreen != null && mapScreen.IsOpen);
            DiscoverRoom();
            CollectNearbyShards();
            UpdateShortcuts();
            RefreshPrompt();

            if (Time.time >= _nextAutosave)
            {
                SavePosition();
                _nextAutosave = Time.time + 10f;
            }
        }

        // ------------------------------------------------------------------ panels

        /// <summary>The panel whose tile contains <paramref name="worldPoint"/>, if any.</summary>
        public StoryPanel PanelAt(Vector2 worldPoint)
        {
            foreach (StoryPanel panel in _panels)
            {
                Vector2 d = worldPoint - panel.Position;
                if (Mathf.Abs(d.x) <= 0.55f && Mathf.Abs(d.y) <= 0.55f) return panel;
            }
            return null;
        }

        public bool CanReach(StoryPanel panel)
        {
            return panel != null && Vector2.Distance(player.Position, panel.Position) <= panel.interactRange;
        }

        /// <summary>The closest panel within reach, or null.</summary>
        public StoryPanel NearestPanel()
        {
            StoryPanel best = null;
            float bestDistance = float.MaxValue;
            foreach (StoryPanel panel in _panels)
            {
                float d = Vector2.Distance(player.Position, panel.Position);
                if (d <= panel.interactRange && d < bestDistance)
                {
                    best = panel;
                    bestDistance = d;
                }
            }
            return best;
        }

        // ------------------------------------------------------------------ shortcut gates

        /// <summary>Stepping into an open gate carries the player to its partner.</summary>
        private void UpdateShortcuts()
        {
            if (_travelling || player.Frozen || Time.unscaledTime < _shortcutReadyAt) return;
            Vector2 at = player.Position;
            foreach (StoryShortcut gate in _shortcuts)
            {
                if (!gate.IsOpen || gate.partner == null) continue;
                if (Vector2.Distance(at, gate.Position) > 0.6f) continue;
                StartCoroutine(TravelThrough(gate));
                break;
            }
        }

        private IEnumerator TravelThrough(StoryShortcut gate)
        {
            _travelling = true;
            player.Frozen = true;
            SoundPlayer.PlayWarp();
            if (cameraFollow != null) cameraFollow.Punch(0.25f);
            StoryShortcut to = gate.partner;
            float fadeIn = FeelSettings.ReducedEffects ? 0.12f : 0.22f;
            yield return ScreenFlash.Run(fadeIn, 0.4f, () =>
            {
                player.Teleport(to.ExitPoint);
                if (cameraFollow != null) cameraFollow.SnapToTarget();
                DiscoverRoom();
                SavePosition();
                ShardBurst.Ring(to.transform.position, to.Tint, 3.2f);
            });
            _shortcutReadyAt = Time.unscaledTime + 0.8f;
            _travelling = false;
        }

        // ------------------------------------------------------------------ prism shards

        /// <summary>Walking into an available shard picks it up.</summary>
        private void CollectNearbyShards()
        {
            if (player.Frozen) return;
            Vector2 at = player.Position;
            foreach (StoryShard shard in _shards)
            {
                if (!shard.Available || shard.Collected) continue;
                if (Vector2.Distance(at, shard.Position) > 0.9f) continue;
                CollectShard(shard);
                break; // one per frame keeps each pickup readable
            }
        }

        /// <summary>
        /// The reward moment: saved, then celebrated with sound, a burst of sparks, a camera punch, a brief hit-stop, the gem
        /// flying into the collection row and the hub's Spectrum Wall filling.
        /// </summary>
        private void CollectShard(StoryShard shard)
        {
            Vector3 at = shard.transform.position;
            Color tint = shard.Tint;
            Progress.FindStoryShard(shard.shardId);
            shard.Refresh(this, false);   // marks it collected and hides the gem
            ShardBurst.Spawn(at, tint);
            SoundPlayer.PlayShardPickup(Progress.FoundShardCount);
            if (cameraFollow != null) cameraFollow.Punch(0.2f);
            if (!FeelSettings.ReducedEffects) StartCoroutine(HitStop(0.085f));
            if (_hud != null) _hud.OnCollected(shard, at);
            SavePosition();
            RefreshAll(true);
        }

        private IEnumerator HitStop(float seconds)
        {
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(seconds);
            Time.timeScale = 1f;
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }

        /// <summary>Records the room the player is standing in so the map can show it.</summary>
        private void DiscoverRoom()
        {
            StoryRoom room = StoryRooms.At(player.Position);
            if (room != null) Progress.VisitStoryRoom(room.Id);
        }

        public void TryInteract()
        {
            if (panelScreen.IsOpen || IsPaused || (mapScreen != null && mapScreen.IsOpen)) return;
            StoryPanel panel = NearestPanel();
            if (panel != null) UsePanel(panel);
        }

        /// <summary>Opens a panel if it has power; otherwise explains why not.</summary>
        public void UsePanel(StoryPanel panel)
        {
            if (panel == null || panelScreen.IsOpen || IsPaused) return;
            if (!panel.IsPowered)
            {
                // No words: the dark screen already says it. Just a thud.
                SoundPlayer.PlayAnswer(false);
                return;
            }
            player.Frozen = true;
            panelScreen.Open(panel, OnPanelSolved, () => { });
        }

        private void OnPanelSolved(StoryPanel panel)
        {
            Progress.SolveStoryPanel(panel.panelId);
            if (panelScreen.ResultChoice >= 0) Progress.SetStoryChoice(panel.panelId, panelScreen.ResultChoice);
            Progress.RecordStoryBest(panel.panelId, panelScreen.ResultEffort);
            if (controlsHint != null) controlsHint.gameObject.SetActive(false);
            SavePosition();
            RefreshAll(true);
        }

        /// <summary>Re-applies saved progress to every panel, door and cable.</summary>
        public void RefreshAll(bool animate)
        {
            // Panels first: doors and cables read panel state.
            foreach (StoryPanel panel in _panels) panel.Refresh(this, animate);
            foreach (IStoryReactive reactive in _reactives)
                if (!(reactive is StoryPanel)) reactive.Refresh(this, animate);
        }

        private void RefreshPrompt()
        {
            if (promptText == null) return;
            if (panelScreen.IsOpen || IsPaused || (mapScreen != null && mapScreen.IsOpen))
            {
                promptText.text = "";
                return;
            }
            StoryPanel near = NearestPanel();
            promptText.text = near != null && near.IsPowered ? "[E]" : "";
        }

        public void Toast(string message)
        {
            if (toastText == null) return;
            if (_toast != null) StopCoroutine(_toast);
            _toast = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string message)
        {
            toastText.text = message;
            Color c = toastText.color;
            toastText.color = new Color(c.r, c.g, c.b, 1f);
            yield return new WaitForSeconds(1.2f);
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                toastText.color = new Color(c.r, c.g, c.b, 1f - t / 0.5f);
                yield return null;
            }
            toastText.text = "";
            toastText.color = new Color(c.r, c.g, c.b, 1f);
            _toast = null;
        }

        // ------------------------------------------------------------------ pause / quit

        public void SetPaused(bool paused)
        {
            if (pauseMenu == null) return;
            pauseMenu.SetActive(paused);
            if (paused) SavePosition();
        }

        public void SavePosition()
        {
            if (player == null) return;
            Vector2 p = player.Position;
            Progress.SaveStoryPosition(p.x, p.y);
        }

        public void ResetFacility()
        {
            Progress.StartNewStory();
            Vector2 defaultSpawn = spawnPoint != null ? (Vector2)spawnPoint.position : new Vector2(0f, -8f);
            player.Teleport(defaultSpawn);
            Progress.SaveStoryPosition(defaultSpawn.x, defaultSpawn.y);
            if (cameraFollow != null) cameraFollow.SnapToTarget();
            if (mapScreen != null) mapScreen.Close();
            if (_hud != null) _hud.Rebuild();
            if (controlsHint != null) controlsHint.gameObject.SetActive(true);
            DiscoverRoom();
            RefreshAll(false);
            SetPaused(false);
            Toast("FACILITY RESET");
        }

        public void QuitToMenu()
        {
            SavePosition();
            SceneManager.LoadScene(SceneNames.Menu);
        }

        /// <summary>Checks whether a world position is inside the walkable facility bounds (see <see cref="StoryRooms"/>).</summary>
        public static bool IsInsideFacility(Vector2 pos)
        {
            return StoryRooms.Contains(pos);
        }
    }
}
