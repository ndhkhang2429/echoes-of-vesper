using System;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// The player's settings (GDD 10), saved with the game. Volumes go from 0 (silent) to 1, where 1 is
    /// the mix as set in the Audio Mixer. Applied at boot and whenever the settings menu changes them
    /// (see GameSettings).
    /// </summary>
    [Serializable]
    public class SettingsData
    {
        public float MusicVolume = 1f;
        /// <summary>Sound effects and menu sounds.</summary>
        public float SfxVolume = 1f;
        public bool Fullscreen = true;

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
