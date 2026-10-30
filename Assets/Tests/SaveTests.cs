using System.IO;
using EchoGame.Core.Save;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class SaveTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "EchoGameSaveTests_" + System.Guid.NewGuid().ToString("N"));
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
        public void NoFile_StartsEmpty()
        {
            var save = new JsonSaveService(_folder);

            Assert.AreEqual(0, save.Data.FragmentCount);
            Assert.AreEqual(SaveData.CurrentVersion, save.Data.Version);
        }

        [Test]
        public void AddFragment_SameIdTwice_IsStoredOnce()
        {
            var data = new SaveData();

            Assert.IsTrue(data.AddFragment("frag_01"));
            Assert.IsFalse(data.AddFragment("frag_01"));
            Assert.IsFalse(data.AddFragment(""));
            Assert.AreEqual(1, data.FragmentCount);
            Assert.IsTrue(data.HasFragment("frag_01"));
            Assert.IsFalse(data.HasFragment("frag_02"));
        }

        [Test]
        public void SaveThenLoad_KeepsFragments()
        {
            var save = new JsonSaveService(_folder);
            save.Data.AddFragment("frag_01");
            save.Data.AddFragment("frag_03");
            Assert.IsTrue(save.Save());

            var loaded = new JsonSaveService(_folder);

            Assert.AreEqual(2, loaded.Data.FragmentCount);
            Assert.IsTrue(loaded.Data.HasFragment("frag_03"));
            Assert.IsFalse(File.Exists(loaded.FilePath + ".tmp"));
        }

        [Test]
        public void BrokenFile_FallsBackToBackup()
        {
            var save = new JsonSaveService(_folder);
            save.Data.AddFragment("frag_01");
            save.Save();
            save.Data.AddFragment("frag_02");
            save.Save(); // The first save is now the backup.
            File.WriteAllText(save.FilePath, "{ not json");

            var loaded = new JsonSaveService(_folder);

            Assert.IsTrue(loaded.Data.HasFragment("frag_01"));
            Assert.IsFalse(loaded.Data.HasFragment("frag_02"));
        }

        [Test]
        public void BrokenFileWithoutBackup_StartsEmpty()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName), "garbage");

            var loaded = new JsonSaveService(_folder);

            Assert.AreEqual(0, loaded.Data.FragmentCount);
        }

        [Test]
        public void HandEditedFile_DropsEmptyAndRepeatedIds()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":1,\"CollectedFragmentIds\":[\"frag_01\",\"\",\"frag_01\",\"frag_02\"]}");

            var loaded = new JsonSaveService(_folder);

            Assert.AreEqual(2, loaded.Data.FragmentCount);
        }

        [Test]
        public void DeleteAll_RemovesFileAndData()
        {
            var save = new JsonSaveService(_folder);
            save.Data.AddFragment("frag_01");
            save.Save();

            save.DeleteAll();

            Assert.IsFalse(File.Exists(save.FilePath));
            Assert.AreEqual(0, save.Data.FragmentCount);
            Assert.AreEqual(0, new JsonSaveService(_folder).Data.FragmentCount);
        }
    }
}
