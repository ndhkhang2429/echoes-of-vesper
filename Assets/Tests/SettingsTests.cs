using System.IO;
using EchoGame.Core.Save;
using EchoGame.Core.Settings;
using EchoGame.UI.Menu;
using NUnit.Framework;

namespace EchoGame.Tests
{
    /// <summary>Task 4.3: SCREEN SHAKE and VSYNC settings, saving them, and old saves without them.</summary>
    public class SettingsTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "EchoGameSettingsTests_" + System.Guid.NewGuid().ToString("N"));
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
        public void NewSettings_ShakeAndVSyncOn()
        {
            var settings = new SettingsData();

            Assert.IsTrue(settings.ScreenShake);
            Assert.IsTrue(settings.VSync);
        }

        [Test]
        public void SaveThenLoad_KeepsShakeAndVSync()
        {
            var save = new JsonSaveService(_folder);
            save.Data.Settings.ScreenShake = false;
            save.Data.Settings.VSync = false;
            Assert.IsTrue(save.Save());

            var loaded = new JsonSaveService(_folder);

            Assert.IsFalse(loaded.Data.Settings.ScreenShake);
            Assert.IsFalse(loaded.Data.Settings.VSync);
        }

        [Test]
        public void Load_SaveFromBeforeTask43_GetsShakeAndVSyncOn()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":2,\"Settings\":{\"MusicVolume\":0.5,\"SfxVolume\":0.7,\"Fullscreen\":false}}");

            var save = new JsonSaveService(_folder);

            Assert.AreEqual(0.5f, save.Data.Settings.MusicVolume, 1e-6f);
            Assert.IsFalse(save.Data.Settings.Fullscreen);
            Assert.IsTrue(save.Data.Settings.ScreenShake);
            Assert.IsTrue(save.Data.Settings.VSync);
        }

        [Test]
        public void TargetFrameRate_UncappedWithVSync_CappedWithout()
        {
            Assert.AreEqual(-1, GameSettings.TargetFrameRate(true));
            Assert.AreEqual(GameSettings.UnsyncedFrameRate, GameSettings.TargetFrameRate(false));
        }

        [Test]
        public void ShakeGain_OneOrZero()
        {
            Assert.AreEqual(1f, GameSettings.ShakeGain(true));
            Assert.AreEqual(0f, GameSettings.ShakeGain(false));
        }

        [Test]
        public void FormatOnOff()
        {
            Assert.AreEqual("ON", MenuMath.FormatOnOff(true));
            Assert.AreEqual("OFF", MenuMath.FormatOnOff(false));
        }
    }
}
