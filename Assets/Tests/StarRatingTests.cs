using System.IO;
using EchoGame.Core.Save;
using EchoGame.Gameplay.Level;
using EchoGame.UI.Results;
using NUnit.Framework;

namespace EchoGame.Tests
{
    /// <summary>Task 4.4b: stars from solve time, records that only get better, time text.</summary>
    public class StarRatingTests
    {
        [Test]
        public void Rate_UsesEachThresholdInclusively()
        {
            Assert.AreEqual(3, StarRating.Rate(30f, 45f, 70f, 115f));
            Assert.AreEqual(3, StarRating.Rate(45f, 45f, 70f, 115f));
            Assert.AreEqual(2, StarRating.Rate(45.02f, 45f, 70f, 115f));
            Assert.AreEqual(2, StarRating.Rate(70f, 45f, 70f, 115f));
            Assert.AreEqual(1, StarRating.Rate(115f, 45f, 70f, 115f));
            Assert.AreEqual(0, StarRating.Rate(115.02f, 45f, 70f, 115f));
            Assert.AreEqual(0, StarRating.Rate(-1f, 45f, 70f, 115f));
        }

        [Test]
        public void SuggestTimes_GoldIsFastestTimesMargin_RoundedUpTo5()
        {
            // 20.14 × 1.25 = 25.2 → 30; silver 60; bronze 30 × 3.4 = 102 → 105, raised to 30 + 120 = 150.
            StarRating.SuggestTimes(20.14f, out float gold, out float silver, out float bronze);

            Assert.AreEqual(30f, gold);
            Assert.AreEqual(60f, silver);
            Assert.AreEqual(150f, bronze);
        }

        [Test]
        public void SuggestTimes_ExactStepStays_AndGoldNeverBelowOneStep()
        {
            StarRating.SuggestTimes(40f, out float gold, out _, out _);
            Assert.AreEqual(50f, gold);

            StarRating.SuggestTimes(0f, out gold, out float silver, out float bronze);
            Assert.AreEqual(5f, gold);
            Assert.AreEqual(10f, silver);
            Assert.AreEqual(125f, bronze);
            Assert.AreEqual(10f, StarRating.RoundUp(10f));

            // A long level: 100 × 1.25 = 125, bronze 125 × 3.4 = 425 (above 125 + 120).
            StarRating.SuggestTimes(100f, out gold, out silver, out bronze);
            Assert.AreEqual(125f, gold);
            Assert.AreEqual(250f, silver);
            Assert.AreEqual(425f, bronze);
        }

        [Test]
        public void TicksToSeconds_CountsWholeTicks()
        {
            Assert.AreEqual(1f, StarRating.TicksToSeconds(50, 0.02f), 1e-5f);
            Assert.AreEqual(0f, StarRating.TicksToSeconds(-3, 0.02f), 1e-5f);
        }

        [Test]
        public void RecordCompletion_KeepsEachBestOnItsOwn()
        {
            var data = new SaveData();
            Assert.IsTrue(data.RecordCompletion("1-02", 2, 80f, 1));
            // Faster with more echoes: time and stars improve, echoes stay 2.
            Assert.IsTrue(data.RecordCompletion("1-02", 3, 40f, 3));
            // Slower with fewer echoes: only echoes improve.
            Assert.IsTrue(data.RecordCompletion("1-02", 1, 90f, 0));
            // Nothing better.
            Assert.IsFalse(data.RecordCompletion("1-02", 2, 50f, 2));
            Assert.IsFalse(data.RecordCompletion("", 0, 1f, 3));

            LevelRecord record = data.GetRecord("1-02");
            Assert.AreEqual(1, record.BestEchoes);
            Assert.AreEqual(40f, record.BestTime, 1e-5f);
            Assert.AreEqual(3, record.BestStars);
        }

        [Test]
        public void RecordCompletion_ClampsStarsAndAddsUpTotal()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 0, 10f, 9);
            data.RecordCompletion("1-02", 1, 50f, 2);
            Assert.AreEqual(3, data.GetBestStars("1-01"));
            Assert.AreEqual(5, data.TotalStars);
            Assert.AreEqual(0, data.GetBestStars("1-03"));
        }

        [Test]
        public void RecordCompletion_OldRecordWithoutTime_TakesTheFirstTime()
        {
            var data = new SaveData();
            data.RecordLevelCompleted("1-02", 1);
            Assert.IsFalse(data.GetRecord("1-02").HasTime);

            Assert.IsTrue(data.RecordCompletion("1-02", 1, 75f, 1));
            Assert.AreEqual(75f, data.GetRecord("1-02").BestTime, 1e-5f);
        }

        [Test]
        public void Load_Version2File_KeepsRecordsWithNoTimeOrStars()
        {
            string folder = Path.Combine(Path.GetTempPath(), "EchoGameStarTests_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, JsonSaveService.DefaultFileName),
                    "{\"Version\":2,\"LevelRecords\":[{\"LevelId\":\"1-02\",\"BestEchoes\":1},"
                    + "{\"LevelId\":\"1-03\",\"BestEchoes\":2,\"BestTime\":30.0,\"BestStars\":7},"
                    + "{\"LevelId\":\"1-03\",\"BestEchoes\":1,\"BestTime\":50.0,\"BestStars\":1}]}");

                var save = new JsonSaveService(folder);

                Assert.AreEqual(SaveData.CurrentVersion, save.Data.Version);
                Assert.AreEqual(2, save.Data.CompletedLevelCount);
                Assert.IsFalse(save.Data.GetRecord("1-02").HasTime);
                Assert.AreEqual(0, save.Data.GetBestStars("1-02"));
                LevelRecord merged = save.Data.GetRecord("1-03");
                Assert.AreEqual(1, merged.BestEchoes);
                Assert.AreEqual(30f, merged.BestTime, 1e-5f);
                Assert.AreEqual(3, merged.BestStars);
            }
            finally
            {
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }
            }
        }

        [Test]
        public void FormatTime_MinutesSecondsTenths()
        {
            Assert.AreEqual("0:42.5", ResultsMath.FormatTime(42.5f));
            Assert.AreEqual("0:42.4", ResultsMath.FormatTime(42.49f));
            Assert.AreEqual("1:05.0", ResultsMath.FormatTime(65f));
            Assert.AreEqual("12:03.0", ResultsMath.FormatTime(723f));
            Assert.AreEqual(ResultsMath.NoTime, ResultsMath.FormatTime(0f));
        }

        [Test]
        public void FormatGoals_WholeSeconds()
        {
            Assert.AreEqual("0:45  1:10  1:55", ResultsMath.FormatGoals(45f, 70f, 115f));
            Assert.AreEqual("12/60", ResultsMath.FormatStarTotal(12, 20, 3));
        }
    }
}
