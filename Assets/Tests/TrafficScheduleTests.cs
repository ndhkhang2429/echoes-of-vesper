using EchoGame.Gameplay.Environment;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class TrafficScheduleTests
    {
        private const float Step = 0.02f;

        private AmbientTrafficSO _config;
        private Texture2D _texture;
        private Sprite _sprite;

        [SetUp]
        public void SetUp()
        {
            _texture = new Texture2D(4, 4);
            _sprite = Sprite.Create(_texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 16f);
            _config = ScriptableObject.CreateInstance<AmbientTrafficSO>();
            _config.Configure(
                new[] { new AmbientTrafficSO.Vehicle(_sprite, 1f), new AmbientTrafficSO.Vehicle(_sprite, 0f) },
                new[]
                {
                    new AmbientTrafficSO.Lane("Far", 1f, 0.375f, Color.gray, 0.75f, -27, new Vector2(18f, 30f)),
                    new AmbientTrafficSO.Lane("Near", 1f, 0.5f, Color.white, 0.7f, -23, new Vector2(35f, 60f)),
                });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_sprite);
            Object.DestroyImmediate(_texture);
        }

        [Test]
        public void GapsBetweenCars_StayInsideIntervalRange()
        {
            var schedule = new TrafficSchedule(_config, 1234);
            float elapsed = 0f;
            float lastSpawn = -1f;
            int spawns = 0;

            for (int i = 0; i < 100000; i++)
            {
                elapsed += Step;
                if (!schedule.Tick(Step, out _))
                {
                    continue;
                }

                if (lastSpawn >= 0f)
                {
                    float gap = elapsed - lastSpawn;
                    Assert.That(gap, Is.InRange(6f - Step, 15f + Step), $"gap #{spawns}");
                }

                lastSpawn = elapsed;
                spawns++;
            }

            Assert.That(spawns, Is.GreaterThan(100));
        }

        [Test]
        public void FirstCar_ComesWithinFirstDelayRange()
        {
            var schedule = new TrafficSchedule(_config, 99);
            Assert.That(schedule.TimeUntilNext, Is.InRange(1f, 4f));
        }

        [Test]
        public void ZeroDeltaTime_PausedGame_NeverSpawns()
        {
            var schedule = new TrafficSchedule(_config, 7);
            float before = schedule.TimeUntilNext;
            for (int i = 0; i < 10000; i++)
            {
                Assert.IsFalse(schedule.Tick(0f, out _));
            }

            Assert.AreEqual(before, schedule.TimeUntilNext);
        }

        [Test]
        public void Spawns_UseOnlyPickableVehicles_AndRollValuesInRange()
        {
            var schedule = new TrafficSchedule(_config, 42);
            bool sawRight = false;
            bool sawLeft = false;
            bool sawFar = false;
            bool sawNear = false;

            for (int i = 0; i < 200000; i++)
            {
                if (!schedule.Tick(Step, out TrafficSpawn spawn))
                {
                    continue;
                }

                Assert.AreEqual(0, spawn.VehicleIndex, "vehicle with weight 0 was picked");
                Assert.That(spawn.Height, Is.InRange(0.35f, 0.9f));
                Vector2 speed = _config.GetLane(spawn.LaneIndex).SpeedRange;
                Assert.That(spawn.SpeedPixels, Is.InRange(speed.x, speed.y));
                sawRight |= spawn.MovingRight;
                sawLeft |= !spawn.MovingRight;
                sawFar |= spawn.LaneIndex == 0;
                sawNear |= spawn.LaneIndex == 1;
            }

            Assert.IsTrue(sawRight && sawLeft, "cars should fly both ways");
            Assert.IsTrue(sawFar && sawNear, "both lanes should be used");
        }

        [Test]
        public void ConsecutiveCars_UsuallyFlyAtDifferentHeights()
        {
            var schedule = new TrafficSchedule(_config, 11);
            float last = -1f;
            int pairs = 0;
            int closePairs = 0;
            for (int i = 0; i < 200000; i++)
            {
                if (!schedule.Tick(Step, out TrafficSpawn spawn))
                {
                    continue;
                }

                if (last >= 0f)
                {
                    pairs++;
                    if (Mathf.Abs(spawn.Height - last) < TrafficSchedule.MinHeightGap)
                    {
                        closePairs++;
                    }
                }

                last = spawn.Height;
            }

            // Plain random would put about 1 pair in 2.5 this close; after re-rolls it is rare.
            Assert.That(closePairs, Is.LessThan(pairs / 10));
        }

        [Test]
        public void SameSeed_GivesSameTraffic()
        {
            var a = new TrafficSchedule(_config, 5);
            var b = new TrafficSchedule(_config, 5);
            for (int i = 0; i < 20000; i++)
            {
                bool spawnA = a.Tick(Step, out TrafficSpawn sa);
                bool spawnB = b.Tick(Step, out TrafficSpawn sb);
                Assert.AreEqual(spawnA, spawnB);
                Assert.AreEqual(sa.LaneIndex, sb.LaneIndex);
                Assert.AreEqual(sa.MovingRight, sb.MovingRight);
                Assert.AreEqual(sa.SpeedPixels, sb.SpeedPixels);
            }
        }

        [Test]
        public void NoVehicles_NeverSpawns()
        {
            _config.Configure(new AmbientTrafficSO.Vehicle[0], new[]
            {
                new AmbientTrafficSO.Lane("Far", 1f, 0.5f, Color.white, 0.9f, -27, new Vector2(20f, 30f)),
            });
            var schedule = new TrafficSchedule(_config, 3);
            for (int i = 0; i < 5000; i++)
            {
                Assert.IsFalse(schedule.Tick(Step, out _));
            }
        }
    }
}
