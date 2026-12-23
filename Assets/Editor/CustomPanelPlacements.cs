using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using LaserTrace.Presentation;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Panels you have placed in the facility with Panel Studio. The facility builder reads this asset and adds a kiosk for each
    /// entry (so your panels survive every rebuild of the scene). Edit it from Panel Studio rather than by hand.
    /// </summary>
    public sealed class CustomPanelPlacements : ScriptableObject
    {
        public const string AssetPath = "Assets/Levels/CustomPanels.asset";

        [Serializable]
        public sealed class Entry
        {
            public StoryPuzzleAsset puzzle;
            [Tooltip("Unique id the save file records. Must not clash with a built-in panel (E1, M1 ...).")]
            public string panelId = "U_Puzzle";
            public string wing = "";
            [Tooltip("Comma-separated ids of panels that must be solved first (blank = always powered).")]
            public string poweredBy = "E1";
            public Vector2 position;
        }

        public List<Entry> entries = new List<Entry>();

        /// <summary>The asset, or null if none has been created yet.</summary>
        public static CustomPanelPlacements Load()
        {
            return AssetDatabase.LoadAssetAtPath<CustomPanelPlacements>(AssetPath);
        }

        public static CustomPanelPlacements LoadOrCreate()
        {
            CustomPanelPlacements placements = Load();
            if (placements != null) return placements;
            System.IO.Directory.CreateDirectory("Assets/Levels");
            placements = CreateInstance<CustomPanelPlacements>();
            AssetDatabase.CreateAsset(placements, AssetPath);
            AssetDatabase.SaveAssets();
            return placements;
        }
    }
}
