using System;
using System.IO;
using UnityEngine;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// Saves SaveData as readable JSON (JsonUtility) in one file, by default
    /// Application.persistentDataPath/save.json. Writing goes to a temporary file first and then
    /// replaces the real one, keeping the previous version as save.json.bak, so a crash or power cut
    /// while saving never leaves a broken save. A file that cannot be read falls back to the backup,
    /// then to a fresh save. Plain C# class: EditMode tests use it with a temporary folder.
    /// </summary>
    public sealed class JsonSaveService : ISaveService
    {
        public const string DefaultFileName = "save.json";

        private readonly string _folder;
        private readonly string _path;
        private readonly string _tempPath;
        private readonly string _backupPath;

        public JsonSaveService(string folder, string fileName = DefaultFileName)
        {
            _folder = folder;
            _path = Path.Combine(folder, fileName);
            _tempPath = _path + ".tmp";
            _backupPath = _path + ".bak";
            Load();
        }

        /// <inheritdoc />
        public SaveData Data { get; private set; }

        /// <summary>Full path of the save file.</summary>
        public string FilePath => _path;

        /// <summary>Reads the file again, replacing Data.</summary>
        public void Load()
        {
            SaveData data = TryRead(_path) ?? TryRead(_backupPath) ?? new SaveData();
            if (data.Version > SaveData.CurrentVersion)
            {
                Debug.LogWarning($"Save file {_path} is version {data.Version}, newer than this game ({SaveData.CurrentVersion}). Loading what it can.");
            }

            data.Normalize();
            data.Version = SaveData.CurrentVersion;
            Data = data;
        }

        /// <inheritdoc />
        public bool Save()
        {
            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllText(_tempPath, JsonUtility.ToJson(Data, true));
                if (File.Exists(_path))
                {
                    // Swaps the files in one step and keeps the old one as the backup.
                    File.Replace(_tempPath, _path, _backupPath);
                }
                else
                {
                    File.Move(_tempPath, _path);
                }

                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException
                                              || exception is PlatformNotSupportedException)
            {
                Debug.LogWarning($"Could not write the save file {_path}: {exception.Message}");
                return false;
            }
        }

        /// <inheritdoc />
        public void DeleteAll()
        {
            DeleteFile(_path);
            DeleteFile(_backupPath);
            DeleteFile(_tempPath);
            Data = new SaveData();
        }

        private static SaveData TryRead(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (data == null)
                {
                    Debug.LogWarning($"Save file {path} is empty, ignored.");
                }

                return data;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException
                                              || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file {path} could not be read ({exception.Message}), ignored.");
                return null;
            }
        }

        private static void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not delete {path}: {exception.Message}");
            }
        }
    }
}
