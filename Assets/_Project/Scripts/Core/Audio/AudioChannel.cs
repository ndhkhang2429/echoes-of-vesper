namespace EchoGame.Core.Audio
{
    /// <summary>Which Audio Mixer group a sound is sent to.</summary>
    public enum AudioChannel
    {
        /// <summary>Sound effects made by Wren, puzzles and the level.</summary>
        Sfx,
        /// <summary>Sounds made by an echo: quieter, filtered, with a delay effect. A child of SFX in the mixer.</summary>
        Echo,
        /// <summary>Menus and HUD.</summary>
        Ui,
        /// <summary>Background music.</summary>
        Music,
    }

    /// <summary>A volume the player can change in the settings menu.</summary>
    public enum AudioBus
    {
        Master,
        Music,
        Sfx,
        Ui,
    }
}
