using EchoGame.Gameplay.Enemies;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class PatrolLaneTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void FliesToTheEnd_WaitsThere_ThenFliesBack()
        {
            // Lane 0..2, 1 unit per tick, waits 2 ticks at each end, starts flying right from 0.
            var lane = new PatrolLane(0f, 0f, 2f, 1f, 2, 1);
            float[] expected = { 1f, 2f, 2f, 2f, 1f, 0f, 0f, 0f, 1f };
            for (int i = 0; i < expected.Length; i++)
            {
                lane.Advance();
                Assert.AreEqual(expected[i], lane.X, Tolerance, $"tick {i + 1}");
            }
        }

        [Test]
        public void TurnsRoundTheMomentItReachesAnEnd()
        {
            var lane = new PatrolLane(0f, 0f, 2f, 1f, 2, 1);
            lane.Advance();
            Assert.AreEqual(1, lane.Direction);
            Assert.IsFalse(lane.IsPaused);

            lane.Advance();
            Assert.AreEqual(-1, lane.Direction, "faces back while waiting at the end");
            Assert.IsTrue(lane.IsPaused);
        }

        [Test]
        public void LandsExactlyOnTheEnd_WhenTheStepDoesNotDivideTheLane()
        {
            var lane = new PatrolLane(0f, 0f, 1f, 0.3f, 0, 1);
            for (int i = 0; i < 4; i++)
            {
                lane.Advance();
            }

            Assert.AreEqual(1f, lane.X, Tolerance);
            Assert.AreEqual(-1, lane.Direction);
        }

        [Test]
        public void StartsLeftWhenAsked()
        {
            var lane = new PatrolLane(0f, -2f, 2f, 1f, 0, -1);
            lane.Advance();
            Assert.AreEqual(-1f, lane.X, Tolerance);
        }

        [Test]
        public void Reset_PutsItBackAtTheStart()
        {
            var lane = new PatrolLane(0f, -2f, 2f, 1f, 1, 1);
            for (int i = 0; i < 5; i++)
            {
                lane.Advance();
            }

            lane.Reset();
            Assert.AreEqual(0f, lane.X, Tolerance);
            Assert.AreEqual(1, lane.Direction);
            Assert.IsFalse(lane.IsPaused);
        }

        [Test]
        public void SameStartSameTicks_SamePositions()
        {
            var a = new PatrolLane(0.5f, -3f, 4f, 0.05f, 25, 1);
            var b = new PatrolLane(0.5f, -3f, 4f, 0.05f, 25, 1);
            for (int i = 0; i < 2000; i++)
            {
                a.Advance();
                b.Advance();
                Assert.AreEqual(a.X, b.X, 0f);
            }
        }

        [Test]
        public void LaneWithNoLength_HoversInPlace()
        {
            var lane = new PatrolLane(3f, 3f, 3f, 1f, 0, 1);
            lane.Advance();
            Assert.AreEqual(3f, lane.X, Tolerance);
        }
    }
}
