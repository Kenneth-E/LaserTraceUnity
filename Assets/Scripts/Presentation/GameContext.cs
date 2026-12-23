using System;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LaserTrace.Presentation
{
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string Menu = "Menu";
        public const string Game = "Game";
        public const string Facility = "Facility";
    }

    public enum GameMode
    {
        Campaign,
        Challenge,
        /// <summary>Rotate pieces to steer the laser into the target.</summary>
        Route,
        /// <summary>A block of the board is covered: fire from different cells and deduce what is hiding under it.</summary>
        Hidden
    }

    /// <summary>
    /// Shared state that survives scene loads: the level catalog, saved progress, and what the Game scene
    /// should play next. Scenes are small and reload freely; this is the one static they all lean on.
    /// </summary>
    public static class GameContext
    {
        public static LevelCatalog Catalog { get; private set; }
        public static GameProgress Progress { get; private set; }

        public static GameMode Mode { get; private set; }
        public static int CampaignLevel { get; private set; }
        public static int RouteLevel { get; private set; }
        public static int HiddenLevel { get; private set; }
        /// <summary>When true the menu opens straight on level select for <see cref="Mode"/> (set when leaving a level).</summary>
        public static bool OpenLevelSelect { get; set; }

        public static bool IsInitialized { get { return Catalog != null && Progress != null; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Catalog = null;
            Progress = null;
            Mode = GameMode.Campaign;
            CampaignLevel = 1;
            RouteLevel = 1;
            HiddenLevel = 1;
            OpenLevelSelect = false;
        }

        public static void Initialize(string levelJson, IProgressStore store = null)
        {
            Catalog = LevelCatalog.Parse(levelJson);
            Progress = new GameProgress(Catalog, store ?? new JsonFileProgressStore(ProgressFilePath));
        }

        public static string ProgressFilePath
        {
            get { return System.IO.Path.Combine(Application.persistentDataPath, "progress.json"); }
        }

        /// <summary>
        /// Call first thing in Menu/Game scenes. If the game was started from one of them in the editor (so Boot never ran),
        /// this bounces through Boot and returns false; the caller should stop.
        /// </summary>
        public static bool RequireInitialized()
        {
            if (IsInitialized) return true;
            SceneManager.LoadScene(SceneNames.Boot);
            return false;
        }

        public static void StartCampaign(int level)
        {
            Mode = GameMode.Campaign;
            CampaignLevel = level;
        }

        public static void StartChallenge()
        {
            Mode = GameMode.Challenge;
        }

        public static void StartRoute(int level)
        {
            Mode = GameMode.Route;
            RouteLevel = level;
        }

        public static void StartHidden(int level)
        {
            Mode = GameMode.Hidden;
            HiddenLevel = level;
        }

        public static int NewSeed()
        {
            return unchecked((int)DateTime.UtcNow.Ticks) ^ Guid.NewGuid().GetHashCode();
        }
    }
}
