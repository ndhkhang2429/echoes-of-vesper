using System.Collections.Generic;
using System.IO;
using EchoGame.Core.Save;
using EchoGame.Core.Settings;
using EchoGame.Gameplay.Level;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class ProgressTests
    {
        private static readonly List<string> Levels = new List<string> { "1-01", "1-02", "1-03" };

        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "EchoGameProgressTests_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [Test]
        public void RecordLevelCompleted_KeepsFewestEchoes()
        {
            var data = new SaveData();

            Assert.IsTrue(data.RecordLevelCompleted("1-02", 3));
            Assert.IsTrue(data.RecordLevelCompleted("1-02", 1));
            Assert.IsFalse(data.RecordLevelCompleted("1-02", 2));
            Assert.IsFalse(data.RecordLevelCompleted("", 0));

            Assert.IsTrue(data.TryGetBestEchoes("1-02", out int best));
            Assert.AreEqual(1, best);
            Assert.AreEqual(1, data.CompletedLevelCount);
            Assert.IsFalse(data.TryGetBestEchoes("1-03", out _));
        }

        [Test]
        public void IsUnlocked_OpensOneLevelAtATime()
        {
            var data = new SaveData();

            Assert.IsTrue(LevelProgress.IsUnlocked(Levels, 0, data));
            Assert.IsFalse(LevelProgress.IsUnlocked(Levels, 1, data));

            data.RecordLevelCompleted("1-01", 0);

            Assert.IsTrue(LevelProgress.IsUnlocked(Levels, 1, data));
            Assert.IsFalse(LevelProgress.IsUnlocked(Levels, 2, data));
            Assert.IsFalse(LevelProgress.IsUnlocked(Levels, 3, data));
            Assert.IsFalse(LevelProgress.IsUnlocked(Levels, 1, null));
        }

        [Test]
        public void IsUnlocked_CompletedLevelStaysOpen_WhenALevelIsAddedBeforeIt()
        {
            var data = new SaveData();
            data.RecordLevelCompleted("1-02", 1);

            // 1-01 did not exist when 1-02 was completed.
            Assert.IsTrue(LevelProgress.IsUnlocked(Levels, 1, data));
            Assert.IsTrue(LevelProgress.IsUnlocked(Levels, 2, data));
        }

        [Test]
        public void ContinueIndex_IsFirstOpenLevelNotCompleted()
        {
            var data = new SaveData();
            Assert.AreEqual(0, LevelProgress.ContinueIndex(Levels, data));

            data.RecordLevelCompleted("1-01", 0);
            Assert.AreEqual(1, LevelProgress.ContinueIndex(Levels, data));

            data.RecordLevelCompleted("1-02", 1);
            data.RecordLevelCompleted("1-03", 1);
            Assert.AreEqual(2, LevelProgress.ContinueIndex(Levels, data));

            Assert.AreEqual(-1, LevelProgress.ContinueIndex(new List<string>(), data));
        }

        [Test]
        public void SaveThenLoad_KeepsRecordsAndSettings()
        {
            var save = new JsonSaveService(_folder);
            save.Data.RecordLevelCompleted("1-02", 1);
            save.Data.Settings.MusicVolume = 0.4f;
            save.Data.Settings.Fullscreen = false;
            Assert.IsTrue(save.Save());

            var loaded = new JsonSaveService(_folder);

            Assert.IsTrue(loaded.Data.IsLevelCompleted("1-02"));
            Assert.AreEqual(0.4f, loaded.Data.Settings.MusicVolume, 1e-6f);
            Assert.AreEqual(1f, loaded.Data.Settings.SfxVolume, 1e-6f);
            Assert.IsFalse(loaded.Data.Settings.Fullscreen);
        }

        [Test]
        public void Load_Version1File_GetsDefaultSettings()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":1,\"CollectedFragmentIds\":[\"frag_02\"]}");

            var save = new JsonSaveService(_folder);

            Assert.AreEqual(SaveData.CurrentVersion, save.Data.Version);
            Assert.IsTrue(save.Data.HasFragment("frag_02"));
            Assert.AreEqual(0, save.Data.CompletedLevelCount);
            Assert.AreEqual(1f, save.Data.Settings.MusicVolume, 1e-6f);
            Assert.AreEqual(1f, save.Data.Settings.SfxVolume, 1e-6f);
            Assert.IsTrue(save.Data.Settings.Fullscreen);
        }

        [Test]
        public void Load_HandEditedFile_ClampsVolumesAndMergesRepeatedLevels()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":2,\"LevelRecords\":[{\"LevelId\":\"1-02\",\"BestEchoes\":3},{\"LevelId\":\"\",\"BestEchoes\":0},"
                + "{\"LevelId\":\"1-02\",\"BestEchoes\":1}],\"Settings\":{\"MusicVolume\":4.0,\"SfxVolume\":-1.0,\"Fullscreen\":true}}");

            var save = new JsonSaveService(_folder);

            Assert.AreEqual(1, save.Data.CompletedLevelCount);
            Assert.IsTrue(save.Data.TryGetBestEchoes("1-02", out int best));
            Assert.AreEqual(1, best);
            Assert.AreEqual(1f, save.Data.Settings.MusicVolume, 1e-6f);
            Assert.AreEqual(0f, save.Data.Settings.SfxVolume, 1e-6f);
        }

        [Test]
        public void WindowSize_IsBiggestWholeMultipleThatFits()
        {
            var reference = new Vector2Int(384, 216);

            Assert.AreEqual(new Vector2Int(1536, 864), GameSettings.WindowSize(1920, 1080, reference, 0.85f));
            Assert.AreEqual(new Vector2Int(1152, 648), GameSettings.WindowSize(1366, 768, reference, 0.85f));
            Assert.AreEqual(new Vector2Int(384, 216), GameSettings.WindowSize(300, 200, reference, 0.85f));
        }
    }
}
