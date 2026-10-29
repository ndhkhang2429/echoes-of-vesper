using EchoGame.Gameplay.Puzzle;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class ButtonTimerTests
    {
        [Test]
        public void Press_StaysOnForExactlyDurationTicks()
        {
            var timer = new ButtonTimer(3);

            Assert.IsTrue(timer.Tick(true));
            Assert.IsTrue(timer.Tick(false));
            Assert.IsTrue(timer.Tick(false));
            Assert.IsFalse(timer.Tick(false));
        }

        [Test]
        public void TouchingAgainWhileOn_DoesNotExtend()
        {
            var timer = new ButtonTimer(3);

            timer.Tick(true);
            timer.Tick(false);
            timer.Tick(true);
            Assert.IsFalse(timer.Tick(true));
        }

        [Test]
        public void StillTouchingWhenTimeRunsOut_StaysOffUntilReleased()
        {
            var timer = new ButtonTimer(2);

            timer.Tick(true);
            timer.Tick(true);
            Assert.IsFalse(timer.Tick(true));
            Assert.IsFalse(timer.Tick(true));
            Assert.IsFalse(timer.Tick(false));
            Assert.IsTrue(timer.Tick(true));
        }

        [Test]
        public void NewArrivalOnLastTick_PressesAgain()
        {
            var timer = new ButtonTimer(2);

            timer.Tick(true);
            timer.Tick(false);
            Assert.IsTrue(timer.Tick(true));
            Assert.AreEqual(2, timer.TicksLeft);
        }

        [Test]
        public void Reset_TurnsOffAndForgetsTouch()
        {
            var timer = new ButtonTimer(5);
            timer.Tick(true);

            timer.Reset();

            Assert.IsFalse(timer.IsActive);
            Assert.AreEqual(0f, timer.Remaining01);
            Assert.IsTrue(timer.Tick(true));
        }

        [Test]
        public void Remaining01_GoesFromOneDown()
        {
            var timer = new ButtonTimer(4);

            timer.Tick(true);
            Assert.AreEqual(1f, timer.Remaining01);
            timer.Tick(false);
            Assert.AreEqual(0.75f, timer.Remaining01);
        }
    }
}
