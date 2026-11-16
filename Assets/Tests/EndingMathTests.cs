using EchoGame.Gameplay.Narrative;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    /// <summary>Task 3.8: the timing helpers of the 3-F ending.</summary>
    public class EndingMathTests
    {
        [Test]
        public void Progress_ClampsAndHandlesZeroDuration()
        {
            Assert.AreEqual(0f, EndingMath.Progress(-1f, 2f));
            Assert.AreEqual(0.5f, EndingMath.Progress(1f, 2f), 1e-5f);
            Assert.AreEqual(1f, EndingMath.Progress(5f, 2f));
            Assert.AreEqual(1f, EndingMath.Progress(0f, 0f));
        }

        [Test]
        public void Smooth_KeepsEndsAndMiddle()
        {
            Assert.AreEqual(0f, EndingMath.Smooth(0f));
            Assert.AreEqual(0.5f, EndingMath.Smooth(0.5f), 1e-5f);
            Assert.AreEqual(1f, EndingMath.Smooth(1f));
            Assert.AreEqual(1f, EndingMath.Smooth(3f));
        }

        [Test]
        public void IsFlickerOn_StartsOnBlinksAndEndsOff()
        {
            Assert.IsTrue(EndingMath.IsFlickerOn(0f, 4));
            // 4 blinks = 8 halves of 0.125: on, off, on, off ...
            Assert.IsTrue(EndingMath.IsFlickerOn(0.05f, 4));
            Assert.IsFalse(EndingMath.IsFlickerOn(0.2f, 4));
            Assert.IsTrue(EndingMath.IsFlickerOn(0.3f, 4));
            Assert.IsFalse(EndingMath.IsFlickerOn(0.95f, 4));
            Assert.IsFalse(EndingMath.IsFlickerOn(1f, 4));
            Assert.IsTrue(EndingMath.IsFlickerOn(0.5f, 0));
        }

        [Test]
        public void LetterPosition_StartsAndEndsOnThePointsAndArcsInBetween()
        {
            var from = new Vector2(35f, 23f);
            var to = new Vector2(31f, 23.6f);
            Vector2 start = EndingMath.LetterPosition(from, to, 0f, 0.5f);
            Vector2 end = EndingMath.LetterPosition(from, to, 1f, 0.5f);
            Vector2 middle = EndingMath.LetterPosition(from, to, 0.5f, 0.5f);
            Assert.AreEqual(from.x, start.x, 1e-4f);
            Assert.AreEqual(from.y, start.y, 1e-4f);
            Assert.AreEqual(to.x, end.x, 1e-4f);
            Assert.AreEqual(to.y, end.y, 1e-4f);
            Assert.AreEqual(33f, middle.x, 1e-4f);
            Assert.AreEqual(23.3f + 0.5f, middle.y, 1e-4f);
        }
    }
}
