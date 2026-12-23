using System;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Sound effects. The laser run is a melody: each object the beam touches plays a note on a pentatonic scale chosen by where
    /// it is on the board (higher up the board = higher note, so a beam climbing the board climbs in pitch) and coloured by the
    /// kind of piece (mirrors are plain, teleporters ring an octave up, rotators clunk, sleepers wake with a blip). The beam
    /// arriving at an exit rings a chord, and solving or failing has its own flourish. Everything else (clicks, ticks, charge-up,
    /// thunks) is synthesised by <see cref="ProceduralAudio"/>. Sound can be switched off; the choice is saved in PlayerPrefs.
    /// </summary>
    public static class SoundPlayer
    {
        public const float Volume = 0.5f;
        private const string PrefKey = "laserTrace.soundEnabled";
        private const int Voices = 16;
        /// <summary>The same cell will not make a sound twice within this many seconds.</summary>
        private const float RepeatGuardSeconds = 0.5f;

        /// <summary>Semitones of a major pentatonic scale: any two notes sound good together.</summary>
        private static readonly int[] Pentatonic = { 0, 2, 4, 7, 9 };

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

        // ------------------------------------------------------------------ the melody

        /// <summary>Semitones above the lowest note for a degree of the pentatonic scale (degrees may go up or down by octaves).</summary>
        public static int SemitonesForDegree(int degree)
        {
            int octave = Mathf.FloorToInt(degree / 5f);
            int index = ((degree % 5) + 5) % 5;
            return Pentatonic[index] + 12 * octave;
        }

        /// <summary>Plays one note of the pentatonic scale (pitch-shifting the lowest synth note), optionally after a delay.</summary>
        public static void PlayDegree(int degree, float volume = Volume, float delay = 0f, int extraSemitones = 0)
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length == 0) return;
            float semitones = SemitonesForDegree(degree) + extraSemitones;
            float pitch = Mathf.Clamp(Mathf.Pow(2f, semitones / 12f), 0.5f, 4f);
            Play(assets.synthNotes[0], volume, pitch, delay);
        }

        /// <summary>A chord (root, then two scale steps up, then four) at the given scale degree.</summary>
        public static void PlayChord(int degree, float volume = 0.34f, float delay = 0f)
        {
            PlayDegree(degree, volume, delay);
            PlayDegree(degree + 2, volume, delay);
            PlayDegree(degree + 4, volume, delay);
        }

        /// <summary>
        /// The beam touched a piece: play its note. Pitch follows the row (top of the board is high) and the beam's heading
        /// (climbing nudges it up), the voice follows the piece.
        /// </summary>
        public static void PlayStep(Pos cell, int boardSize, CellType type, Direction outgoing)
        {
            if (!Enabled) return;
            float last;
            if (LastPlayed.TryGetValue(cell, out last) && Time.unscaledTime - last < RepeatGuardSeconds) return;
            LastPlayed[cell] = Time.unscaledTime;

            int degree = Mathf.Max(0, boardSize - 1 - cell.Row);
            if (outgoing == Direction.Up) degree += 1;
            _noteIndex++;

            switch (type)
            {
                case CellType.Teleporter:
                    PlayDegree(degree, 0.34f, 0f, 12);
                    break;
                case CellType.RotatorButton:
                case CellType.CounterRotatorButton:
                    Play(ProceduralAudio.Clunk, 0.55f, 1f, 0f);
                    PlayDegree(0, 0.35f);
                    break;
                case CellType.ActivatedBumper:
                    PlayDegree(degree + 2, 0.32f, 0f, 0);
                    break;
                case CellType.Tunnel:
                    PlayDegree(degree - 2, 0.3f);
                    break;
                case CellType.Splitter:
                    PlayDegree(degree, 0.4f);
                    PlayDegree(degree + 2, 0.4f);
                    break;
                default:
                    PlayDegree(degree, Volume);
                    break;
            }
        }

        /// <summary>The beam reached an exit: ring a chord on the exit's row.</summary>
        public static void PlayArrival(Pos exit, int boardSize)
        {
            PlayChord(Mathf.Max(0, boardSize - 1 - exit.Row));
        }

        // ------------------------------------------------------------------ original API (kept)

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

        /// <summary>A bright rising flourish for a correct answer; a soft falling pair and a thud for a wrong one.</summary>
        public static void PlayAnswer(bool correct)
        {
            if (!Enabled) return;
            if (correct)
            {
                PlayFanfare();
                return;
            }
            Play(ProceduralAudio.Thud, 0.6f, 1f, 0f);
            PlayDegree(3, 0.38f, 0f, -12);
            PlayDegree(1, 0.38f, 0.11f, -12);
        }

        /// <summary>A soft click for tapping a piece in Route it (the low notes, cycling).</summary>
        public static void PlayTap()
        {
            GameAssets assets = GameAssets.Instance;
            if (!Enabled || assets == null || assets.synthNotes == null || assets.synthNotes.Length == 0) return;
            _tapIndex = (_tapIndex + 1) % Math.Min(5, assets.synthNotes.Length);
            Play(assets.synthNotes[_tapIndex], 0.3f);
        }

        /// <summary>A rising arpeggio that lands on a chord (solving a panel, streak milestones).</summary>
        public static void PlayFanfare()
        {
            if (!Enabled) return;
            int[] steps = { 2, 4, 6, 9 };
            for (int i = 0; i < steps.Length; i++) PlayDegree(steps[i], 0.42f, i * 0.075f);
            PlayChord(7, 0.4f, 0.32f);
        }

        // ------------------------------------------------------------------ tactile sounds

        /// <summary>One glassy chime note on the pentatonic scale (degree 0 is C5), optionally after a delay.</summary>
        public static void PlayChime(int degree, float volume = 0.5f, float delay = 0f)
        {
            if (!Enabled) return;
            float pitch = Mathf.Clamp(Mathf.Pow(2f, SemitonesForDegree(degree) / 12f), 0.4f, 4f);
            Play(ProceduralAudio.Chime, volume, pitch, delay);
        }

        /// <summary>
        /// Picking up a prism shard: a glassy rising arpeggio with a sparkle on top and a soft whoosh. The more shards you
        /// have, the higher the whole phrase starts, so a growing collection is audible.
        /// </summary>
        public static void PlayShardPickup(int foundCount)
        {
            if (!Enabled) return;
            int start = Mathf.Min(8, Mathf.Max(0, foundCount - 1) / 2);
            int[] steps = { 0, 2, 4, 5, 7 };
            for (int i = 0; i < steps.Length; i++) PlayChime(start + steps[i], 0.5f - i * 0.03f, i * 0.07f);
            PlayChime(start + 9, 0.28f, 0.42f);
            PlayChime(start + 12, 0.2f, 0.5f);
            PlayChime(start, 0.3f, 0.34f);
            Play(ProceduralAudio.Whoosh, 0.28f, 1.4f, 0f);
            Play(ProceduralAudio.Pop, 0.35f, 0.6f, 0f);
        }

        /// <summary>A wing completed: a big warm chord that opens up, with a whoosh.</summary>
        public static void PlayWingComplete()
        {
            if (!Enabled) return;
            PlayChime(0, 0.5f);
            PlayChime(2, 0.45f, 0.08f);
            PlayChime(4, 0.45f, 0.16f);
            PlayChime(7, 0.4f, 0.26f);
            PlayChime(9, 0.35f, 0.36f);
            PlayChime(12, 0.3f, 0.46f);
            Play(ProceduralAudio.Whoosh, 0.35f, 0.9f, 0f);
        }

        /// <summary>Stepping through a shortcut gate: a rising sweep and a soft landing chime.</summary>
        public static void PlayWarp()
        {
            if (!Enabled) return;
            Play(ProceduralAudio.Whoosh, 0.55f, 1.25f, 0f);
            Play(ProceduralAudio.Charge, 0.35f, 1.3f, 0f);
            PlayChime(7, 0.3f, 0.28f);
            PlayChime(11, 0.25f, 0.36f);
        }
        /// <summary>A hidden shard waking up: two soft high notes.</summary>
        public static void PlayShardReveal()
        {
            PlayChime(9, 0.28f);
            PlayChime(11, 0.22f, 0.12f);
        }

        /// <summary>The shard lands in its slot in the collection row.</summary>
        public static void PlayShardSlot(int foundCount)
        {
            int d = 5 + Mathf.Min(8, foundCount / 2);
            PlayChime(d, 0.4f);
            PlayChime(d + 4, 0.3f, 0.06f);
            PlayTick(true);
        }

        public static void PlayClick() { PlayClip(ProceduralAudio.Click, 0.45f); }
        public static void PlayTick(bool on) { PlayClip(on ? ProceduralAudio.TickOn : ProceduralAudio.TickOff, 0.5f); }
        public static void PlayPop() { PlayClip(ProceduralAudio.Pop, 0.4f); }
        public static void PlayCharge() { PlayClip(ProceduralAudio.Charge, 0.45f); }
        public static void PlayRatchet() { PlayClip(ProceduralAudio.Ratchet, 0.5f); }
        public static void PlayClunk() { PlayClip(ProceduralAudio.Clunk, 0.6f); }
        public static void PlayThunk() { PlayClip(ProceduralAudio.Thunk, 0.7f); }
        public static void PlayWhoosh() { PlayClip(ProceduralAudio.Whoosh, 0.5f); }

        private static void PlayClip(AudioClip clip, float volume)
        {
            if (!Enabled) return;
            Play(clip, volume, 1f, 0f);
        }

        public static void StopAll()
        {
            if (_voices == null) return;
            foreach (AudioSource voice in _voices)
                if (voice != null) voice.Stop();
        }

        private static void Play(AudioClip clip)
        {
            Play(clip, Volume, 1f, 0f);
        }

        private static void Play(AudioClip clip, float volume)
        {
            Play(clip, volume, 1f, 0f);
        }

        private static void Play(AudioClip clip, float volume, float pitch, float delay)
        {
            if (clip == null) return;
            EnsureVoices();
            AudioSource voice = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _voices.Length;
            voice.volume = volume;
            voice.pitch = pitch;
            voice.clip = clip;
            if (delay > 0f) voice.PlayDelayed(delay);
            else voice.Play();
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
