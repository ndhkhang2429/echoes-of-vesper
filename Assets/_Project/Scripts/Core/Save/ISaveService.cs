namespace EchoGame.Core.Save
{
    /// <summary>
    /// The single save slot (GDD 9). Registered in the ServiceLocator by the Bootstrapper; callers change
    /// Data and then call Save. Loaded once at boot, so reading Data costs nothing.
    /// </summary>
    public interface ISaveService
    {
        /// <summary>The loaded save. Never null.</summary>
        SaveData Data { get; }

        /// <summary>Writes Data to disk. Returns false (and logs a warning) if the file could not be written.</summary>
        bool Save();

        /// <summary>Deletes the save file and starts over with empty data.</summary>
        void DeleteAll();
    }
}
