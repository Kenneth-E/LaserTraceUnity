using System;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Sound effects, ported from the original app: each object the laser touches plays the next synth note in an
    /// ascending run (reset for every answer), and answers get a high (correct) or low (incorrect) note.
    /// Sound can be switched off; the choice is saved in PlayerPrefs.
    /// </summary>
    public static class SoundPlayer
    {
        public const float Volume = 0.5f;
        private const string PrefKey = "laserTrace.soundEnabled";
        private const int Voices = 8;
        /// <summary>The same cell will not make a sound twice within this many seconds.</summary>
        private const float RepeatGuardSeconds = 0.5f;

        private static bool? _enabled;
        private static GameObject _host;
        private static AudioSource[] _voices;
        private static int _nextVoice;
        private static int _noteIndex;
        private static int _tapIndex;
        private static readonly Dictionary<Pos, float> LastPlayed = new Dictionary<Pos, float>();

        /// <summary>Fired when sound is switched on or off.</summary>
        public static event Action Changed;

        /// <summary>How many sounds have actually been started (a silent game never increments it). Handy for tests.</summary>
        public static int PlayCount { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _enabled = null;
            _host = null;
            _voices = null;
            _nextVoice = 0;
            _noteIndex = 0;
            LastPlayed.Clear();
            PlayCount = 0;
            Changed = null;
        }

        public static bool Enabled
        {
            get
            {
                if (!_enabled.HasValue) _enabled = PlayerPrefs.GetInt(PrefKey, 1) != 0;
                return _enabled.Value;
            }
            set
            {
                if (Enabled == value) return;
                _enabled = value;
                PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
                PlayerPrefs.Save();
                if (!value) StopAll();
                Action handler = Changed;
                if (handler != null) handler();
            }
        }

        public static void Toggle()
        {
            Enabled = !Enabled;
        }

        /// <summary>Starts the ascending note run over (call at the start of each laser animation).</summary>
        public static void ResetSequence()
        {
            _noteIndex = 0;
            LastPlayed.Clear();
        }

        /// <summary>The laser touched an object at <paramref name="cell"/>: play the next note of the run.</summary>
        public static void PlayHit(Pos cell)
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length == 0) return;

            float last;
            if (LastPlayed.TryGetValue(cell, out last) && Time.unscaledTime - last < RepeatGuardSeconds) return;
            LastPlayed[cell] = Time.unscaledTime;

            AudioClip clip = assets.synthNotes[_noteIndex % assets.synthNotes.Length];
            _noteIndex++;
            Play(clip);
        }

        /// <summary>High note for a correct answer, low note for a wrong one (the original reused its top and bottom synth notes).</summary>
        public static void PlayAnswer(bool correct)
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length == 0) return;
            Play(correct ? assets.synthNotes[assets.synthNotes.Length - 1] : assets.synthNotes[0]);
        }

        /// <summary>A soft click for tapping a piece in Route it (the low notes, cycling).</summary>
        public static void PlayTap()
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length == 0) return;
            _tapIndex = (_tapIndex + 1) % Math.Min(5, assets.synthNotes.Length);
            Play(assets.synthNotes[_tapIndex], 0.3f);
        }

        /// <summary>A rising three-note flourish (streak milestones, solving a route).</summary>
        public static void PlayFanfare()
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length < 13) return;
            Play(assets.synthNotes[4], Volume);
            Play(assets.synthNotes[7], Volume);
            Play(assets.synthNotes[12], Volume);
        }

        public static void StopAll()
        {
            if (_voices == null) return;
            foreach (AudioSource voice in _voices)
                if (voice != null) voice.Stop();
        }

        private static void Play(AudioClip clip)
        {
            Play(clip, Volume);
        }

        private static void Play(AudioClip clip, float volume)
        {
            if (clip == null) return;
            EnsureVoices();
            AudioSource voice = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _voices.Length;
            voice.volume = volume;
            voice.clip = clip;
            voice.Play();
            PlayCount++;
        }

        private static void EnsureVoices()
        {
            if (_host != null && _voices != null) return;
            _host = new GameObject("SoundPlayer");
            UnityEngine.Object.DontDestroyOnLoad(_host);
            _voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                _voices[i] = _host.AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
                _voices[i].spatialBlend = 0f;
            }
        }
    }
}
