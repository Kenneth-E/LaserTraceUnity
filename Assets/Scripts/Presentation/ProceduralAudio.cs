using System;
using System.Collections.Generic;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Small sound effects synthesised in code (clicks, thunks, ratchets, a charge-up whine), so the game gets a full set of
    /// tactile sounds without any audio assets. Clips are built once, on first use.
    /// </summary>
    public static class ProceduralAudio
    {
        private const int Rate = 44100;
        private static readonly Dictionary<string, AudioClip> Cache = new Dictionary<string, AudioClip>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            Cache.Clear();
        }

        public static AudioClip Click { get { return Get("click", 0.04f, ClickSample); } }
        public static AudioClip TickOn { get { return Get("tickOn", 0.035f, t => Blip(t, 3100f, 130f, 0.55f)); } }
        public static AudioClip TickOff { get { return Get("tickOff", 0.035f, t => Blip(t, 1700f, 130f, 0.4f)); } }
        public static AudioClip Pop { get { return Get("pop", 0.10f, PopSample); } }
        public static AudioClip Charge { get { return Get("charge", 0.30f, ChargeSample); } }
        public static AudioClip Clunk { get { return Get("clunk", 0.20f, ClunkSample); } }
        public static AudioClip Ratchet { get { return Get("ratchet", 0.22f, RatchetSample); } }
        public static AudioClip Thud { get { return Get("thud", 0.28f, ThudSample); } }
        public static AudioClip Thunk { get { return Get("thunk", 0.40f, ThunkSample); } }
        public static AudioClip Whoosh { get { return Get("whoosh", 0.55f, WhooshSample); } }
        /// <summary>A glassy bell on C5; pitch-shift it to play a melody. Used for the prism shards.</summary>
        public static AudioClip Chime { get { return Get("chime", 1.1f, ChimeSample); } }

        private static AudioClip Get(string key, float seconds, Func<float, float> sample)
        {
            AudioClip clip;
            if (Cache.TryGetValue(key, out clip) && clip != null) return clip;

            int count = Mathf.Max(1, (int)(seconds * Rate));
            var data = new float[count];
            for (int i = 0; i < count; i++) data[i] = Mathf.Clamp(sample(i / (float)Rate), -1f, 1f);
            // Fade the last few samples so no clip ever ends with a click.
            int fade = Mathf.Min(count, 160);
            for (int i = 0; i < fade; i++) data[count - 1 - i] *= i / (float)fade;

            clip = AudioClip.Create("proc_" + key, count, 1, Rate, false);
            clip.SetData(data, 0);
            clip.hideFlags = HideFlags.HideAndDontSave;
            Cache[key] = clip;
            return clip;
        }

        // Deterministic noise so a clip sounds the same every run.
        private static float Noise(float t, float salt)
        {
            float x = Mathf.Sin(t * 12989.8f + salt * 78.233f) * 43758.5453f;
            return (x - Mathf.Floor(x)) * 2f - 1f;
        }

        private static float Blip(float t, float freq, float decay, float level)
        {
            return Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-t * decay) * level;
        }

        private static float ClickSample(float t)
        {
            return Blip(t, 2200f, 150f, 0.55f) + Noise(t, 1f) * Mathf.Exp(-t * 320f) * 0.3f;
        }

        private static float PopSample(float t)
        {
            float phase = 2f * Mathf.PI * (420f * t + 1800f * t * t);
            return Mathf.Sin(phase) * Mathf.Exp(-t * 38f) * 0.6f;
        }

        /// <summary>Rising whine with a slight tremolo: the laser building up before it fires.</summary>
        private static float ChargeSample(float t)
        {
            const float dur = 0.30f;
            float k = Mathf.Clamp01(t / dur);
            float phase = 2f * Mathf.PI * (180f * t + (1220f / (3f * dur * dur)) * t * t * t);
            float tremolo = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 28f * t);
            float envelope = k * (1f - Mathf.Pow(k, 10f));
            return (Mathf.Sin(phase) * 0.5f + Mathf.Sin(phase * 2f) * 0.15f) * envelope * tremolo;
        }

        /// <summary>A heavy mechanical thunk: the rotator turning the whole board.</summary>
        private static float ClunkSample(float t)
        {
            float body = Mathf.Sin(2f * Mathf.PI * 92f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 184f * t);
            return body * Mathf.Exp(-t * 20f) * 0.45f + Noise(t, 2f) * Mathf.Exp(-t * 90f) * 0.25f;
        }

        /// <summary>Five quick ratchet clicks that follow the clunk as the pieces turn over.</summary>
        private static float RatchetSample(float t)
        {
            float sum = 0f;
            for (int i = 0; i < 5; i++)
            {
                float local = t - i * 0.034f;
                if (local < 0f) continue;
                sum += (Blip(local, 1500f + i * 90f, 260f, 0.4f) + Noise(local, 3f + i) * Mathf.Exp(-local * 500f) * 0.25f);
            }
            return sum;
        }

        private static float ThudSample(float t)
        {
            return Mathf.Sin(2f * Mathf.PI * 62f * (1f - 0.35f * t / 0.28f) * t) * Mathf.Exp(-t * 13f) * 0.6f;
        }

        private static float ThunkSample(float t)
        {
            float low = Mathf.Sin(2f * Mathf.PI * 70f * t) * Mathf.Exp(-t * 9f);
            float scrape = Noise(t, 5f) * Mathf.Exp(-t * 26f) * 0.3f;
            return low * 0.6f + scrape;
        }

        private static float ChimeSample(float t)
        {
            const float f = 523.25f;
            float attack = Mathf.Clamp01(t / 0.004f);
            float body = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 3.2f)
                       + 0.45f * Mathf.Sin(2f * Mathf.PI * f * 2.76f * t) * Mathf.Exp(-t * 6.5f)
                       + 0.22f * Mathf.Sin(2f * Mathf.PI * f * 5.4f * t) * Mathf.Exp(-t * 13f)
                       + 0.12f * Mathf.Sin(2f * Mathf.PI * f * 0.5f * t) * Mathf.Exp(-t * 2.2f);
            return body * attack * 0.5f;
        }

        private static float WhooshSample(float t)
        {
            const float dur = 0.55f;
            float k = t / dur;
            float envelope = Mathf.Sin(Mathf.PI * k);
            envelope *= envelope;
            // Two noise bands that cross over, for a moving "swoosh".
            float a = Noise(t, 7f) * (1f - k);
            float b = Noise(t * 0.5f, 9f) * k;
            return (a + b) * envelope * 0.35f;
        }
    }
}
