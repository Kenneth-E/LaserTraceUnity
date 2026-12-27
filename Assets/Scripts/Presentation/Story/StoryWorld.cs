using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Runs the facility: finds every panel, gate and cable in the scene, applies saved progress, places the player, shows area
    /// entry banners (~1s at top of screen), opens panels (with in-room sequence stepping), records solves, and saves player position.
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
        private readonly List<StoryShortcut> _shortcuts = new List<StoryShortcut>();
        private ShardHud _hud;
        private bool _travelling;
        private float _shortcutReadyAt;
        private float _nextAutosave;
        private Coroutine _toast;
        private string _currentAreaName = "";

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

            if (panelScreen != null) panelScreen.BindWorld(this);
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

            // Seed initial area name and briefly announce it upon entering the facility.
            StoryRoom startRoom = StoryRooms.At(player.Position);
            if (startRoom != null)
            {
                Progress.VisitStoryRoom(startRoom.Id);
                if (!string.IsNullOrEmpty(startRoom.AreaName))
                {
                    _currentAreaName = startRoom.AreaName;
                    ShowAreaBanner(startRoom.AreaName, startRoom.Tint);
                }
            }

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
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame && mapScreen != null && !panelScreen.IsOpen && !IsPaused)
                mapScreen.Toggle(this);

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

        // ------------------------------------------------------------------ panels & sequence stepping

        /// <summary>The panel whose kiosk footprint contains <paramref name="worldPoint"/>, if any (tightened hitbox).</summary>
        public StoryPanel PanelAt(Vector2 worldPoint)
        {
            foreach (StoryPanel panel in _panels)
            {
                Vector2 d = worldPoint - panel.Position;
                if (Mathf.Abs(d.x) <= 0.36f && Mathf.Abs(d.y) <= 0.36f) return panel;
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

        /// <summary>
        /// Returns the previous (<paramref name="delta"/> = -1) or next (+1) powered panel in the same room's sequence,
        /// allowing players to move through a set of panels without walking between kiosks.
        /// </summary>
        public StoryPanel GetSequenceNeighbor(StoryPanel current, int delta)
        {
            if (current == null || delta == 0) return null;
            StoryRoom curRoom = StoryRooms.At(current.Position);
            if (curRoom == null) return null;

            if (current.set != null && current.set.members != null && current.set.members.Length > 1)
            {
                int idx = Array.IndexOf(current.set.members, current);
                if (idx >= 0)
                {
                    for (int step = idx + delta; step >= 0 && step < current.set.members.Length; step += delta)
                    {
                        StoryPanel candidate = current.set.members[step];
                        if (candidate == null) continue;
                        if (StoryRooms.At(candidate.Position) != curRoom) break; // do not cross into another room
                        if (candidate.IsPowered) return candidate;
                        if (delta > 0) break; // next panel in chain is unpowered; cannot skip past it
                    }
                }
            }

            // Fallback for custom panels chained via poweredBy inside the same room without a StorySet.
            if (delta > 0)
            {
                foreach (StoryPanel p in _panels)
                {
                    if (p == current || !p.IsPowered || StoryRooms.At(p.Position) != curRoom) continue;
                    if (p.poweredBy != null && Array.IndexOf(p.poweredBy, current) >= 0) return p;
                }
            }
            else if (current.poweredBy != null)
            {
                foreach (StoryPanel src in current.poweredBy)
                    if (src != null && src.IsPowered && StoryRooms.At(src.Position) == curRoom) return src;
            }
            return null;
        }

        /// <summary>True if solving <paramref name="current"/> will leave an unsolved next panel in the same room ready to play.</summary>
        public bool WillUnlockNextInRoom(StoryPanel current)
        {
            if (current == null) return false;
            StoryRoom curRoom = StoryRooms.At(current.Position);
            if (curRoom == null) return false;

            if (current.set != null && current.set.members != null)
            {
                int idx = Array.IndexOf(current.set.members, current);
                if (idx >= 0 && idx + 1 < current.set.members.Length)
                {
                    StoryPanel next = current.set.members[idx + 1];
                    if (next != null && !next.IsSolved && StoryRooms.At(next.Position) == curRoom) return true;
                }
            }

            foreach (StoryPanel p in _panels)
            {
                if (p == current || p.IsSolved || StoryRooms.At(p.Position) != curRoom) continue;
                if (p.poweredBy != null && Array.IndexOf(p.poweredBy, current) >= 0) return true;
            }
            return false;
        }

        public StoryPanel NextUnsolvedInRoomSequence(StoryPanel current)
        {
            StoryPanel next = GetSequenceNeighbor(current, 1);
            return next != null && !next.IsSolved ? next : null;
        }

        /// <summary>Repositions the player cleanly in front of <paramref name="target"/> when stepping through a panel sequence.</summary>
        public void MovePlayerNearPanel(StoryPanel target)
        {
            if (target == null || player == null) return;
            StoryRoom room = StoryRooms.At(target.Position);
            Vector2 stand = target.Position + new Vector2(0f, -0.95f);
            if (room != null)
            {
                const float pad = 0.75f;
                if (stand.y < room.Bounds.yMin + pad) stand = target.Position + new Vector2(0f, 0.95f);
                stand.x = Mathf.Clamp(stand.x, room.Bounds.xMin + pad, room.Bounds.xMax - pad);
                stand.y = Mathf.Clamp(stand.y, room.Bounds.yMin + pad, room.Bounds.yMax - pad);
            }
            player.Teleport(stand);
            DiscoverRoom();
            SavePosition();
        }

        // ------------------------------------------------------------------ shortcut gates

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

        private void CollectNearbyShards()
        {
            if (player.Frozen) return;
            Vector2 at = player.Position;
            foreach (StoryShard shard in _shards)
            {
                if (!shard.Available || shard.Collected) continue;
                if (Vector2.Distance(at, shard.Position) > 0.9f) continue;
                CollectShard(shard);
                break;
            }
        }

        private void CollectShard(StoryShard shard)
        {
            Vector3 at = shard.transform.position;
            Color tint = shard.Tint;
            Progress.FindStoryShard(shard.shardId);
            shard.Refresh(this, false);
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

        /// <summary>Records the room the player is standing in and flashes a ~1s area title banner whenever entering a new area.</summary>
        private void DiscoverRoom()
        {
            StoryRoom room = StoryRooms.At(player.Position);
            if (room == null) return;
            Progress.VisitStoryRoom(room.Id);
            if (!string.IsNullOrEmpty(room.AreaName) && room.AreaName != _currentAreaName)
            {
                _currentAreaName = room.AreaName;
                ShowAreaBanner(room.AreaName, room.Tint);
            }
        }

        public void TryInteract()
        {
            if (panelScreen.IsOpen || IsPaused || (mapScreen != null && mapScreen.IsOpen)) return;
            StoryPanel panel = NearestPanel();
            if (panel != null) UsePanel(panel);
        }

        public void UsePanel(StoryPanel panel)
        {
            if (panel == null || panelScreen.IsOpen || IsPaused) return;
            if (!panel.IsPowered)
            {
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

        public void RefreshAll(bool animate)
        {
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

        public void ShowAreaBanner(string areaName, Color areaTint)
        {
            if (toastText == null || string.IsNullOrEmpty(areaName)) return;
            if (_toast != null) StopCoroutine(_toast);
            Color bannerColor = Color.Lerp(areaTint, Color.white, 0.35f);
            _toast = StartCoroutine(BannerRoutine(areaName, bannerColor, 0.85f));
        }

        public void Toast(string message)
        {
            if (toastText == null) return;
            if (_toast != null) StopCoroutine(_toast);
            _toast = StartCoroutine(BannerRoutine(message, Theme.Yellow, 1.0f));
        }

        private IEnumerator BannerRoutine(string message, Color baseColor, float holdSeconds)
        {
            toastText.text = message;
            const float fadeIn = 0.12f;
            for (float t = 0f; t < fadeIn; t += Time.unscaledDeltaTime)
            {
                toastText.color = new Color(baseColor.r, baseColor.g, baseColor.b, t / fadeIn);
                yield return null;
            }
            toastText.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);
            yield return new WaitForSecondsRealtime(holdSeconds);
            const float fadeOut = 0.25f;
            for (float t = 0f; t < fadeOut; t += Time.unscaledDeltaTime)
            {
                toastText.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - t / fadeOut);
                yield return null;
            }
            toastText.text = "";
            toastText.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);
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
            _currentAreaName = "";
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

        public static bool IsInsideFacility(Vector2 pos)
        {
            return StoryRooms.Contains(pos);
        }
    }
}
