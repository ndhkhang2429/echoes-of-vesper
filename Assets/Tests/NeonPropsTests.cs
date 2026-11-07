using EchoGame.Gameplay.Environment;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class NeonPropsTests
    {
        private const float Step = 0.01f;

        private NeonFlickerSO _flicker;
        private TrafficLightSO _trafficLight;

        [SetUp]
        public void SetUp()
        {
            // Default values: calm 2-9 s, 1-4 blinks of 0.04-0.12 s.
            _flicker = ScriptableObject.CreateInstance<NeonFlickerSO>();
            _trafficLight = ScriptableObject.CreateInstance<TrafficLightSO>();
            _trafficLight.Configure(new[]
            {
                new TrafficLightSO.Phase("Green", Color.green, 5f),
                new TrafficLightSO.Phase("Amber", Color.yellow, 1.2f),
                new TrafficLightSO.Phase("Red", Color.red, 5f),
            });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_flicker);
            Object.DestroyImmediate(_trafficLight);
        }

        [Test]
        public void Flicker_IsMostlyLit_AndDoesBlink()
        {
            var pattern = new FlickerPattern(_flicker, 3);
            int lit = 0;
            int changes = 0;
            const int steps = 60000; // 10 minutes
            for (int i = 0; i < steps; i++)
            {
                if (pattern.Tick(Step))
                {
                    changes++;
                }

                if (pattern.IsLit)
                {
                    lit++;
                }
            }

            Assert.That(lit, Is.GreaterThan(steps * 9 / 10), "a sign should be lit at least 90% of the time");
            Assert.That(changes, Is.GreaterThan(50), "a sign should blink now and then");
        }

        [Test]
        public void Flicker_DarkMoments_AreShort()
        {
            var pattern = new FlickerPattern(_flicker, 8);
            float dark = 0f;
            for (int i = 0; i < 60000; i++)
            {
                pattern.Tick(Step);
                dark = pattern.IsLit ? 0f : dark + Step;
                Assert.That(dark, Is.LessThanOrEqualTo(0.12f + 2f * Step));
            }
        }

        [Test]
        public void Flicker_ZeroDeltaTime_PausedGame_NeverChanges()
        {
            var pattern = new FlickerPattern(_flicker, 1);
            for (int i = 0; i < 10000; i++)
            {
                Assert.IsFalse(pattern.Tick(0f));
                Assert.IsTrue(pattern.IsLit);
            }
        }

        [Test]
        public void TrafficLight_PhasesFollowTheirDurations_AndLoop()
        {
            Assert.AreEqual(11.2f, _trafficLight.CycleSeconds, 0.0001f);
            Assert.AreEqual(0, _trafficLight.PhaseAt(0f));
            Assert.AreEqual(0, _trafficLight.PhaseAt(4.9f));
            Assert.AreEqual(1, _trafficLight.PhaseAt(5.1f));
            Assert.AreEqual(2, _trafficLight.PhaseAt(6.3f));
            Assert.AreEqual(2, _trafficLight.PhaseAt(11.1f));
            Assert.AreEqual(0, _trafficLight.PhaseAt(11.3f));
            Assert.AreEqual(1, _trafficLight.PhaseAt(11.2f * 3f + 5.5f));
        }

        [Test]
        public void TrafficLight_NoPhases_ReturnsMinusOne()
        {
            _trafficLight.Configure(new TrafficLightSO.Phase[0]);
            Assert.AreEqual(-1, _trafficLight.PhaseAt(3f));
        }
    }
}
