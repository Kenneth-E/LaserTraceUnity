using LaserTrace.Presentation;
using NUnit.Framework;
using UnityEngine;

namespace LaserTrace.Tests.PlayMode
{
    public class FeelTests
    {
        [Test]
        public void PentatonicDegrees_MapToTheScaleAcrossOctaves()
        {
            Assert.AreEqual(0, SoundPlayer.SemitonesForDegree(0));
            Assert.AreEqual(2, SoundPlayer.SemitonesForDegree(1));
            Assert.AreEqual(4, SoundPlayer.SemitonesForDegree(2));
            Assert.AreEqual(7, SoundPlayer.SemitonesForDegree(3));
            Assert.AreEqual(9, SoundPlayer.SemitonesForDegree(4));
            Assert.AreEqual(12, SoundPlayer.SemitonesForDegree(5), "one octave up");
            Assert.AreEqual(14, SoundPlayer.SemitonesForDegree(6));
            Assert.AreEqual(-3, SoundPlayer.SemitonesForDegree(-1), "below the root: the top note of the octave below");
            Assert.AreEqual(-12, SoundPlayer.SemitonesForDegree(-5));
        }

        [Test]
        public void ProceduralClips_AreAudibleAndFinite()
        {
            AudioClip[] clips =
            {
                ProceduralAudio.Click, ProceduralAudio.TickOn, ProceduralAudio.TickOff, ProceduralAudio.Pop, ProceduralAudio.Charge,
                ProceduralAudio.Clunk, ProceduralAudio.Ratchet, ProceduralAudio.Thud, ProceduralAudio.Thunk, ProceduralAudio.Whoosh
            };
            foreach (AudioClip clip in clips)
            {
                Assert.IsNotNull(clip);
                Assert.Greater(clip.length, 0.02f, clip.name);
                Assert.Less(clip.length, 1f, clip.name);
                var data = new float[clip.samples];
                clip.GetData(data, 0);
                float peak = 0f;
                foreach (float sample in data)
                {
                    Assert.IsFalse(float.IsNaN(sample) || float.IsInfinity(sample), clip.name + " has a bad sample");
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                }
                Assert.Greater(peak, 0.05f, clip.name + " is silent");
                Assert.LessOrEqual(peak, 1.0001f, clip.name + " clips");
            }
        }

        [Test]
        public void ReducedEffects_IsAToggleThatPersists()
        {
            bool original = FeelSettings.ReducedEffects;
            try
            {
                FeelSettings.ReducedEffects = true;
                Assert.IsTrue(FeelSettings.ReducedEffects);
                FeelSettings.Toggle();
                Assert.IsFalse(FeelSettings.ReducedEffects);
            }
            finally
            {
                FeelSettings.ReducedEffects = original;
            }
        }
    }
}