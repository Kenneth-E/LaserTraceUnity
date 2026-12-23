using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Game-feel options. "Reduced effects" turns off the motion-heavy extras (charge-up dim, ripples, pops) for players who find
    /// them distracting or uncomfortable; sound and the core animation stay. Saved in PlayerPrefs.
    /// </summary>
    public static class FeelSettings
    {
        private const string Key = "laserTrace.reducedEffects";
        private static bool? _reduced;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _reduced = null;
        }

        public static bool ReducedEffects
        {
            get
            {
                if (!_reduced.HasValue) _reduced = PlayerPrefs.GetInt(Key, 0) != 0;
                return _reduced.Value;
            }
            set
            {
                _reduced = value;
                PlayerPrefs.SetInt(Key, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static void Toggle()
        {
            ReducedEffects = !ReducedEffects;
        }
    }
}
