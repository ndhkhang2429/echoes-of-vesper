using EchoGame.Core.Audio;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class AudioTests
    {
        [Test]
        public void LinearToDecibels_FullVolume_IsZero()
        {
            Assert.AreEqual(0f, AudioMath.LinearToDecibels(1f), 0.001f);
        }

        [Test]
        public void LinearToDecibels_Half_IsAboutMinusSix()
        {
            Assert.AreEqual(-6.02f, AudioMath.LinearToDecibels(0.5f), 0.01f);
        }

        [Test]
        public void LinearToDecibels_Zero_IsSilent()
        {
            Assert.AreEqual(AudioMath.MinDecibels, AudioMath.LinearToDecibels(0f));
        }

        [Test]
        public void DecibelsToLinear_RoundTrips()
        {
            float decibels = AudioMath.LinearToDecibels(0.3f);
            Assert.AreEqual(0.3f, AudioMath.DecibelsToLinear(decibels), 0.0001f);
        }

        [Test]
        public void PickIndex_SingleClip_AlwaysZero()
        {
            Assert.AreEqual(0, AudioCueSO.PickIndex(1, 0, 0.99));
        }

        [Test]
        public void PickIndex_FirstPick_CoversAllClips()
        {
            Assert.AreEqual(0, AudioCueSO.PickIndex(3, -1, 0.0));
            Assert.AreEqual(2, AudioCueSO.PickIndex(3, -1, 0.99));
        }

        [Test]
        public void PickIndex_NeverRepeatsLastClip()
        {
            for (int last = 0; last < 3; last++)
            {
                for (double roll = 0.0; roll < 1.0; roll += 0.05)
                {
                    int index = AudioCueSO.PickIndex(3, last, roll);
                    Assert.AreNotEqual(last, index);
                    Assert.That(index, Is.InRange(0, 2));
                }
            }
        }
    }
}
