using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LaserTrace.Core;
using LaserTrace.Presentation;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Panel Studio: a personal level editor for facility panels (Predict, Route and Branch puzzles).
    ///
    ///  - Library: every puzzle asset in the project, with a live valid/invalid badge. Make new ones, duplicate, delete.
    ///  - Board: paint with the game's own pieces (drag to paint, right-click to erase, rotate tool, eyedropper), with the rules
    ///    enforced as you go (entry/exit on edges, objects inside, one entry).
    ///  - Live checking: the real validator reports errors, warnings, par and the pieces to turn, and the laser path can be drawn
    ///    on the board (as drawn, or the solution).
    ///  - Playtest: play your puzzle right in the window exactly as the player will (pick exits, or turn pieces and fire).
    ///  - Tools: turn a Predict board into a Route board, paste boards from text (works with LevelIdeas/ideas.md), copy as text
    ///    or as a StoryStarter snippet.
    ///  - Placement: drop the puzzle into the facility on a mini map; the facility builder adds the kiosk on every rebuild.
    /// </summary>
    public sealed class PanelStudioWindow : EditorWindow
    {
        private enum Tool { Paint, Rotate, Erase, Pick }
        private enum Trace { Off, AsDrawn, Solution }
        private enum ReviewTab { Unreviewed = 0, Approved = 1, Denied = 2, All = 3 }

        private const string StoryFolder = "Assets/Levels/StoryPuzzles";
        private const string MineFolder = "Assets/Levels/MyPuzzles";

        // ---- state
        [SerializeField] private StoryPuzzleAsset _asset;
        [SerializeField] private string _token = "/";
        [SerializeField] private Tool _tool = Tool.Paint;
        [SerializeField] private Trace _trace = Trace.AsDrawn;
        [SerializeField] private int _folderTab;
        [SerializeField] private ReviewTab _reviewTab = ReviewTab.Unreviewed;
        [SerializeField] private string _search = "";
        [SerializeField] private bool _placementFoldout = true;
        [SerializeField] private bool _toolsFoldout = true;
        [SerializeField] private int _convertTaps = 2;
        [SerializeField] private string _placeId = "";
        [SerializeField] private string _placeWing = "";
        [SerializeField] private string _placePoweredBy = "E1";
        [SerializeField] private Vector2 _placePos;

        private readonly List<StoryPuzzleAsset> _library = new List<StoryPuzzleAsset>();
        private readonly Dictionary<int, KeyValuePair<string, StoryPanelValidation>> _validationCache = new Dictionary<int, KeyValuePair<string, StoryPanelValidation>>();
        private Vector2 _libraryScroll;
        private Vector2 _sidebarScroll;
        private string _message = "";
        private MessageType _messageType = MessageType.None;
        private Pos _hover = Pos.Invalid;

        // ---- playtest
        private bool _playing;
        private PuzzleRound _predictRound;
        private Puzzle _predictPuzzle;
        private RouteRound _routeRound;
        private SimulationResult _playShot;
        private string _playResult = "";

        [MenuItem("LaserTrace/Panel Studio")]
        public static void Open()
        {
            var window = GetWindow<PanelStudioWindow>("Panel Studio");
            window.minSize = new Vector2(1040f, 660f);
            window.RefreshLibrary();
        }

        /// <summary>Opens the studio on a specific puzzle (used by the inspector button).</summary>
        public static void OpenWith(StoryPuzzleAsset asset)
        {
            Open();
            var window = GetWindow<PanelStudioWindow>();
            if (asset != null)
            {
                StoryReviewStatus status = PuzzleReviewLists.LoadOrCreate().GetStatus(asset);
                if (window._reviewTab != ReviewTab.All && !MatchesReviewTab(status, window._reviewTab))
                    window._reviewTab = TabForStatus(status);
            }
            window.Select(asset);
        }

        private void OnEnable()
        {
            Undo.undoRedoPerformed += OnUndoRedo;
            RefreshLibrary();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
            AssetDatabase.SaveAssets();
        }

        private void OnUndoRedo()
        {
            PuzzleReviewLists lists = PuzzleReviewLists.Load();
            if (lists != null) lists.InvalidateCache();
            StopPlaytest();
            Repaint();
        }

        private void OnFocus()
        {
            RefreshLibrary();
        }

        // ------------------------------------------------------------------ library

        private void RefreshLibrary()
        {
            _library.Clear();
            foreach (string guid in AssetDatabase.FindAssets("t:StoryPuzzleAsset"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<StoryPuzzleAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null) _library.Add(asset);
            }
            _library.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            PuzzleReviewLists.LoadOrCreate().Sync(_library);
        }

        private static bool MatchesReviewTab(StoryReviewStatus status, ReviewTab tab)
        {
            if (tab == ReviewTab.All) return true;
            if (tab == ReviewTab.Approved) return status == StoryReviewStatus.Approved;
            if (tab == ReviewTab.Denied) return status == StoryReviewStatus.Denied;
            return status == StoryReviewStatus.Unreviewed;
        }

        private static ReviewTab TabForStatus(StoryReviewStatus status)
        {
            if (status == StoryReviewStatus.Approved) return ReviewTab.Approved;
            if (status == StoryReviewStatus.Denied) return ReviewTab.Denied;
            return ReviewTab.Unreviewed;
        }

        private bool MatchesFolderAndSearch(StoryPuzzleAsset asset)
        {
            if (asset == null || !InFolderTab(asset)) return false;
            if (!string.IsNullOrEmpty(_search) && asset.name.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0) return false;
            return true;
        }

        private List<StoryPuzzleAsset> VisibleLibrary(PuzzleReviewLists lists)
        {
            var result = new List<StoryPuzzleAsset>();
            foreach (StoryPuzzleAsset asset in _library)
            {
                if (!MatchesFolderAndSearch(asset)) continue;
                if (!MatchesReviewTab(lists.GetStatus(asset), _reviewTab)) continue;
                result.Add(asset);
            }
            return result;
        }

        private void ApplyReviewDecision(StoryReviewStatus status, bool autoAdvance)
        {
            if (_asset == null) return;
            PuzzleReviewLists lists = PuzzleReviewLists.LoadOrCreate();
            List<StoryPuzzleAsset> visibleBefore = VisibleLibrary(lists);
            int idx = visibleBefore.IndexOf(_asset);
            bool wasPlaying = _playing;
            string reviewedName = _asset.name;

            StoryPuzzleAsset next = null;
            if (autoAdvance && idx >= 0)
            {
                if (idx + 1 < visibleBefore.Count) next = visibleBefore[idx + 1];
                else if (idx - 1 >= 0) next = visibleBefore[idx - 1];
            }

            lists.SetStatus(_asset, status);

            string verb = status == StoryReviewStatus.Approved
                ? "✓ Approved"
                : (status == StoryReviewStatus.Denied ? "✕ Denied (moved to Denied list)" : "↺ Moved back to Unreviewed");

            if (autoAdvance && _reviewTab != ReviewTab.All && !MatchesReviewTab(status, _reviewTab))
            {
                Select(next);
                if (wasPlaying && _asset != null)
                {
                    StoryPanelValidation nv = Validation(_asset);
                    if (nv != null && nv.IsValid) StartPlaytest();
                }
            }

            Say(verb + ": '" + reviewedName + "'" + (_asset != null && _asset.name != reviewedName ? "  →  Now viewing '" + _asset.name + "'" : ""), MessageType.Info);
            Repaint();
        }

        private void StepSelection(int delta)
        {
            PuzzleReviewLists lists = PuzzleReviewLists.LoadOrCreate();
            List<StoryPuzzleAsset> visible = VisibleLibrary(lists);
            if (visible.Count == 0) return;

            bool wasPlaying = _playing;
            int idx = _asset != null ? visible.IndexOf(_asset) : -1;
            int nextIdx = idx < 0 ? 0 : Mathf.Clamp(idx + delta, 0, visible.Count - 1);
            if (visible[nextIdx] == _asset) return;

            Select(visible[nextIdx]);
            if (wasPlaying && _asset != null)
            {
                StoryPanelValidation nv = Validation(_asset);
                if (nv != null && nv.IsValid) StartPlaytest();
            }
        }

        private void Select(StoryPuzzleAsset asset)
        {
            _asset = asset;
            StopPlaytest();
            _message = "";
            _placeId = asset != null ? "U_" + asset.name : "";
            Repaint();
        }

        private bool InFolderTab(StoryPuzzleAsset asset)
        {
            if (_folderTab == 0) return true;
            string path = AssetDatabase.GetAssetPath(asset);
            return path.StartsWith(_folderTab == 1 ? StoryFolder : MineFolder, StringComparison.Ordinal);
        }

        private StoryPanelValidation Validation(StoryPuzzleAsset asset)
        {
            if (asset == null) return null;
            string key = (int)asset.kind + "|" + string.Join("/", asset.rows ?? new string[0]);
            KeyValuePair<string, StoryPanelValidation> cached;
            if (_validationCache.TryGetValue(asset.GetInstanceID(), out cached) && cached.Key == key) return cached.Value;
            StoryPanelValidation result = asset.ToSpec().Validate();
            _validationCache[asset.GetInstanceID()] = new KeyValuePair<string, StoryPanelValidation>(key, result);
            return result;
        }

        private StoryPuzzleAsset CreateNew(string name, StoryPanelKind kind, string[] rows, string note)
        {
            Directory.CreateDirectory(MineFolder);
            string path = AssetDatabase.GenerateUniqueAssetPath(MineFolder + "/" + name + ".asset");
            var asset = CreateInstance<StoryPuzzleAsset>();
            asset.kind = kind;
            asset.rows = rows;
            asset.note = note;
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            if (_reviewTab != ReviewTab.All) _reviewTab = ReviewTab.Unreviewed;
            if (_folderTab == 1) _folderTab = 0;
            RefreshLibrary();
            return asset;
        }

        // ------------------------------------------------------------------ GUI

        private void OnGUI()
        {
            HandleReviewHotkeys();

            EditorGUILayout.BeginHorizontal();
            DrawLibrary(285f);
            EditorGUILayout.BeginVertical();
            if (_asset == null)
            {
                GUILayout.Space(30f);
                EditorGUILayout.HelpBox("Pick a puzzle from one of the 3 lists on the left (Unreviewed, Approved, or Denied), or press New to create one in Assets/Levels/MyPuzzles.\n\nQuick Triage Hotkeys:  [A] Approve & Next    [D] Deny & Next    [U] Move to Unreviewed    [↑ / ↓] Prev / Next    [P] Toggle Playtest", MessageType.Info);
            }
            else
            {
                DrawReviewBar();
                DrawToolbar();
                EditorGUILayout.BeginHorizontal();
                DrawBoardArea();
                DrawSidebar(330f);
                EditorGUILayout.EndHorizontal();
                DrawStatusBar();
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        private void HandleReviewHotkeys()
        {
            Event e = Event.current;
            if (e == null || e.type != EventType.KeyDown) return;
            if (EditorGUIUtility.editingTextField || e.control || e.command || e.alt) return;

            if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.LeftBracket)
            {
                StepSelection(-1);
                e.Use();
            }
            else if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.RightBracket)
            {
                StepSelection(1);
                e.Use();
            }
            else if (_asset != null && e.keyCode == KeyCode.A)
            {
                ApplyReviewDecision(StoryReviewStatus.Approved, true);
                e.Use();
            }
            else if (_asset != null && (e.keyCode == KeyCode.D || e.keyCode == KeyCode.X))
            {
                ApplyReviewDecision(StoryReviewStatus.Denied, true);
                e.Use();
            }
            else if (_asset != null && e.keyCode == KeyCode.U)
            {
                ApplyReviewDecision(StoryReviewStatus.Unreviewed, true);
                e.Use();
            }
            else if (_asset != null && e.keyCode == KeyCode.P)
            {
                if (_playing) StopPlaytest(); else StartPlaytest();
                e.Use();
                Repaint();
            }
            else if (_playing && (e.keyCode == KeyCode.Space || e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                TriggerPlaytestPrimaryAction();
                e.Use();
                Repaint();
            }
        }

        private void TriggerPlaytestPrimaryAction()
        {
            if (_predictRound != null && _predictRound.CanSubmit)
            {
                AnswerResult answer = _predictRound.Submit();
                _playShot = LaserSimulator.Simulate(_predictPuzzle.Grid);
                _playResult = answer.IsCorrect ? "✓ Correct!" : "✗ Not quite. The red line is where the laser really went.";
            }
            else if (_routeRound != null && !_routeRound.IsSolved)
            {
                _playShot = _routeRound.Fire();
                if (_routeRound.IsSolved)
                {
                    string stars = new string('★', _routeRound.Stars);
                    _playResult = "✓ Solved in " + _routeRound.Moves + " tap(s), " + _routeRound.Fires + " shot(s)  " + stars + "  (par " + _routeRound.Puzzle.Par + ")" +
                                  (_routeRound.ChosenTarget >= 0 ? "  - exit #" + _routeRound.ChosenTarget : "");
                }
                else
                {
                    _playResult = _playShot.IsValid ? "✗ Missed. The red line shows where it went." : "✗ The laser was lost: " + _playShot.Failure;
                }
            }
        }

        private void DrawReviewBar()
        {
            PuzzleReviewLists lists = PuzzleReviewLists.LoadOrCreate();
            StoryReviewStatus status = lists.GetStatus(_asset);
            List<StoryPuzzleAsset> visible = VisibleLibrary(lists);
            int idx = visible.IndexOf(_asset);

            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

            // Prev / Next navigation
            using (new EditorGUI.DisabledScope(visible.Count == 0 || idx <= 0))
            {
                if (GUILayout.Button("◀ Prev", GUILayout.Width(58f), GUILayout.Height(24f))) StepSelection(-1);
            }
            string posLabel = idx >= 0 ? ((idx + 1) + " / " + visible.Count) : ("– / " + visible.Count);
            var centered = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };
            GUILayout.Label(posLabel, centered, GUILayout.Width(58f), GUILayout.Height(24f));
            using (new EditorGUI.DisabledScope(visible.Count == 0 || (idx >= 0 && idx >= visible.Count - 1)))
            {
                if (GUILayout.Button("Next ▶", GUILayout.Width(58f), GUILayout.Height(24f))) StepSelection(1);
            }

            GUILayout.Space(8f);

            // Current status pill
            Color oldColor = GUI.color;
            if (status == StoryReviewStatus.Approved)
            {
                GUI.color = new Color(0.45f, 1f, 0.6f);
                GUILayout.Label("● LIST: APPROVED", EditorStyles.boldLabel, GUILayout.Width(132f), GUILayout.Height(24f));
            }
            else if (status == StoryReviewStatus.Denied)
            {
                GUI.color = new Color(1f, 0.5f, 0.45f);
                GUILayout.Label("● LIST: DENIED", EditorStyles.boldLabel, GUILayout.Width(132f), GUILayout.Height(24f));
            }
            else
            {
                GUI.color = new Color(0.85f, 0.88f, 0.95f);
                GUILayout.Label("● LIST: UNREVIEWED", EditorStyles.boldLabel, GUILayout.Width(142f), GUILayout.Height(24f));
            }
            GUI.color = oldColor;

            GUILayout.FlexibleSpace();
            GUILayout.Label("Hotkeys: [A] Approve  [D] Deny  [U] Unreview  [↑/↓] Step  [P] Play", EditorStyles.miniLabel, GUILayout.Height(24f));
            GUILayout.Space(6f);

            Color oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.32f, 0.92f, 0.50f);
            if (GUILayout.Button("✓ Approve [A]", GUILayout.Width(104f), GUILayout.Height(24f)))
                ApplyReviewDecision(StoryReviewStatus.Approved, true);

            GUI.backgroundColor = new Color(0.96f, 0.42f, 0.38f);
            if (GUILayout.Button("✕ Deny [D]", GUILayout.Width(92f), GUILayout.Height(24f)))
                ApplyReviewDecision(StoryReviewStatus.Denied, true);

            GUI.backgroundColor = new Color(0.78f, 0.82f, 0.90f);
            using (new EditorGUI.DisabledScope(status == StoryReviewStatus.Unreviewed))
            {
                if (GUILayout.Button("↺ Unreview [U]", GUILayout.Width(102f), GUILayout.Height(24f)))
                    ApplyReviewDecision(StoryReviewStatus.Unreviewed, true);
            }
            GUI.backgroundColor = oldBg;

            EditorGUILayout.EndHorizontal();
        }

        private void DrawLibrary(float width)
        {
            PuzzleReviewLists lists = PuzzleReviewLists.LoadOrCreate();

            int unreviewedCount = 0;
            int approvedCount = 0;
            int deniedCount = 0;
            foreach (StoryPuzzleAsset a in _library)
            {
                if (!MatchesFolderAndSearch(a)) continue;
                StoryReviewStatus s = lists.GetStatus(a);
                if (s == StoryReviewStatus.Approved) approvedCount++;
                else if (s == StoryReviewStatus.Denied) deniedCount++;
                else unreviewedCount++;
            }
            int totalCount = unreviewedCount + approvedCount + deniedCount;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(width));
            EditorGUILayout.LabelField("PUZZLES & REVIEW LISTS", EditorStyles.boldLabel);
            _folderTab = GUILayout.Toolbar(_folderTab, new[] { "All Folders", "Story", "My Bank" });
            _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);

            EditorGUILayout.Space(2f);
            string[] reviewLabels =
            {
                "Unreviewed (" + unreviewedCount + ")",
                "✓ (" + approvedCount + ")",
                "✕ (" + deniedCount + ")",
                "All (" + totalCount + ")"
            };
            int nextTab = GUILayout.Toolbar((int)_reviewTab, reviewLabels);
            if (nextTab != (int)_reviewTab)
            {
                _reviewTab = (ReviewTab)nextTab;
                List<StoryPuzzleAsset> vis = VisibleLibrary(lists);
                if (_asset == null || !vis.Contains(_asset))
                    Select(vis.Count > 0 ? vis[0] : null);
            }

            string listHeading = _reviewTab == ReviewTab.Unreviewed
                ? "Unreviewed Queue (" + unreviewedCount + ")"
                : (_reviewTab == ReviewTab.Approved
                    ? "Approved List (" + approvedCount + ")"
                    : (_reviewTab == ReviewTab.Denied
                        ? "Denied List — Saved for Later (" + deniedCount + ")"
                        : "All Matching Puzzles (" + totalCount + ")"));
            EditorGUILayout.LabelField(listHeading, EditorStyles.miniBoldLabel);

            List<StoryPuzzleAsset> visible = VisibleLibrary(lists);
            _libraryScroll = EditorGUILayout.BeginScrollView(_libraryScroll);
            if (visible.Count == 0)
            {
                GUILayout.Space(8f);
                EditorGUILayout.LabelField("No puzzles in this list.", EditorStyles.centeredGreyMiniLabel);
            }
            foreach (StoryPuzzleAsset asset in visible)
            {
                StoryPanelValidation v = Validation(asset);
                bool ok = v != null && v.IsValid;
                bool selected = asset == _asset;
                StoryReviewStatus st = lists.GetStatus(asset);

                EditorGUILayout.BeginHorizontal(selected ? EditorStyles.helpBox : GUIStyle.none);
                GUI.color = ok ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.45f, 0.4f);
                GUILayout.Label("●", GUILayout.Width(13f));

                if (_reviewTab == ReviewTab.All)
                {
                    GUI.color = st == StoryReviewStatus.Approved
                        ? new Color(0.45f, 1f, 0.6f)
                        : (st == StoryReviewStatus.Denied ? new Color(1f, 0.5f, 0.45f) : new Color(0.7f, 0.7f, 0.75f));
                    string badge = st == StoryReviewStatus.Approved ? "✓" : (st == StoryReviewStatus.Denied ? "✕" : "·");
                    GUILayout.Label(badge, GUILayout.Width(13f));
                }
                GUI.color = Color.white;

                string letter = asset.kind == StoryPanelKind.Predict ? "P" : asset.kind == StoryPanelKind.Route ? "R" : "B";
                int sz = asset.rows != null ? asset.rows.Length : 0;
                if (GUILayout.Button(asset.name + "  [" + letter + " " + sz + "x" + sz + "]", EditorStyles.label))
                    Select(asset);
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("View 3 Lists Asset", EditorStyles.miniButtonLeft))
            {
                Selection.activeObject = lists;
                EditorGUIUtility.PingObject(lists);
            }
            using (new EditorGUI.DisabledScope(visible.Count == 0))
            {
                if (GUILayout.Button("Copy List (" + visible.Count + ")", EditorStyles.miniButtonRight))
                {
                    var sb = new StringBuilder();
                    foreach (StoryPuzzleAsset a in visible)
                        sb.AppendLine(a.name + "\t" + AssetDatabase.GetAssetPath(a));
                    EditorGUIUtility.systemCopyBuffer = sb.ToString();
                    Say("Copied " + visible.Count + " puzzle path(s) from " + _reviewTab + " list.", MessageType.Info);
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("New")) Select(CreateNew("Puzzle", StoryPanelKind.Predict, GridText.Blank(5), ""));
            using (new EditorGUI.DisabledScope(_asset == null))
            {
                if (GUILayout.Button("Duplicate") && _asset != null)
                    Select(CreateNew(_asset.name + "_copy", _asset.kind, (string[])_asset.rows.Clone(), _asset.note));
                if (GUILayout.Button("Delete") && _asset != null &&
                    EditorUtility.DisplayDialog("Delete puzzle", "Delete '" + _asset.name + "'? This cannot be undone.", "Delete", "Cancel"))
                {
                    AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(_asset));
                    Select(null);
                    RefreshLibrary();
                }
            }
            EditorGUILayout.EndHorizontal();
            if (_asset != null)
            {
                EditorGUI.BeginChangeCheck();
                string newName = EditorGUILayout.DelayedTextField("Name", _asset.name);
                if (EditorGUI.EndChangeCheck() && !string.IsNullOrWhiteSpace(newName) && newName != _asset.name)
                {
                    AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(_asset), newName);
                    AssetDatabase.SaveAssets();
                    RefreshLibrary();
                }
            }
            EditorGUILayout.EndVertical();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            EditorGUI.BeginChangeCheck();
            var kind = (StoryPanelKind)EditorGUILayout.EnumPopup(_asset.kind, EditorStyles.toolbarPopup, GUILayout.Width(80f));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(_asset, "Change panel kind");
                _asset.kind = kind;
                MarkDirty();
            }

            int size = _asset.rows != null ? _asset.rows.Length : 5;
            GUILayout.Label("Size", GUILayout.Width(30f));
            for (int s = 4; s <= 9; s++)
            {
                bool on = GUILayout.Toggle(size == s, s.ToString(), EditorStyles.toolbarButton, GUILayout.Width(24f));
                if (on && size != s) Resize(s);
            }

            GUILayout.FlexibleSpace();
            if (!_playing)
            {
                GUILayout.Label("Laser", GUILayout.Width(34f));
                _trace = (Trace)EditorGUILayout.EnumPopup(_trace, EditorStyles.toolbarPopup, GUILayout.Width(88f));
            }
            Color old = GUI.backgroundColor;
            GUI.backgroundColor = _playing ? new Color(1f, 0.7f, 0.3f) : new Color(0.4f, 1f, 0.55f);
            if (GUILayout.Button(_playing ? "■ Stop playtest" : "▶ Playtest", EditorStyles.toolbarButton, GUILayout.Width(110f)))
            {
                if (_playing) StopPlaytest(); else StartPlaytest();
            }
            GUI.backgroundColor = old;
            EditorGUILayout.EndHorizontal();

            if (!_playing) DrawPalette();
        }

        private void DrawPalette()
        {
            EditorGUILayout.BeginHorizontal();
            int tool = GUILayout.Toolbar((int)_tool, new[] { "Paint", "Rotate", "Erase", "Pick" }, GUILayout.Width(250f));
            _tool = (Tool)tool;
            GUILayout.Label("Painting: " + _token, EditorStyles.boldLabel, GUILayout.Width(110f));
            GUILayout.Label("left-drag paints, right-click erases", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            // One button per token, using the game's own sprite
            EditorGUILayout.BeginHorizontal();
            int perRow = Mathf.Max(8, (int)((position.width - 600f) / 40f));
            int n = 0;
            foreach (string token in GridText.AllTokens)
            {
                if (n > 0 && n % perRow == 0)
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                }
                n++;
                Rect r = GUILayoutUtility.GetRect(36f, 36f, GUILayout.Width(36f), GUILayout.Height(36f));
                bool selected = token == _token;
                EditorGUI.DrawRect(r, selected ? new Color(0.3f, 0.9f, 0.5f) : new Color(0.22f, 0.22f, 0.26f));
                Cell cell;
                if (GridText.TryParseToken(token, out cell)) DrawCellContents(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), cell, Pos.Invalid, 0, token);
                if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
                {
                    _token = token;
                    _tool = Tool.Paint;
                    Event.current.Use();
                    Repaint();
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        // ------------------------------------------------------------------ board

        private void DrawBoardArea()
        {
            Rect area = GUILayoutUtility.GetRect(200f, 200f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            int size = _asset.rows != null ? _asset.rows.Length : 5;
            float side = Mathf.Min(area.width, area.height - 40f, 760f);
            var board = new Rect(area.x + (area.width - side) / 2f, area.y + 6f, side, side);
            float cell = side / size;

            EditorGUI.DrawRect(new Rect(board.x - 6f, board.y - 6f, board.width + 12f, board.height + 12f), new Color(0.08f, 0.1f, 0.14f));

            Cell[,] cells = _playing ? PlayCells() : EditCells();
            Pos[] selection = _playing && _predictRound != null ? ToArray(_predictRound.Selection) : new Pos[0];
            Pos[] targets = _playing && _routeRound != null ? ToArray(_routeRound.Puzzle.Targets) : new Pos[0];
            if (!_playing) targets = new Pos[0];

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    var rect = new Rect(board.x + c * cell, board.y + r * cell, cell, cell);
                    DrawBoardCell(rect, cells, new Pos(r, c), size, Array.IndexOf(selection, new Pos(r, c)) >= 0, Array.IndexOf(targets, new Pos(r, c)) >= 0);
                }
            }

            DrawTraceOverlay(board, size);
            HandleBoardInput(board, size, cell);

            // Under-board controls
            Rect controls = new Rect(area.x, board.yMax + 12f, area.width, 24f);
            if (_playing) DrawPlaytestControls(controls);
        }

        private static Pos[] ToArray(IReadOnlyList<Pos> list)
        {
            var array = new Pos[list.Count];
            for (int i = 0; i < array.Length; i++) array[i] = list[i];
            return array;
        }

        private Cell[,] EditCells()
        {
            int size = _asset.rows.Length;
            var cells = new Cell[size, size];
            for (int r = 0; r < size; r++)
            {
                string[] tokens = GridText.Split(_asset.rows[r]);
                for (int c = 0; c < size; c++)
                {
                    Cell cell = Cell.Empty;
                    if (c < tokens.Length && !GridText.TryParseToken(tokens[c], out cell)) cell = Cell.Empty;
                    cells[r, c] = cell;
                }
            }
            return cells;
        }

        private Cell[,] PlayCells()
        {
            if (_routeRound != null) return _routeRound.Grid.ToArray();
            if (_predictPuzzle != null) return _predictPuzzle.Grid.ToArray();
            return EditCells();
        }

        private void DrawBoardCell(Rect rect, Cell[,] cells, Pos pos, int size, bool selected, bool isTarget)
        {
            Cell cell = cells[pos.Row, pos.Col];
            if (cell.Type == CellType.Void)
            {
                if (!_playing)
                {
                    Color voidBg = _hover == pos ? Color.Lerp(new Color(0.05f, 0.06f, 0.09f), Color.white, 0.12f) : new Color(0.05f, 0.06f, 0.09f);
                    EditorGUI.DrawRect(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), voidBg);
                    var voidStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
                    voidStyle.normal.textColor = new Color(1f, 1f, 1f, 0.28f);
                    GUI.Label(rect, "_", voidStyle);
                }
                return;
            }

            bool interior = IsCellInterior(cells, pos, size);
            bool edge = !interior;
            bool corner = edge && CountInteriorNeighbors(cells, pos, size) == 0;
            Color bg = corner ? new Color(0.03f, 0.03f, 0.05f) : edge ? new Color(0.13f, 0.38f, 0.32f) : new Color(0.16f, 0.12f, 0.28f);
            if (!_playing && _hover == pos && !corner) bg = Color.Lerp(bg, Color.white, 0.18f);
            EditorGUI.DrawRect(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), bg);
            if (corner) return;

            string token = GridText.Token(cell);
            DrawCellContents(new Rect(rect.x + 2f, rect.y + 2f, rect.width - 4f, rect.height - 4f), cell, pos, size, token, cells);

            if (selected) DrawOutline(rect, new Color(1f, 0.9f, 0.2f), 4f);
            if (isTarget) DrawOutline(rect, new Color(1f, 0.55f, 0.1f), 4f);
        }

        private static void DrawOutline(Rect r, Color color, float w)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, w), color);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - w, r.width, w), color);
            EditorGUI.DrawRect(new Rect(r.x, r.y, w, r.height), color);
            EditorGUI.DrawRect(new Rect(r.xMax - w, r.y, w, r.height), color);
        }

        /// <summary>Draws one piece with the game's art. <paramref name="pos"/> may be Invalid (palette preview).</summary>
        private void DrawCellContents(Rect rect, Cell cell, Pos pos, int size, string token, Cell[,] boardCells = null)
        {
            if (cell.Type == CellType.Empty) return;
            if (cell.Type == CellType.Void)
            {
                if (!pos.IsValid)
                {
                    EditorGUI.DrawRect(rect, new Color(0.06f, 0.07f, 0.10f));
                    var voidStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
                    voidStyle.normal.textColor = new Color(0.7f, 0.75f, 0.85f);
                    GUI.Label(rect, "_", voidStyle);
                }
                return;
            }

            if (cell.Type == CellType.Entry)
            {
                Direction dir = Direction.Down;
                if (pos.IsValid && size > 0)
                    dir = boardCells != null ? InwardEntryDirection(boardCells, pos, size) : (IsEdge(pos, size) ? PuzzleGrid.DirectionFromEdge(pos, size) : Direction.Down);
                DrawSprite(rect, ObjectVisuals.EntrySprite(), ObjectVisuals.EntryTint(), ObjectVisuals.EntryTurns(dir));
                return;
            }
            if (cell.Type == CellType.Exit)
            {
                // Target mark: an orange ring with a dot
                DrawSprite(new Rect(rect.x + rect.width * 0.12f, rect.y + rect.height * 0.12f, rect.width * 0.76f, rect.height * 0.76f), ProceduralSprites.IconHint, new Color(1f, 0.55f, 0.1f), 0);
                return;
            }
            if (ObjectVisuals.IsDrawn(cell.Type))
            {
                float scale = ObjectVisuals.ObjectScale;
                float inset = rect.width * (1f - scale) / 2f;
                var r = new Rect(rect.x + inset, rect.y + inset, rect.width * scale, rect.height * scale);
                DrawSprite(r, ObjectVisuals.SpriteFor(cell.Type, cell.TeleporterIndex, false), ObjectVisuals.TintFor(cell.Type, cell.TeleporterIndex), ObjectVisuals.QuarterTurns(cell.Type, cell.Orientation));
            }
            if (rect.width >= 34f)
            {
                var style = new GUIStyle(EditorStyles.miniLabel) { fontSize = 9, alignment = TextAnchor.LowerLeft };
                style.normal.textColor = new Color(1f, 1f, 1f, 0.7f);
                GUI.Label(new Rect(rect.x + 2f, rect.y, rect.width, rect.height - 1f), token, style);
            }
        }

        private static bool IsEdge(Pos p, int size)
        {
            return p.Row == 0 || p.Col == 0 || p.Row == size - 1 || p.Col == size - 1;
        }

        private static bool IsCellInterior(Cell[,] cells, Pos p, int size)
        {
            return p.Row > 0 && p.Row < size - 1 && p.Col > 0 && p.Col < size - 1 &&
                   cells[p.Row, p.Col].Type != CellType.Void &&
                   cells[p.Row - 1, p.Col].Type != CellType.Void &&
                   cells[p.Row + 1, p.Col].Type != CellType.Void &&
                   cells[p.Row, p.Col - 1].Type != CellType.Void &&
                   cells[p.Row, p.Col + 1].Type != CellType.Void;
        }

        private static int CountInteriorNeighbors(Cell[,] cells, Pos p, int size)
        {
            int count = 0;
            if (IsCellInterior(cells, new Pos(p.Row - 1, p.Col), size)) count++;
            if (IsCellInterior(cells, new Pos(p.Row + 1, p.Col), size)) count++;
            if (IsCellInterior(cells, new Pos(p.Row, p.Col - 1), size)) count++;
            if (IsCellInterior(cells, new Pos(p.Row, p.Col + 1), size)) count++;
            return count;
        }

        private static Direction InwardEntryDirection(Cell[,] cells, Pos edge, int size)
        {
            if (IsCellInterior(cells, new Pos(edge.Row + 1, edge.Col), size)) return Direction.Down;
            if (IsCellInterior(cells, new Pos(edge.Row - 1, edge.Col), size)) return Direction.Up;
            if (IsCellInterior(cells, new Pos(edge.Row, edge.Col + 1), size)) return Direction.Right;
            if (IsCellInterior(cells, new Pos(edge.Row, edge.Col - 1), size)) return Direction.Left;
            return IsEdge(edge, size) ? PuzzleGrid.DirectionFromEdge(edge, size) : Direction.Down;
        }

        private static void DrawSprite(Rect rect, Sprite sprite, Color tint, int quarterTurns)
        {
            if (sprite == null || sprite.texture == null) return;
            Texture2D tex = sprite.texture;
            Rect sr = sprite.rect;
            var uv = new Rect(sr.x / tex.width, sr.y / tex.height, sr.width / tex.width, sr.height / tex.height);
            Matrix4x4 old = GUI.matrix;
            Color oldColor = GUI.color;
            if (quarterTurns != 0) GUIUtility.RotateAroundPivot(quarterTurns * 90f, rect.center);
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(rect, tex, uv, true);
            GUI.color = oldColor;
            GUI.matrix = old;
        }

        private void DrawTraceOverlay(Rect board, int size)
        {
            SimulationResult sim = null;
            if (_playing) sim = _playShot;
            else if (_trace != Trace.Off) sim = TraceFor(_trace);
            if (sim == null) return;

            float cell = board.width / size;
            Handles.BeginGUI();
            Handles.color = _playing ? new Color(1f, 0.35f, 0.3f, 0.9f) : (_trace == Trace.Solution ? new Color(0.3f, 1f, 0.5f, 0.9f) : new Color(1f, 0.35f, 0.3f, 0.9f));
            foreach (List<Pos> path in sim.GetFullPositionPaths())
            {
                if (path.Count == 0) continue;
                var points = new List<Vector3>();
                for (int i = 0; i < path.Count; i++)
                {
                    Pos p = path[i];
                    points.Add(new Vector3(board.x + (p.Col + 0.5f) * cell, board.y + (p.Row + 0.5f) * cell, 0f));
                }
                if (points.Count >= 2) Handles.DrawAAPolyLine(4f, points.ToArray());
            }
            Handles.EndGUI();
        }

        private SimulationResult TraceFor(Trace mode)
        {
            StoryPanelValidation v = Validation(_asset);
            if (v == null || !v.IsValid) return null;
            if (mode == Trace.Solution) return v.Trace;
            try
            {
                return LaserSimulator.Simulate(GridText.Parse(_asset.rows));
            }
            catch (Exception)
            {
                return null;
            }
        }

        // ------------------------------------------------------------------ board input

        private void HandleBoardInput(Rect board, int size, float cell)
        {
            Event e = Event.current;
            _hover = Pos.Invalid;
            if (!board.Contains(e.mousePosition)) return;
            var pos = new Pos((int)((e.mousePosition.y - board.y) / cell), (int)((e.mousePosition.x - board.x) / cell));
            if (pos.Row < 0 || pos.Col < 0 || pos.Row >= size || pos.Col >= size) return;
            _hover = pos;
            if (e.type == EventType.MouseMove) Repaint();

            if (e.type != EventType.MouseDown && e.type != EventType.MouseDrag) return;

            if (_playing)
            {
                if (e.type == EventType.MouseDown && e.button == 0) PlayClick(pos);
                e.Use();
                return;
            }

            if (e.button == 0 || e.button == 1)
            {
                bool erase = e.button == 1 || _tool == Tool.Erase;
                if (e.type == EventType.MouseDown && !erase && _tool == Tool.Pick)
                {
                    string[] tokens = GridText.Split(_asset.rows[pos.Row]);
                    if (pos.Col < tokens.Length && tokens[pos.Col] != ".") { _token = tokens[pos.Col]; _tool = Tool.Paint; }
                }
                else if (_tool == Tool.Rotate && !erase)
                {
                    if (e.type == EventType.MouseDown) RotateAt(pos);
                }
                else if (_tool != Tool.Pick || erase)
                {
                    PaintAt(pos, erase ? "." : _token);
                }
                e.Use();
                Repaint();
            }
        }

        private string[][] ReadTokens()
        {
            int size = _asset.rows.Length;
            var tokens = new string[size][];
            for (int r = 0; r < size; r++)
            {
                string[] parts = GridText.Split(_asset.rows[r]);
                tokens[r] = new string[size];
                for (int c = 0; c < size; c++) tokens[r][c] = c < parts.Length ? parts[c] : ".";
            }
            return tokens;
        }

        private void WriteTokens(string[][] tokens, string undoName)
        {
            Undo.RecordObject(_asset, undoName);
            var rows = new string[tokens.Length];
            for (int r = 0; r < rows.Length; r++) rows[r] = string.Join(" ", tokens[r]);
            _asset.rows = rows;
            MarkDirty();
        }

        private void PaintAt(Pos pos, string token)
        {
            int size = _asset.rows.Length;
            Cell cell;
            if (!GridText.TryParseToken(token, out cell)) return;

            if (token != "." && token != "_")
            {
                Cell[,] current = EditCells();
                current[pos.Row, pos.Col] = Cell.Empty;
                bool interior = IsCellInterior(current, pos, size);
                bool edge = !interior;
                bool corner = edge && CountInteriorNeighbors(current, pos, size) == 0;

                if (corner) { Say("Corners are always empty.", MessageType.Info); return; }
                bool edgeToken = cell.Type == CellType.Entry || cell.Type == CellType.Exit;
                if (edgeToken && !edge) { Say("The entry (E) and exits (X) go on an edge cell.", MessageType.Info); return; }
                if (!edgeToken && edge) { Say("Pieces go inside the board; the edge is for the entry and exits.", MessageType.Info); return; }
            }

            string[][] tokens = ReadTokens();
            if (tokens[pos.Row][pos.Col] == token) return;
            if (cell.Type == CellType.Entry)
            {
                for (int r = 0; r < size; r++)
                    for (int c = 0; c < size; c++)
                        if (tokens[r][c] == "E") tokens[r][c] = ".";
            }
            tokens[pos.Row][pos.Col] = token;
            WriteTokens(tokens, "Paint cell");
            Say("", MessageType.None);
        }

        private void RotateAt(Pos pos)
        {
            string[][] tokens = ReadTokens();
            Cell cell;
            if (!GridText.TryParseToken(tokens[pos.Row][pos.Col], out cell)) return;
            string rotated = tokens[pos.Row][pos.Col];
            if (cell.Type == CellType.Teleporter)
            {
                rotated = "t" + ((cell.TeleporterIndex + 1) % 5);
            }
            else if (cell.Orientation != Orientation.None)
            {
                Orientation o = cell.Orientation;
                for (int i = 0; i < 4; i++)
                {
                    o = o.RotateClockwise();
                    string t = GridText.Token(new Cell(cell.Type, o, cell.TeleporterIndex));
                    if (t != tokens[pos.Row][pos.Col]) { rotated = t; break; }
                }
            }
            if (rotated == tokens[pos.Row][pos.Col]) return;
            tokens[pos.Row][pos.Col] = rotated;
            WriteTokens(tokens, "Rotate piece");
        }

        private void Resize(int target)
        {
            string[][] old = ReadTokens();
            string[] blank = GridText.Blank(target);
            var tokens = new string[target][];
            for (int r = 0; r < target; r++)
            {
                string[] parts = GridText.Split(blank[r]);
                tokens[r] = parts;
                if (r < old.Length)
                    for (int c = 0; c < target && c < old.Length; c++)
                        if (old[r][c] != "E" && old[r][c] != "X") tokens[r][c] = old[r][c];
            }
            // keep the entry on the top edge, centred
            WriteTokens(tokens, "Resize board");
            Say("Resized to " + target + "x" + target + ". Edge markers (entry/exit) were reset; re-place them.", MessageType.Info);
        }

        private void MarkDirty()
        {
            EditorUtility.SetDirty(_asset);
            _validationCache.Remove(_asset.GetInstanceID());
            StopPlaytest();
        }

        // ------------------------------------------------------------------ playtest

        private void StartPlaytest()
        {
            StoryPanelValidation v = Validation(_asset);
            if (v == null || !v.IsValid)
            {
                Say("Fix the errors first: the puzzle must be valid to playtest.", MessageType.Warning);
                return;
            }
            StoryPanelSpec spec = _asset.ToSpec();
            _predictRound = null;
            _routeRound = null;
            _predictPuzzle = null;
            _playShot = null;
            _playResult = "";
            if (_asset.kind == StoryPanelKind.Predict)
            {
                _predictPuzzle = spec.CreatePredict();
                _predictRound = new PuzzleRound(_predictPuzzle);
            }
            else
            {
                _routeRound = new RouteRound(spec.CreateRoute());
            }
            _playing = true;
        }

        private void StopPlaytest()
        {
            _playing = false;
            _predictRound = null;
            _routeRound = null;
            _predictPuzzle = null;
            _playShot = null;
            _playResult = "";
        }

        private void PlayClick(Pos pos)
        {
            if (_predictRound != null)
            {
                if (_predictRound.IsAnswered) return;
                _predictRound.Toggle(pos);
            }
            else if (_routeRound != null && !_routeRound.IsSolved)
            {
                _routeRound.Rotate(pos);
                _playShot = null;
                _playResult = "";
            }
            Repaint();
        }

        private void DrawPlaytestControls(Rect area)
        {
            GUILayout.BeginArea(new Rect(area.x, area.y, area.width, 60f));
            EditorGUILayout.BeginHorizontal();
            if (_predictRound != null)
            {
                using (new EditorGUI.DisabledScope(!_predictRound.CanSubmit))
                {
                    if (GUILayout.Button("Check answer", GUILayout.Height(24f)))
                    {
                        AnswerResult answer = _predictRound.Submit();
                        _playShot = LaserSimulator.Simulate(_predictPuzzle.Grid);
                        _playResult = answer.IsCorrect ? "✓ Correct!" : "✗ Not quite. The red line is where the laser really went.";
                    }
                }
                if (GUILayout.Button("Try again", GUILayout.Height(24f)))
                {
                    _predictRound = new PuzzleRound(_predictPuzzle);
                    _playShot = null;
                    _playResult = "";
                }
            }
            else if (_routeRound != null)
            {
                using (new EditorGUI.DisabledScope(_routeRound.IsSolved))
                {
                    if (GUILayout.Button("Fire", GUILayout.Height(24f)))
                    {
                        _playShot = _routeRound.Fire();
                        if (_routeRound.IsSolved)
                        {
                            string stars = new string('★', _routeRound.Stars);
                            _playResult = "✓ Solved in " + _routeRound.Moves + " tap(s), " + _routeRound.Fires + " shot(s)  " + stars + "  (par " + _routeRound.Puzzle.Par + ")" +
                                          (_routeRound.ChosenTarget >= 0 ? "  - exit #" + _routeRound.ChosenTarget : "");
                        }
                        else
                        {
                            _playResult = _playShot.IsValid ? "✗ Missed. The red line shows where it went." : "✗ The laser was lost: " + _playShot.Failure;
                        }
                    }
                    if (GUILayout.Button("Reset pieces", GUILayout.Height(24f)))
                    {
                        _routeRound.Reset();
                        _playShot = null;
                        _playResult = "";
                    }
                }
                if (_routeRound.IsSolved && GUILayout.Button("Play again", GUILayout.Height(24f)))
                {
                    _routeRound = new RouteRound(_asset.ToSpec().CreateRoute());
                    _playShot = null;
                    _playResult = "";
                }
            }
            EditorGUILayout.EndHorizontal();
            if (!string.IsNullOrEmpty(_playResult)) EditorGUILayout.LabelField(_playResult, EditorStyles.boldLabel);
            GUILayout.EndArea();
        }

        // ------------------------------------------------------------------ sidebar

        private void DrawSidebar(float width)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(width));
            _sidebarScroll = EditorGUILayout.BeginScrollView(_sidebarScroll);

            StoryPanelValidation v = Validation(_asset);
            DrawValidation(v);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Designer note (never shown to players)", EditorStyles.miniBoldLabel);
            EditorGUI.BeginChangeCheck();
            string note = EditorGUILayout.TextArea(_asset.note ?? "", GUILayout.Height(54f));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(_asset, "Edit note");
                _asset.note = note;
                EditorUtility.SetDirty(_asset);
            }

            EditorGUILayout.Space(6f);
            _toolsFoldout = EditorGUILayout.Foldout(_toolsFoldout, "Tools", true);
            if (_toolsFoldout) DrawTools(v);

            EditorGUILayout.Space(6f);
            _placementFoldout = EditorGUILayout.Foldout(_placementFoldout, "Place in the facility", true);
            if (_placementFoldout) DrawPlacement();

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawValidation(StoryPanelValidation v)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (v.IsValid)
            {
                GUI.color = new Color(0.5f, 1f, 0.6f);
                EditorGUILayout.LabelField("✓ Valid puzzle", EditorStyles.boldLabel);
                GUI.color = Color.white;
                if (_asset.kind != StoryPanelKind.Predict)
                {
                    EditorGUILayout.LabelField("Par: " + v.Par + " tap(s)");
                    if (v.PiecesToTurn != null && v.PiecesToTurn.Count > 0)
                        EditorGUILayout.LabelField("Turn: " + string.Join(", ", v.PiecesToTurn));
                }
                if (v.Exits != null)
                    EditorGUILayout.LabelField(_asset.kind == StoryPanelKind.Predict ? "The laser leaves at: " + string.Join(", ", v.Exits) : "Target exit(s): " + string.Join(", ", v.Exits));
                if (_asset.kind == StoryPanelKind.Branch && v.Exits != null)
                {
                    EditorGUILayout.HelpBox("Branch exit numbers (used by doors and cables): " + ExitNumbers(v.Exits), MessageType.None);
                }
                if (v.Trace != null)
                {
                    int steps = 0;
                    foreach (Beam b in v.Trace.Beams) steps += b.Steps.Count;
                    EditorGUILayout.LabelField("Laser path: " + steps + " steps, " + v.Trace.Beams.Count + " beam(s)");
                }
            }
            else
            {
                GUI.color = new Color(1f, 0.5f, 0.45f);
                EditorGUILayout.LabelField("✗ Not playable yet", EditorStyles.boldLabel);
                GUI.color = Color.white;
                foreach (string error in v.Errors) EditorGUILayout.LabelField("• " + error, EditorStyles.wordWrappedLabel);
            }
            foreach (string warning in v.Warnings) EditorGUILayout.LabelField("⚠ " + warning, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndVertical();
        }

        private static string ExitNumbers(IReadOnlyList<Pos> exits)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < exits.Count; i++) sb.Append(i == 0 ? "" : "   ").Append("#").Append(i).Append(" = ").Append(exits[i]);
            return sb.ToString();
        }

        private void DrawTools(StoryPanelValidation v)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear board"))
            {
                if (EditorUtility.DisplayDialog("Clear board", "Reset to a blank board?", "Clear", "Cancel"))
                {
                    Undo.RecordObject(_asset, "Clear board");
                    _asset.rows = GridText.Blank(_asset.rows.Length);
                    MarkDirty();
                }
            }
            if (GUILayout.Button("Select asset")) Selection.activeObject = _asset;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Copy board"))
            {
                EditorGUIUtility.systemCopyBuffer = string.Join("\n", _asset.rows);
                Say("Board copied.", MessageType.Info);
            }
            if (GUILayout.Button("Paste board"))
            {
                string[] rows;
                string error;
                if (TryExtractRows(EditorGUIUtility.systemCopyBuffer, out rows, out error))
                {
                    Undo.RecordObject(_asset, "Paste board");
                    _asset.rows = rows;
                    MarkDirty();
                    Say("Pasted a " + rows.Length + "x" + rows.Length + " board.", MessageType.Info);
                }
                else Say("Could not paste: " + error, MessageType.Warning);
            }
            if (GUILayout.Button("Copy as C#"))
            {
                EditorGUIUtility.systemCopyBuffer = AsStarterSnippet();
                Say("StoryStarter snippet copied.", MessageType.Info);
            }
            EditorGUILayout.EndHorizontal();

            using (new EditorGUI.DisabledScope(_asset.kind != StoryPanelKind.Predict || !v.IsValid))
            {
                EditorGUILayout.BeginHorizontal();
                _convertTaps = EditorGUILayout.IntSlider("Make Route: scramble", _convertTaps, 1, 4);
                if (GUILayout.Button("Make Route", GUILayout.Width(90f))) ConvertToRoute(v);
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.HelpBox("Make Route: turns this Predict board into a Route puzzle. It marks where the laser leaves with an X and scrambles some mirrors on the beam's path, so the player has to turn them back.", MessageType.None);
            EditorGUILayout.EndVertical();
        }

        private void ConvertToRoute(StoryPanelValidation v)
        {
            string[][] original = ReadTokens();
            int size = original.Length;
            var candidates = new List<Pos>();
            foreach (Beam beam in v.Trace.Beams)
                foreach (BeamStep step in beam.Steps)
                    if (step.Position.Row > 0 && step.Position.Col > 0 && step.Position.Row < size - 1 && step.Position.Col < size - 1 &&
                        RoutePuzzle.IsTappable(step.CellType) && !candidates.Contains(step.Position))
                        candidates.Add(step.Position);
            if (candidates.Count == 0)
            {
                Say("No turnable pieces (mirrors, tunnels, corner pieces) on the laser's path to scramble.", MessageType.Warning);
                return;
            }

            for (int attempt = 0; attempt < 80; attempt++)
            {
                string[][] tokens = ReadTokens();
                int count = Mathf.Min(_convertTaps, candidates.Count);
                var pool = new List<Pos>(candidates);
                for (int i = 0; i < count; i++)
                {
                    int pick = Random.Range(0, pool.Count);
                    Pos p = pool[pick];
                    pool.RemoveAt(pick);
                    Cell cell;
                    if (!GridText.TryParseToken(tokens[p.Row][p.Col], out cell)) continue;
                    int turns = Random.Range(1, RoutePuzzle.OrientationCount(cell.Type));
                    tokens[p.Row][p.Col] = GridText.Token(new Cell(cell.Type, cell.Orientation.RotateClockwise(turns), cell.TeleporterIndex));
                }
                foreach (Pos exit in v.Exits) tokens[exit.Row][exit.Col] = "X";

                var rows = new string[size];
                for (int r = 0; r < size; r++) rows[r] = string.Join(" ", tokens[r]);
                StoryPanelValidation check = new StoryPanelSpec(StoryPanelKind.Route, rows).Validate();
                if (check.IsValid)
                {
                    Undo.RecordObject(_asset, "Make Route");
                    _asset.kind = StoryPanelKind.Route;
                    _asset.rows = rows;
                    MarkDirty();
                    Say("Made a Route puzzle with par " + check.Par + ". Press again for a different scramble.", MessageType.Info);
                    return;
                }
            }
            Say("Could not find a scramble that works; try a different number of taps.", MessageType.Warning);
        }

        private string AsStarterSnippet()
        {
            var sb = new StringBuilder();
            sb.Append("new StoryStarterPanel(\"").Append(_asset.name).Append("\", \"Wing\", StoryPanelKind.").Append(_asset.kind)
              .Append(",\n    \"").Append((_asset.note ?? "").Replace("\"", "\\\"").Replace("\n", " ")).Append("\", false,\n");
            for (int i = 0; i < _asset.rows.Length; i++)
                sb.Append("    \"").Append(_asset.rows[i].Replace("\\", "\\\\")).Append("\"").Append(i < _asset.rows.Length - 1 ? ",\n" : "),\n");
            return sb.ToString();
        }

        /// <summary>
        /// Finds a square board in pasted text. Understands plain rows, C# string lines ("... ", with doubled backslashes) and
        /// markdown code fences, so boards from LevelIdeas/ideas.md can be pasted straight in.
        /// </summary>
        public static bool TryExtractRows(string text, out string[] rows, out string error)
        {
            rows = null;
            error = "nothing on the clipboard";
            if (string.IsNullOrWhiteSpace(text)) return false;

            var block = new List<string>();
            foreach (string raw in text.Replace("\r", "").Split('\n'))
            {
                string line = raw.Trim();
                if (line.StartsWith("```", StringComparison.Ordinal)) { if (block.Count > 0) break; continue; }
                if (line.Length > 0 && line[0] == '"')
                {
                    int end = line.LastIndexOf('"');
                    if (end > 0) line = line.Substring(1, end - 1).Replace("\\\\", "\\");
                }
                string[] tokens = GridText.Split(line);
                bool allValid = tokens.Length > 0;
                foreach (string token in tokens)
                {
                    Cell cell;
                    if (!GridText.TryParseToken(token, out cell)) { allValid = false; break; }
                }
                if (allValid) block.Add(string.Join(" ", tokens));
                else if (block.Count > 0) break;
            }

            if (block.Count == 0) { error = "no board found (rows of tokens such as '. E . . .')"; return false; }
            int size = block.Count;
            foreach (string row in block)
                if (GridText.Split(row).Length != size) { error = "the board is not square (" + size + " rows but a row has " + GridText.Split(row).Length + " cells)"; return false; }
            rows = block.ToArray();
            return true;
        }

        // ------------------------------------------------------------------ placement

        private void DrawPlacement()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.HelpBox("Pick a spot on the map. The facility builder adds a kiosk here every time you rebuild the scene, so your panel is never lost. Keep clear of existing kiosks (about 1.6 units).", MessageType.None);

            _placeId = EditorGUILayout.TextField("Panel id", string.IsNullOrEmpty(_placeId) ? "U_" + _asset.name : _placeId);
            _placeWing = EditorGUILayout.TextField("Wing label", _placeWing);
            _placePoweredBy = EditorGUILayout.TextField("Powered by", _placePoweredBy);
            _placePos = EditorGUILayout.Vector2Field("Position", _placePos);

            CustomPanelPlacements placements = CustomPanelPlacements.Load();
            DrawMiniMap(placements);

            StoryRoom room = StoryRooms.At(_placePos);
            EditorGUILayout.LabelField(room != null ? "In room: " + room.Id : "⚠ Outside every room: pick a spot inside a room.", EditorStyles.miniLabel);

            using (new EditorGUI.DisabledScope(room == null || string.IsNullOrWhiteSpace(_placeId)))
            {
                if (GUILayout.Button("Place / move this puzzle here"))
                {
                    CustomPanelPlacements asset = CustomPanelPlacements.LoadOrCreate();
                    Undo.RecordObject(asset, "Place panel");
                    CustomPanelPlacements.Entry entry = asset.entries.Find(e => e.puzzle == _asset);
                    if (entry == null)
                    {
                        entry = new CustomPanelPlacements.Entry();
                        asset.entries.Add(entry);
                    }
                    entry.puzzle = _asset;
                    entry.panelId = _placeId.Trim();
                    entry.wing = _placeWing;
                    entry.poweredBy = _placePoweredBy;
                    entry.position = _placePos;
                    EditorUtility.SetDirty(asset);
                    AssetDatabase.SaveAssets();
                    Say("Placed '" + _asset.name + "'. Rebuild the facility scene to see it.", MessageType.Info);
                }
            }

            if (placements != null && placements.entries.Count > 0)
            {
                EditorGUILayout.LabelField("Your placed panels", EditorStyles.miniBoldLabel);
                for (int i = 0; i < placements.entries.Count; i++)
                {
                    CustomPanelPlacements.Entry entry = placements.entries[i];
                    EditorGUILayout.BeginHorizontal();
                    string label = entry.panelId + "  " + entry.position;
                    if (GUILayout.Button(label, EditorStyles.label)) { if (entry.puzzle != null) Select(entry.puzzle); _placePos = entry.position; _placeId = entry.panelId; _placeWing = entry.wing; _placePoweredBy = entry.poweredBy; }
                    if (GUILayout.Button("✕", GUILayout.Width(24f)))
                    {
                        Undo.RecordObject(placements, "Remove placement");
                        placements.entries.RemoveAt(i);
                        EditorUtility.SetDirty(placements);
                        AssetDatabase.SaveAssets();
                        break;
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }

            if (GUILayout.Button("Rebuild facility scene now"))
            {
                AssetDatabase.SaveAssets();
                EditorApplication.ExecuteMenuItem("LaserTrace/Build MVP Scenes");
            }
            EditorGUILayout.EndVertical();
        }

        private void DrawMiniMap(CustomPanelPlacements placements)
        {
            Rect extent = StoryRooms.Extent();
            float width = 300f;
            float scale = (width - 8f) / extent.width;
            Rect map = GUILayoutUtility.GetRect(width, extent.height * scale + 8f, GUILayout.Width(width));
            EditorGUI.DrawRect(map, new Color(0.06f, 0.07f, 0.1f));

            Func<Vector2, Vector2> toScreen = world => new Vector2(map.x + 4f + (world.x - extent.xMin) * scale, map.y + 4f + (extent.yMax - world.y) * scale);
            foreach (StoryRoom room in StoryRooms.All)
            {
                Vector2 a = toScreen(new Vector2(room.Bounds.xMin, room.Bounds.yMax));
                Color c = room.Tint;
                EditorGUI.DrawRect(new Rect(a.x, a.y, room.Bounds.width * scale, room.Bounds.height * scale), new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, 1f));
            }
            if (placements != null)
                foreach (CustomPanelPlacements.Entry entry in placements.entries)
                {
                    Vector2 p = toScreen(entry.position);
                    EditorGUI.DrawRect(new Rect(p.x - 3f, p.y - 3f, 6f, 6f), new Color(1f, 0.85f, 0.2f));
                }
            Vector2 cur = toScreen(_placePos);
            EditorGUI.DrawRect(new Rect(cur.x - 4f, cur.y - 4f, 8f, 8f), new Color(0.3f, 0.9f, 1f));

            Event e = Event.current;
            if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && map.Contains(e.mousePosition))
            {
                float x = (e.mousePosition.x - map.x - 4f) / scale + extent.xMin;
                float y = extent.yMax - (e.mousePosition.y - map.y - 4f) / scale;
                _placePos = new Vector2(Mathf.Round(x * 2f) / 2f, Mathf.Round(y * 2f) / 2f);
                StoryRoom room = StoryRooms.At(_placePos);
                if (room != null && string.IsNullOrEmpty(_placeWing)) _placeWing = room.Id.ToUpperInvariant().Replace('_', ' ');
                e.Use();
                Repaint();
            }
        }

        // ------------------------------------------------------------------ status

        private void Say(string message, MessageType type)
        {
            _message = message;
            _messageType = type;
        }

        private void DrawStatusBar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            string where = _hover.IsValid ? "cell " + _hover + "    " : "";
            GUILayout.Label(where + (string.IsNullOrEmpty(_message) ? (_playing ? "Playtest: click the edge to pick where the laser leaves (Predict), or click pieces to turn them (Route/Branch)." : "Left-drag paints, right-click erases.") : _message), EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }
    }
}
