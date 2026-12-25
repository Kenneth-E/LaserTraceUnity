using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LaserTrace.Presentation;
using UnityEditor;
using UnityEngine;

namespace LaserTrace.EditorTools
{
    public enum StoryReviewStatus
    {
        Unreviewed = 0,
        Approved = 1,
        Denied = 2
    }

    /// <summary>
    /// Stores the three review buckets for facility / bank puzzles:
    ///  1. <see cref="approved"/>   — vetted levels ready to plug into Facility rooms
    ///  2. <see cref="denied"/>     — set aside for later (kept safely on disk, never deleted)
    ///  3. <see cref="unreviewed"/> — levels not yet triaged
    ///
    /// Persisted at <see cref="AssetPath"/> and mirrored to <see cref="JsonMirrorPath"/> so both Unity's Inspector / Panel Studio
    /// and external tools can read all three lists directly.
    /// </summary>
    public sealed class PuzzleReviewLists : ScriptableObject
    {
        public const string AssetPath = "Assets/Levels/PuzzleReviewLists.asset";
        public const string JsonMirrorPath = "Assets/Levels/review_lists.json";

        [Tooltip("Approved puzzles ready to wire into Facility wings.")]
        public List<StoryPuzzleAsset> approved = new List<StoryPuzzleAsset>();

        [Tooltip("Denied puzzles set aside for later inspection or revision.")]
        public List<StoryPuzzleAsset> denied = new List<StoryPuzzleAsset>();

        [Tooltip("Puzzles that have not been approved or denied yet.")]
        public List<StoryPuzzleAsset> unreviewed = new List<StoryPuzzleAsset>();

        [NonSerialized] private Dictionary<StoryPuzzleAsset, StoryReviewStatus> _lookup;
        [NonSerialized] private bool _lookupValid;

        public static PuzzleReviewLists Load()
        {
            return AssetDatabase.LoadAssetAtPath<PuzzleReviewLists>(AssetPath);
        }

        public static PuzzleReviewLists LoadOrCreate()
        {
            PuzzleReviewLists lists = Load();
            if (lists != null) return lists;

            Directory.CreateDirectory("Assets/Levels");
            lists = CreateInstance<PuzzleReviewLists>();
            AssetDatabase.CreateAsset(lists, AssetPath);
            lists.SyncAllProjectAssets();
            AssetDatabase.SaveAssets();
            return lists;
        }

        public void InvalidateCache()
        {
            _lookupValid = false;
        }

        public StoryReviewStatus GetStatus(StoryPuzzleAsset asset)
        {
            if (asset == null) return StoryReviewStatus.Unreviewed;
            EnsureLookup();
            StoryReviewStatus status;
            return _lookup.TryGetValue(asset, out status) ? status : StoryReviewStatus.Unreviewed;
        }

        public void SetStatus(StoryPuzzleAsset asset, StoryReviewStatus status)
        {
            if (asset == null) return;
            Undo.RecordObject(this, "Mark Puzzle " + status);

            approved.RemoveAll(a => a == null || a == asset);
            denied.RemoveAll(a => a == null || a == asset);
            unreviewed.RemoveAll(a => a == null || a == asset);

            List<StoryPuzzleAsset> target = status == StoryReviewStatus.Approved
                ? approved
                : (status == StoryReviewStatus.Denied ? denied : unreviewed);
            InsertSorted(target, asset);

            _lookupValid = false;
            EnsureLookup();
            EditorUtility.SetDirty(this);
            WriteJsonMirror();
        }

        /// <summary>Finds all <see cref="StoryPuzzleAsset"/> assets in the project and ensures each belongs to exactly one list.</summary>
        public void SyncAllProjectAssets()
        {
            var all = new List<StoryPuzzleAsset>();
            foreach (string guid in AssetDatabase.FindAssets("t:StoryPuzzleAsset"))
            {
                var a = AssetDatabase.LoadAssetAtPath<StoryPuzzleAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (a != null) all.Add(a);
            }
            Sync(all);
        }

        /// <summary>Reconciles the three lists against <paramref name="allAssets"/> without losing existing Approved/Denied choices.</summary>
        public void Sync(IReadOnlyList<StoryPuzzleAsset> allAssets)
        {
            if (approved == null) approved = new List<StoryPuzzleAsset>();
            if (denied == null) denied = new List<StoryPuzzleAsset>();
            if (unreviewed == null) unreviewed = new List<StoryPuzzleAsset>();

            var validSet = new HashSet<StoryPuzzleAsset>();
            if (allAssets != null)
            {
                for (int i = 0; i < allAssets.Count; i++)
                    if (allAssets[i] != null) validSet.Add(allAssets[i]);
            }

            var seen = new HashSet<StoryPuzzleAsset>();
            bool changed = CleanBucket(approved, validSet, seen);
            changed |= CleanBucket(denied, validSet, seen);
            changed |= CleanBucket(unreviewed, validSet, seen);

            if (allAssets != null)
            {
                for (int i = 0; i < allAssets.Count; i++)
                {
                    StoryPuzzleAsset asset = allAssets[i];
                    if (asset != null && seen.Add(asset))
                    {
                        unreviewed.Add(asset);
                        changed = true;
                    }
                }
            }

            SortByName(approved);
            SortByName(denied);
            SortByName(unreviewed);

            _lookupValid = false;
            EnsureLookup();

            if (changed)
            {
                EditorUtility.SetDirty(this);
                WriteJsonMirror();
            }
        }

