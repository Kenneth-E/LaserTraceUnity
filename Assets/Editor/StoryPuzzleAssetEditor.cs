using System;
using System.Collections.Generic;
using System.IO;
using LaserTrace.Core;
using LaserTrace.Presentation;
using UnityEditor;
using UnityEngine;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Custom Inspector for <see cref="StoryPuzzleAsset"/>: provides an interactive visual grid painter,
    /// palette of cell tokens, instant validation (solvability, par, trace length, error messages), and test solve previews.
    /// </summary>
    [CustomEditor(typeof(StoryPuzzleAsset))]
    public sealed class StoryPuzzleAssetEditor : Editor
    {
        private static readonly string[] PaletteTokens =
        {
            ".", "_", "E", "X", "/", "\\",
            "Dtl", "Dtr", "Dbr", "Dbl",
            "R", "r", "-", "|",
            "t0", "t1", "t2", "#"
        };

        private static readonly string[] PaletteLabels =
        {
            "Empty (.)", "Void (_)", "Entry (E)", "Exit (X)", "Mirror (/)", "Mirror (\\)",
            "Dir TL", "Dir TR", "Dir BR", "Dir BL",
            "Rot CW (R)", "Rot CCW (r)", "Split -", "Split |",
            "Teleport 0", "Teleport 1", "Teleport 2", "Wall (#)"
        };

        private static int _selectedPaletteIndex = 0;
        private bool _showTraceDetails = false;

        public override void OnInspectorGUI()
        {
            var asset = (StoryPuzzleAsset)target;
            serializedObject.Update();

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("STORY PUZZLE AUTHORING", EditorStyles.boldLabel);
            if (GUILayout.Button("Open in Panel Studio  (visual editor, playtest, placement)", GUILayout.Height(28)))
                PanelStudioWindow.OpenWith(asset);

            DrawReviewStatusRow(asset);
            EditorGUILayout.Space(4);

            // Kind and Note
            asset.kind = (StoryPanelKind)EditorGUILayout.EnumPopup("Puzzle Kind", asset.kind);
            EditorGUILayout.LabelField("Designer Note:");
            asset.note = EditorGUILayout.TextArea(asset.note, GUILayout.Height(45));

            EditorGUILayout.Space(8);

            // Grid size & management
            int currentSize = asset.rows != null && asset.rows.Length > 0 ? asset.rows.Length : 5;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Grid Size: " + currentSize + "x" + currentSize, EditorStyles.boldLabel, GUILayout.Width(150));
            if (GUILayout.Button("4x4", EditorStyles.miniButtonLeft)) ResizeGrid(asset, 4);
            if (GUILayout.Button("5x5", EditorStyles.miniButtonMid)) ResizeGrid(asset, 5);
            if (GUILayout.Button("6x6", EditorStyles.miniButtonMid)) ResizeGrid(asset, 6);
            if (GUILayout.Button("7x7", EditorStyles.miniButtonMid)) ResizeGrid(asset, 7);
            if (GUILayout.Button("8x8", EditorStyles.miniButtonRight)) ResizeGrid(asset, 8);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6);

            // Palette toolbar
            EditorGUILayout.LabelField("Click-to-Paint Palette (Current: " + PaletteTokens[_selectedPaletteIndex] + "):", EditorStyles.boldLabel);
            int cols = 5;
            for (int i = 0; i < PaletteTokens.Length; i += cols)
            {
                EditorGUILayout.BeginHorizontal();
                for (int j = 0; j < cols && (i + j) < PaletteTokens.Length; j++)
                {
                    int index = i + j;
                    bool isSelected = index == _selectedPaletteIndex;
                    GUI.backgroundColor = isSelected ? new Color(0.3f, 0.9f, 0.5f) : Color.white;
                    if (GUILayout.Button(PaletteLabels[index], GUILayout.Height(24)))
                    {
                        _selectedPaletteIndex = index;
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space(8);

            // Interactive Grid
            DrawInteractiveGrid(asset);

            EditorGUILayout.Space(10);

            // Validation & Real-time Feedback
            DrawValidationSection(asset);

            EditorGUILayout.Space(10);

            // Actions & Helpers
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear to Blank"))
            {
                if (EditorUtility.DisplayDialog("Clear Board", "Reset this puzzle to a blank board?", "Clear", "Cancel"))
                {
                    Undo.RecordObject(asset, "Clear Puzzle");
                    asset.rows = GridText.Blank(currentSize);
                    EditorUtility.SetDirty(asset);
                }
            }
            if (GUILayout.Button("Reset from Starter Template"))
            {
                ResetFromStarter(asset);
            }
            if (GUILayout.Button("Generate All Starter Assets"))
            {
                GenerateAllStarterAssets();
            }
            EditorGUILayout.EndHorizontal();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(asset);
            }
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawInteractiveGrid(StoryPuzzleAsset asset)
        {
            if (asset.rows == null || asset.rows.Length == 0)
                asset.rows = GridText.Blank(5);

            int size = asset.rows.Length;
            string[][] gridCells = new string[size][];
            for (int r = 0; r < size; r++)
            {
                string rowStr = r < asset.rows.Length ? asset.rows[r] : "";
                string[] parts = rowStr.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != size)
                {
                    Array.Resize(ref parts, size);
                    for (int c = 0; c < size; c++) if (string.IsNullOrEmpty(parts[c])) parts[c] = ".";
                }
                gridCells[r] = parts;
            }

            EditorGUILayout.LabelField("Click cell to Paint with selected token; Right-click to clear to empty (.):", EditorStyles.miniLabel);

            float cellSize = Mathf.Min(48f, (EditorGUIUtility.currentViewWidth - 40f) / size);

            for (int r = 0; r < size; r++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                for (int c = 0; c < size; c++)
                {
                    string token = gridCells[r][c] ?? ".";
                    Color cellColor = GetColorForToken(token);
                    GUI.backgroundColor = cellColor;

                    Rect rect = GUILayoutUtility.GetRect(cellSize, cellSize, GUILayout.Width(cellSize), GUILayout.Height(cellSize));
                    Event ev = Event.current;

                    if (ev.type == EventType.MouseDown && rect.Contains(ev.mousePosition))
                    {
                        Undo.RecordObject(asset, "Edit Puzzle Cell");
                        if (ev.button == 0) // Left click
                        {
                            gridCells[r][c] = PaletteTokens[_selectedPaletteIndex];
                        }
                        else if (ev.button == 1) // Right click
                        {
                            gridCells[r][c] = ".";
                        }
                        SaveCellsToAsset(asset, gridCells);
                        ev.Use();
                        GUI.changed = true;
                    }

                    GUI.Box(rect, token, GetCellStyle(token));
                }
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
        }

        private static GUIStyle GetCellStyle(string token)
        {
            var style = new GUIStyle(GUI.skin.button);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 13;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = (token == "." || token == "_") ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
            return style;
        }

        private static Color GetColorForToken(string token)
        {
            if (token == "_") return new Color(0.08f, 0.09f, 0.11f);
            if (string.IsNullOrEmpty(token) || token == ".") return new Color(0.2f, 0.22f, 0.26f);
            if (token == "E") return new Color(1f, 0.55f, 0.15f);
            if (token == "X") return new Color(0.15f, 0.85f, 0.35f);
            if (token == "/" || token == "\\") return new Color(0.25f, 0.65f, 0.95f);
            if (token.StartsWith("D")) return new Color(0.85f, 0.75f, 0.2f);
            if (token == "R") return new Color(0.3f, 0.75f, 0.9f);
            if (token == "r") return new Color(0.9f, 0.4f, 0.7f);
            if (token == "-" || token == "|" || token.StartsWith("S")) return new Color(0.55f, 0.35f, 0.85f);
            if (token.StartsWith("t")) return new Color(0.95f, 0.3f, 0.5f);
            if (token == "#") return new Color(0.4f, 0.4f, 0.4f);
            return new Color(0.3f, 0.3f, 0.3f);
        }

        private static void SaveCellsToAsset(StoryPuzzleAsset asset, string[][] gridCells)
        {
            int size = gridCells.Length;
            string[] newRows = new string[size];
            for (int r = 0; r < size; r++)
            {
                newRows[r] = string.Join(" ", gridCells[r]);
            }
            asset.rows = newRows;
            EditorUtility.SetDirty(asset);
        }

        private static void ResizeGrid(StoryPuzzleAsset asset, int targetSize)
        {
            if (asset.rows != null && asset.rows.Length == targetSize) return;
            Undo.RecordObject(asset, "Resize Grid");
            string[] oldRows = asset.rows ?? new string[0];
            string[] blank = GridText.Blank(targetSize);

            // Copy over top-left overlapping cells if valid
            for (int r = 0; r < targetSize; r++)
            {
                if (r < oldRows.Length)
                {
                    string[] oldParts = oldRows[r].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] newParts = blank[r].Split(' ');
                    int limit = Mathf.Min(oldParts.Length, targetSize);
                    for (int c = 0; c < limit; c++) newParts[c] = oldParts[c];
                    blank[r] = string.Join(" ", newParts);
                }
            }
            asset.rows = blank;
            EditorUtility.SetDirty(asset);
        }

        private void DrawValidationSection(StoryPuzzleAsset asset)
        {
            EditorGUILayout.LabelField("VALIDATION & SIMULATION", EditorStyles.boldLabel);

            StoryPanelSpec spec = asset.ToSpec();
            StoryPanelValidation validation = spec.Validate();

            if (validation.IsValid)
            {
                GUI.backgroundColor = new Color(0.2f, 0.8f, 0.3f, 0.4f);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("✓ PUZZLE IS SOLVABLE", EditorStyles.boldLabel);
                GUI.backgroundColor = Color.white;

                if (asset.kind == StoryPanelKind.Route)
                {
                    EditorGUILayout.LabelField("Par (fewest taps): " + validation.Par + " taps");
                    if (validation.PiecesToTurn != null && validation.PiecesToTurn.Count > 0)
                    {
                        string pieces = string.Join(", ", validation.PiecesToTurn);
                        EditorGUILayout.LabelField("Optimal Pieces to Rotate: " + pieces);
                    }
                }

                if (validation.Exits != null && validation.Exits.Count > 0)
                {
                    string exits = string.Join(", ", validation.Exits);
                    EditorGUILayout.LabelField("Beam Exits at: " + exits);
                }

                if (validation.Trace != null)
                {
                    int totalSteps = 0;
                    foreach (Beam b in validation.Trace.Beams) totalSteps += b.Steps.Count;
                    EditorGUILayout.LabelField("Laser Steps: " + totalSteps + " steps across " + validation.Trace.Beams.Count + " beam(s)");
                    _showTraceDetails = EditorGUILayout.Foldout(_showTraceDetails, "View Simulation Beam Path");
                    if (_showTraceDetails)
                    {
                        for (int bi = 0; bi < validation.Trace.Beams.Count; bi++)
                        {
                            Beam b = validation.Trace.Beams[bi];
                            EditorGUILayout.LabelField("Beam " + (bi + 1) + " (" + b.End + "):", EditorStyles.miniLabel);
                            foreach (BeamStep step in b.Steps)
                            {
                                EditorGUILayout.LabelField("  → " + step.Position + " [" + step.Incoming + "→" + step.Outgoing + "]" + (step.Event != StepEvent.None ? " (" + step.Event + ")" : ""), EditorStyles.miniLabel);
                            }
                        }
                    }
                }
                EditorGUILayout.EndVertical();
            }
            else
            {
                GUI.backgroundColor = new Color(0.9f, 0.25f, 0.2f, 0.4f);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("✗ PUZZLE IS NOT SOLVABLE", EditorStyles.boldLabel);
                GUI.backgroundColor = Color.white;

                foreach (string error in validation.Errors)
                {
                    EditorGUILayout.LabelField("• " + error, EditorStyles.wordWrappedLabel);
                }
                EditorGUILayout.EndVertical();
            }

            if (validation.Warnings != null && validation.Warnings.Count > 0)
            {
                GUI.backgroundColor = new Color(0.95f, 0.8f, 0.2f, 0.4f);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("⚠ WARNINGS", EditorStyles.boldLabel);
                GUI.backgroundColor = Color.white;
                foreach (string warning in validation.Warnings)
                {
                    EditorGUILayout.LabelField("• " + warning, EditorStyles.wordWrappedLabel);
                }
                EditorGUILayout.EndVertical();
            }
        }

        private static void DrawReviewStatusRow(StoryPuzzleAsset asset)
        {
            PuzzleReviewLists lists = PuzzleReviewLists.LoadOrCreate();
            StoryReviewStatus current = lists.GetStatus(asset);

            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Review List:", EditorStyles.miniBoldLabel, GUILayout.Width(76f));

            Color oldBg = GUI.backgroundColor;
            GUI.backgroundColor = current == StoryReviewStatus.Unreviewed ? new Color(0.78f, 0.84f, 0.96f) : Color.white;
            if (GUILayout.Button("Unreviewed", EditorStyles.miniButtonLeft) && current != StoryReviewStatus.Unreviewed)
                lists.SetStatus(asset, StoryReviewStatus.Unreviewed);

            GUI.backgroundColor = current == StoryReviewStatus.Approved ? new Color(0.35f, 0.95f, 0.55f) : Color.white;
            if (GUILayout.Button("✓ Approved", EditorStyles.miniButtonMid) && current != StoryReviewStatus.Approved)
                lists.SetStatus(asset, StoryReviewStatus.Approved);

            GUI.backgroundColor = current == StoryReviewStatus.Denied ? new Color(0.96f, 0.45f, 0.40f) : Color.white;
            if (GUILayout.Button("✕ Denied", EditorStyles.miniButtonRight) && current != StoryReviewStatus.Denied)
                lists.SetStatus(asset, StoryReviewStatus.Denied);

            GUI.backgroundColor = oldBg;
            if (GUILayout.Button("Lists", EditorStyles.miniButton, GUILayout.Width(44f)))
            {
                Selection.activeObject = lists;
                EditorGUIUtility.PingObject(lists);
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void ResetFromStarter(StoryPuzzleAsset asset)
        {
            string name = asset.name;
            StoryStarterPanel found = null;
            foreach (StoryStarterPanel panel in StoryStarter.Panels)
            {
                if (panel.Id.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    found = panel;
                    break;
                }
            }
            if (found == null)
            {
                EditorUtility.DisplayDialog("Starter Not Found", "No starter panel template matched id '" + name + "'.", "OK");
                return;
            }

            if (EditorUtility.DisplayDialog("Reset from Starter", "Reset '" + name + "' to starter template (" + found.Wing + ")?", "Reset", "Cancel"))
            {
                Undo.RecordObject(asset, "Reset from Starter");
                asset.kind = found.Kind;
                asset.note = found.Note;
                asset.rows = (string[])found.Rows.Clone();
                EditorUtility.SetDirty(asset);
            }
        }

        public static void GenerateAllStarterAssets()
        {
            const string dir = "Assets/Levels/StoryPuzzles";
            Directory.CreateDirectory(dir);
            int count = 0;
            foreach (StoryStarterPanel panel in StoryStarter.Panels)
            {
                string path = dir + "/" + panel.Id + ".asset";
                var asset = AssetDatabase.LoadAssetAtPath<StoryPuzzleAsset>(path);
                if (asset == null)
                {
                    asset = CreateInstance<StoryPuzzleAsset>();
                    asset.kind = panel.Kind;
                    asset.note = panel.Note;
                    asset.rows = (string[])panel.Rows.Clone();
                    AssetDatabase.CreateAsset(asset, path);
                    count++;
                }
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Starter Assets", "Generated " + count + " new starter assets in " + dir, "OK");
        }
    }
}
