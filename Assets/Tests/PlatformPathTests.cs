using EchoGame.Gameplay.Puzzle;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class PlatformPathTests
    {
        private static readonly Vector2[] TwoStops = { Vector2.zero, new Vector2(0f, 2f) };
        private static readonly Vector2[] ThreeStops = { Vector2.zero, new Vector2(2f, 0f), new Vector2(2f, 2f) };

        private static void StepTimes(PlatformPath path, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                path.Step();
            }
        }

        [Test]
        public void Off_NeverMoves()
        {
            foreach (PlatformMode mode in new[] { PlatformMode.LoopWhileOn, PlatformMode.GoToEndWhileOn })
            {
                var path = new PlatformPath(TwoStops, 0.5f, 0, mode);
                StepTimes(path, 10);
                Assert.AreEqual(Vector2.zero, path.Position, mode.ToString());
            }
        }

        [Test]
        public void GoToEnd_On_ReachesLastStopAndStays()
        {
            var path = new PlatformPath(ThreeStops, 0.5f, 0, PlatformMode.GoToEndWhileOn);
            path.SetOn(true);

            StepTimes(path, 4);
            Assert.AreEqual(new Vector2(2f, 0f), path.Position);

            StepTimes(path, 4);
            Assert.AreEqual(new Vector2(2f, 2f), path.Position);

            StepTimes(path, 10);
            Assert.AreEqual(new Vector2(2f, 2f), path.Position);
        }

        [Test]
        public void GoToEnd_OffHalfway_TurnsAroundAndGoesHome()
        {
            var path = new PlatformPath(TwoStops, 0.5f, 0, PlatformMode.GoToEndWhileOn);
            path.SetOn(true);
            StepTimes(path, 2);
            Assert.AreEqual(new Vector2(0f, 1f), path.Position);

            path.SetOn(false);
            path.Step();
            Assert.AreEqual(new Vector2(0f, 0.5f), path.Position);

            StepTimes(path, 10);
            Assert.AreEqual(Vector2.zero, path.Position);
        }

        [Test]
        public void Loop_PingPongsAndWaitsAtEachStop()
        {
            var path = new PlatformPath(TwoStops, 1f, 2, PlatformMode.LoopWhileOn);
            path.SetOn(true);

            StepTimes(path, 2);
            Assert.AreEqual(new Vector2(0f, 2f), path.Position);

            // Two ticks of waiting at the top.
            StepTimes(path, 2);
            Assert.AreEqual(new Vector2(0f, 2f), path.Position);

            path.Step();
            Assert.AreEqual(new Vector2(0f, 1f), path.Position);
        }

        [Test]
        public void Loop_OffFreezesInPlace_OnResumes()
        {
            var path = new PlatformPath(TwoStops, 0.5f, 0, PlatformMode.LoopWhileOn);
            path.SetOn(true);
            StepTimes(path, 1);

            path.SetOn(false);
            StepTimes(path, 5);
            Assert.AreEqual(new Vector2(0f, 0.5f), path.Position);

            path.SetOn(true);
            path.Step();
            Assert.AreEqual(new Vector2(0f, 1f), path.Position);
        }

        [Test]
        public void Reset_BackToFirstStopAndOff()
        {
            var path = new PlatformPath(ThreeStops, 0.5f, 0, PlatformMode.GoToEndWhileOn);
            path.SetOn(true);
            StepTimes(path, 5);

            path.Reset();
            Assert.AreEqual(Vector2.zero, path.Position);
            Assert.IsFalse(path.IsOn);

            path.SetOn(true);
            path.Step();
            Assert.AreEqual(new Vector2(0.5f, 0f), path.Position);
        }

        [Test]
        public void SameSignals_SamePositions()
        {
            var a = new PlatformPath(ThreeStops, 0.3f, 3, PlatformMode.LoopWhileOn);
            var b = new PlatformPath(ThreeStops, 0.3f, 3, PlatformMode.LoopWhileOn);
            for (int tick = 0; tick < 200; tick++)
            {
                bool isOn = tick % 37 < 25;
                a.SetOn(isOn);
                b.SetOn(isOn);
                Assert.AreEqual(a.Step(), b.Step(), $"tick {tick}");
            }
        }
    }
}
