using System;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// The player's settings (GDD 10), saved with the game. Volumes go from 0 (silent) to 1, where 1 is
    /// the mix as set in the Audio Mixer. Applied at boot and whenever the settings menu changes them
    /// (see GameSettings). Fields added later (ScreenShake, VSync) keep their default when an older file
    /// lacks them, because JsonUtility only overwrites the fields it finds.
    /// </summary>
    [Serializable]
    public class SettingsData
    {
        public float MusicVolume = 1f;
        /// <summary>Sound effects and menu sounds.</summary>
        public float SfxVolume = 1f;
        public bool Fullscreen = true;
        /// <summary>Camera shake on death, hard landings and explosions (task 4.3). Off for players who get motion sick.</summary>
        public bool ScreenShake = true;
        /// <summary>Waits for the monitor between frames (task 4.3). Off = up to GameSettings.UnsyncedFrameRate.</summary>
        public bool VSync = true;

        /// <summary>Keeps volumes inside 0..1, also for a hand-edited file.</summary>
        internal void Normalize()
        {
            MusicVolume = Clamp01(MusicVolume);
            SfxVolume = Clamp01(SfxVolume);
        }

        private static float Clamp01(float value)
        {
            // NaN fails both comparisons, so it falls through to the default.
            if (value >= 0f && value <= 1f)
            {
                return value;
            }

            return value > 1f ? 1f : value < 0f ? 0f : 1f;
        }
    }
}