        public void WriteJsonMirror()
        {
            try
            {
                var sb = new StringBuilder(8192);
                sb.Append("{\n");
                AppendJsonBucket(sb, "approved", approved, true);
                AppendJsonBucket(sb, "denied", denied, true);
                AppendJsonBucket(sb, "unreviewed", unreviewed, false);
                sb.Append("}\n");
                File.WriteAllText(JsonMirrorPath, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception)
            {
                // Best-effort mirror write; never block Editor UI.
            }
        }

        private static void AppendJsonBucket(StringBuilder sb, string key, List<StoryPuzzleAsset> items, bool trailingComma)
        {
            sb.Append("  \"").Append(key).Append("\": [");
            int written = 0;
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    StoryPuzzleAsset a = items[i];
                    if (a == null) continue;
                    string path = AssetDatabase.GetAssetPath(a);
                    if (string.IsNullOrEmpty(path)) continue;
                    sb.Append(written == 0 ? "\n" : ",\n");
                    sb.Append("    \"").Append(path.Replace("\\", "/").Replace("\"", "\\\"")).Append("\"");
                    written++;
                }
            }
            if (written > 0) sb.Append("\n  ");
            sb.Append("]").Append(trailingComma ? ",\n" : "\n");
        }

        private static bool CleanBucket(List<StoryPuzzleAsset> list, HashSet<StoryPuzzleAsset> validSet, HashSet<StoryPuzzleAsset> seen)
        {
            bool changed = false;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                StoryPuzzleAsset a = list[i];
                if (a == null || (validSet.Count > 0 && !validSet.Contains(a)) || !seen.Add(a))
                {
                    list.RemoveAt(i);
                    changed = true;
                }
            }
            return changed;
        }

        private static void SortByName(List<StoryPuzzleAsset> list)
        {
            list.Sort((a, b) => string.Compare(a != null ? a.name : "", b != null ? b.name : "", StringComparison.OrdinalIgnoreCase));
        }

        private static void InsertSorted(List<StoryPuzzleAsset> list, StoryPuzzleAsset asset)
        {
            list.Add(asset);
            SortByName(list);
        }

        private void EnsureLookup()
        {
            if (_lookupValid && _lookup != null) return;
            _lookup = new Dictionary<StoryPuzzleAsset, StoryReviewStatus>();
            if (unreviewed != null)
                for (int i = 0; i < unreviewed.Count; i++)
                    if (unreviewed[i] != null) _lookup[unreviewed[i]] = StoryReviewStatus.Unreviewed;
            if (denied != null)
                for (int i = 0; i < denied.Count; i++)
                    if (denied[i] != null) _lookup[denied[i]] = StoryReviewStatus.Denied;
            if (approved != null)
                for (int i = 0; i < approved.Count; i++)
                    if (approved[i] != null) _lookup[approved[i]] = StoryReviewStatus.Approved;
            _lookupValid = true;
        }
    }

    [CustomEditor(typeof(PuzzleReviewLists))]
    public sealed class PuzzleReviewListsEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var lists = (PuzzleReviewLists)target;
            serializedObject.Update();

            EditorGUILayout.LabelField("PUZZLE REVIEW LISTS", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Approved: " + lists.approved.Count +
                "    |    Denied (saved for later): " + lists.denied.Count +
                "    |    Unreviewed: " + lists.unreviewed.Count,
                MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Open Panel Studio", GUILayout.Height(26f)))
                PanelStudioWindow.Open();
            if (GUILayout.Button("Sync With Project", GUILayout.Height(26f)))
            {
                Undo.RecordObject(lists, "Sync Review Lists");
                lists.SyncAllProjectAssets();
                AssetDatabase.SaveAssets();
            }
            if (GUILayout.Button("Copy Approved Paths", GUILayout.Height(26f)))
            {
                var sb = new StringBuilder();
                foreach (StoryPuzzleAsset a in lists.approved)
                    if (a != null) sb.AppendLine(AssetDatabase.GetAssetPath(a));
                EditorGUIUtility.systemCopyBuffer = sb.ToString();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6f);
            DrawDefaultInspector();
            serializedObject.ApplyModifiedProperties();
        }
    }
}
