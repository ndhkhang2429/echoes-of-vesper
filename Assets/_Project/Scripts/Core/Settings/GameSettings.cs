using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using UnityEngine;

namespace EchoGame.Core.Settings
{
    /// <summary>
    /// Applies SettingsData to the running game: music and sound volume through IAudioService,
    /// fullscreen or window through Screen. Called by the Bootstrapper at start and by the settings menu.
    /// Changing the screen mode is skipped when it is already right, so booting never makes the window blink.
    /// </summary>
    public static class GameSettings
    {
        /// <summary>Must match Reference Resolution on the Pixel Perfect Camera.</summary>
        public static readonly Vector2Int ReferenceResolution = new Vector2Int(384, 216);

        // The window may use up to this share of the screen height.
        private const float WindowScreenShare = 0.85f;

        /// <summary>Applies every setting.</summary>
        public static void Apply(SettingsData settings, IAudioService audio)
        {
            ApplyVolumes(settings, audio);
            ApplyFullscreen(settings.Fullscreen);
        }

        public static void ApplyVolumes(SettingsData settings, IAudioService audio)
        {
            if (audio == null)
            {
                return;
            }

            audio.SetVolume(AudioBus.Music, settings.MusicVolume);
            audio.SetVolume(AudioBus.Sfx, settings.SfxVolume);
            audio.SetVolume(AudioBus.Ui, settings.SfxVolume);
        }

        /// <summary>
        /// Fullscreen uses the desktop resolution (borderless). A window gets the biggest whole multiple of
        /// 384 × 216 that fits the screen, so the game picture fills it without black bars.
        /// Does nothing in the Editor's Game view.
        /// </summary>
        public static void ApplyFullscreen(bool isFullscreen)
        {
            if (Application.isEditor)
            {
                return;
            }

            DisplayInfo display = Screen.mainWindowDisplayInfo;
            int displayWidth = display.width > 0 ? display.width : Screen.currentResolution.width;
            int displayHeight = display.height > 0 ? display.height : Screen.currentResolution.height;

            if (isFullscreen)
            {
                if (Screen.fullScreenMode != FullScreenMode.FullScreenWindow)
                {
                    Screen.SetResolution(displayWidth, displayHeight, FullScreenMode.FullScreenWindow);
                }

                return;
            }

            if (Screen.fullScreenMode != FullScreenMode.Windowed)
            {
                Vector2Int size = WindowSize(displayWidth, displayHeight, ReferenceResolution, WindowScreenShare);
                Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
            }
        }

        /// <summary>
        /// Biggest whole multiple of <paramref name="reference"/> whose height is at most
        /// <paramref name="share"/> of the screen and whose width fits the screen; at least 1×.
        /// </summary>
        public static Vector2Int WindowSize(int displayWidth, int displayHeight, Vector2Int reference, float share)
        {
            int byHeight = Mathf.FloorToInt(displayHeight * share) / Mathf.Max(1, reference.y);
            int byWidth = displayWidth / Mathf.Max(1, reference.x);
            int zoom = Mathf.Max(1, Mathf.Min(byHeight, byWidth));
            return new Vector2Int(reference.x * zoom, reference.y * zoom);
        }
    }
}
