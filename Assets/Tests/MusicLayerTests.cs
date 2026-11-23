using EchoGame.Core.Audio;
using NUnit.Framework;

namespace EchoGame.Tests
{
    /// <summary>Layered music by echo count (task 4.2): table lookup and glide.</summary>
    public class MusicLayerTests
    {
        private static readonly float[] Table = { 5500f, 10000f, 16000f, 22000f };

        [Test]
        public void Evaluate_IndexIsEchoCount()
        {
            Assert.AreEqual(5500f, MusicLayerMath.Evaluate(Table, 0, 22000f));
            Assert.AreEqual(16000f, MusicLayerMath.Evaluate(Table, 2, 22000f));
        }

        [Test]
        public void Evaluate_MoreEchoesThanEntries_UsesLast()
        {
            Assert.AreEqual(22000f, MusicLayerMath.Evaluate(Table, 7, 0f));
        }

        [Test]
        public void Evaluate_OutsideLevelOrEmpty_IsNeutral()
        {
            Assert.AreEqual(123f, MusicLayerMath.Evaluate(Table, -1, 123f));
            Assert.AreEqual(123f, MusicLayerMath.Evaluate(new float[0], 2, 123f));
            Assert.AreEqual(123f, MusicLayerMath.Evaluate(null, 2, 123f));
        }

        [Test]
        public void GlideFactor_SmoothTime_Closes95Percent()
        {
            Assert.AreEqual(0.95f, MusicLayerMath.GlideFactor(0.8f, 0.8f), 0.002f);
            Assert.AreEqual(1f, MusicLayerMath.GlideFactor(0.016f, 0f));
        }

        [Test]
        public void GlideCutoff_MovesInOctaves()
        {
            // Half way in octaves between 5 kHz and 20 kHz is 10 kHz, not 12.5 kHz.
            Assert.AreEqual(10000f, MusicLayerMath.GlideCutoff(5000f, 20000f, 0.5f), 1f);
        }

        [Test]
        public void Glide_ReachesTargetExactly()
        {
            float cutoff = 5500f;
            float wet = 0f;
            for (int i = 0; i < 600; i++)
            {
                float factor = MusicLayerMath.GlideFactor(1f / 60f, 0.8f);
                cutoff = MusicLayerMath.GlideCutoff(cutoff, 22000f, factor);
                wet = MusicLayerMath.GlideMix(wet, 0.28f, factor);
            }

            Assert.AreEqual(22000f, cutoff);
            Assert.AreEqual(0.28f, wet);
        }
    }
}
