using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The ported art and sound from the original app, loaded from <c>Resources/GameAssets</c> (created by
    /// LaserTrace > Build MVP Scenes). If the asset is missing the game falls back to its procedural sprites and silence,
    /// so nothing breaks while the assets are being rebuilt.
    /// </summary>
    public sealed class GameAssets : ScriptableObject
    {
        public const string ResourceName = "GameAssets";

        [Header("Cell tiles (opaque, 104px, from the original app)")]
        public Sprite cellCenter;
        public Sprite cellEdge;
        public Sprite cellStart;
        public Sprite bumper;
        public Sprite activatedBumperInactive;
        public Sprite activatedBumperActive;
        public Sprite directionalBumper;
        public Sprite triangleBumper;
        public Sprite tunnel;
        public Sprite rotator;
        public Sprite counterRotator;
        public Sprite splitter;
        public Sprite wall;
        public Sprite[] teleporters = new Sprite[5];

        [Header("Sound (synth notes in ascending pitch, C3 .. C4)")]
        public AudioClip[] synthNotes;

        private static GameAssets _instance;
        private static bool _loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _loaded = false;
        }

        /// <summary>The shared asset, or null if it has not been built.</summary>
        public static GameAssets Instance
        {
            get
            {
                if (!_loaded || _instance == null)
                {
                    _instance = Resources.Load<GameAssets>(ResourceName);
                    _loaded = true;
                }
                return _instance;
            }
        }

        /// <summary>True when every tile the board needs is present, so the board can use the original art.</summary>
        public bool HasTileArt
        {
            get
            {
                return cellCenter != null && cellEdge != null && cellStart != null && bumper != null &&
                       activatedBumperInactive != null && activatedBumperActive != null && directionalBumper != null &&
                       triangleBumper != null && tunnel != null && rotator != null && counterRotator != null &&
                       splitter != null && wall != null && teleporters != null && teleporters.Length > 0 && teleporters[0] != null;
            }
        }

        public Sprite TeleporterSprite(int index)
        {
            if (teleporters == null || teleporters.Length == 0) return null;
            Sprite sprite = teleporters[Mathf.Abs(index) % teleporters.Length];
            return sprite != null ? sprite : teleporters[0];
        }
    }
}
