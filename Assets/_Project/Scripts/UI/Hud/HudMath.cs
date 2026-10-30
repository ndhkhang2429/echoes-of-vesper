using UnityEngine;

namespace EchoGame.UI.Hud
{
    /// <summary>Small pure helpers of the HUD, kept apart so EditMode tests can check them.</summary>
    public static class HudMath
    {
        /// <summary>
        /// Width in whole pixels of a bar that is <paramref name="fraction"/> full.
        /// Rounds up, so the bar only looks empty when the time is really up.
        /// </summary>
        public static int FillPixels(float fraction, int fullWidth)
        {
            return Mathf.Clamp(Mathf.CeilToInt(Mathf.Clamp01(fraction) * fullWidth), 0, fullWidth);
        }

        /// <summary>True during the first half of each blink, false during the second half.</summary>
        public static bool IsBlinkOn(float time, float blinksPerSecond)
        {
            return Mathf.Repeat(time * blinksPerSecond, 1f) < 0.5f;
        }

        /// <summary>
        /// Alpha of a banner that stays fully visible for <paramref name="hold"/> seconds,
        /// then fades out over <paramref name="fade"/> seconds.
        /// </summary>
        public static float BannerAlpha(float elapsed, float hold, float fade)
        {
            if (elapsed <= hold)
            {
                return 1f;
            }

            return fade <= 0f ? 0f : Mathf.Clamp01(1f - (elapsed - hold) / fade);
        }
    }
}
