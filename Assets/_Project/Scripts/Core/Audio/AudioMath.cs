using UnityEngine;

namespace EchoGame.Core.Audio
{
    /// <summary>Converts between slider volume (0..1) and Audio Mixer decibels.</summary>
    public static class AudioMath
    {
        /// <summary>The Audio Mixer treats this as silence.</summary>
        public const float MinDecibels = -80f;

        // Below this linear volume the result is clamped to silence (avoids log10(0)).
        private const float MinLinear = 0.0001f;

        /// <summary>1 → 0 dB, 0.5 → about -6 dB, 0 → -80 dB (silent).</summary>
        public static float LinearToDecibels(float linear)
        {
            if (linear <= MinLinear)
            {
                return MinDecibels;
            }

            return Mathf.Max(MinDecibels, 20f * Mathf.Log10(linear));
        }

        /// <summary>Inverse of <see cref="LinearToDecibels"/>; -80 dB or lower gives 0.</summary>
        public static float DecibelsToLinear(float decibels)
        {
            if (decibels <= MinDecibels)
            {
                return 0f;
            }

            return Mathf.Pow(10f, decibels / 20f);
        }
    }
}
