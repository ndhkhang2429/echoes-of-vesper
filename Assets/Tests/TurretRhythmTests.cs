using EchoGame.Gameplay.Enemies;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class TurretRhythmTests
    {
        // Advances n ticks and returns on which ticks it fired, as a bit pattern string ("0010…").
        private static string Run(TurretRhythm rhythm, int ticks)
        {
            var pattern = new char[ticks];
            for (int i = 0; i < ticks; i++)
            {
                pattern[i] = rhythm.Advance() ? '1' : '0';
            }

            return new string(pattern);
        }

        [Test]
        public void FiresOnFirstShotTick_ThenEveryPeriod()
        {
            var rhythm = new TurretRhythm(3, 4, 0);
            Assert.AreEqual("00100010001", Run(rhythm, 11));
        }

        [Test]
        public void WarnsOnlyTheLastTicksBeforeEachShot()
        {
            var rhythm = new TurretRhythm(3, 4, 2);
            var warning = new char[11];
            for (int i = 0; i < warning.Length; i++)
            {
                rhythm.Advance();
                warning[i] = rhythm.IsWarning ? 'w' : '.';
            }

            // Ticks 1..11: shots on 3, 7, 11; warning on the 2 ticks before each, never on the shot tick.
            Assert.AreEqual("ww..ww..ww.", new string(warning));
        }

        [Test]
        public void Reset_RepeatsTheSamePattern()
        {
            var rhythm = new TurretRhythm(5, 3, 1);
            string first = Run(rhythm, 20);
            rhythm.Reset();
            Assert.AreEqual(0, rhythm.Tick);
            Assert.AreEqual(first, Run(rhythm, 20));
        }

        [Test]
        public void ClampsBadValues()
        {
            var rhythm = new TurretRhythm(0, 0, 9);
            Assert.AreEqual(1, rhythm.FirstShotTick);
            Assert.AreEqual(1, rhythm.PeriodTicks);
            Assert.AreEqual(0, rhythm.WarnTicks);
            Assert.AreEqual("111", Run(rhythm, 3));
        }

        [Test]
        public void WarningNeverReachesThePreviousShot()
        {
            var rhythm = new TurretRhythm(2, 3, 5);
            Assert.AreEqual(2, rhythm.WarnTicks);
        }

        [Test]
        public void StaggeredTurrets_NeverFireTogether()
        {
            var a = new TurretRhythm(50, 100, 20);
            var b = new TurretRhythm(100, 100, 20);
            for (int i = 0; i < 1000; i++)
            {
                bool fa = a.Advance();
                bool fb = b.Advance();
                Assert.IsFalse(fa && fb, $"both fired on tick {i + 1}");
            }
        }
    }
}
