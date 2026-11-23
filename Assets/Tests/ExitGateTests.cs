using EchoGame.Gameplay.Puzzle;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    /// <summary>Task 4.1c: frame picking and the "Wren is near" box of the exit gate.</summary>
    public class ExitGateTests
    {
        [Test]
        public void FrameIndex_ClosedAndOpenOnlyAtTheEnds()
        {
            Assert.AreEqual(0, ExitGateMath.FrameIndex(0f, 5));
            Assert.AreEqual(4, ExitGateMath.FrameIndex(1f, 5));
            Assert.AreEqual(1, ExitGateMath.FrameIndex(0.01f, 5));
            Assert.AreEqual(3, ExitGateMath.FrameIndex(0.99f, 5));
        }

        [Test]
        public void FrameIndex_SpreadsMiddleFramesEvenly()
        {
            // 3 middle frames: [0, 1/3) -> 1, [1/3, 2/3) -> 2, [2/3, 1) -> 3.
            Assert.AreEqual(1, ExitGateMath.FrameIndex(0.2f, 5));
            Assert.AreEqual(2, ExitGateMath.FrameIndex(0.5f, 5));
            Assert.AreEqual(3, ExitGateMath.FrameIndex(0.8f, 5));
        }

        [Test]
        public void FrameIndex_HandlesFewFrames()
        {
            Assert.AreEqual(-1, ExitGateMath.FrameIndex(0.5f, 0));
            Assert.AreEqual(0, ExitGateMath.FrameIndex(0.7f, 1));
            Assert.AreEqual(0, ExitGateMath.FrameIndex(0.3f, 2));
            Assert.AreEqual(1, ExitGateMath.FrameIndex(0.7f, 2));
        }

        [Test]
        public void IsNear_UsesTheBoxAroundTheGate()
        {
            var gate = new Vector2(10f, 5f);
            Assert.IsTrue(ExitGateMath.IsNear(gate, new Vector2(12.5f, 5f), 2.5f, 3f));
            Assert.IsFalse(ExitGateMath.IsNear(gate, new Vector2(12.6f, 5f), 2.5f, 3f));
            Assert.IsFalse(ExitGateMath.IsNear(gate, new Vector2(10f, 8.5f), 2.5f, 3f));
        }
    }
}
