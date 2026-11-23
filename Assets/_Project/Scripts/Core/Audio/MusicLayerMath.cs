using UnityEngine;

namespace EchoGame.Core.Audio
{
    /// <summary>
    /// Pure math for the layered music (task 4.2): which filter / delay values a layer uses and how
    /// the current values glide towards them. No Unity objects, so it is covered by EditMode tests.
    /// </summary>
    public static class MusicLayerMath
    {
        /// <summary>Highest cutoff: the low-pass filter lets everything through (no audible effect).</summary>
        public const float OpenCutoffHz = 22000f;

        /// <summary>Lowest cutoff accepted, so the music never goes fully silent through the filter.</summary>
        public const float MinCutoffHz = 200f;

        /// <summary>
        /// Value for <paramref name="layer"/> from a table where index = number of echoes.
        /// Layers past the end use the last entry. A negative layer (outside a level) or an empty
        /// table gives <paramref name="neutral"/>.
        /// </summary>
        public static float Evaluate(float[] table, int layer, float neutral)
        {
            if (layer < 0 || table == null || table.Length == 0)
            {
                return neutral;
            }

            return table[Mathf.Min(layer, table.Length - 1)];
        }

        /// <summary>
        /// Smoothing factor for one frame of an exponential glide: about 95 % of the way after
        /// <paramref name="smoothTime"/> seconds, the same at any frame rate.
        /// </summary>
        public static float GlideFactor(float deltaTime, float smoothTime)
        {
            if (smoothTime <= 0f)
            {
                return 1f;
            }

            // exp(-3) ≈ 0.05, so 95 % of the gap is closed after smoothTime.
            return 1f - Mathf.Exp(-3f * deltaTime / smoothTime);
        }

        /// <summary>
        /// Moves a cutoff towards its target in octaves (log scale), so 5 kHz → 10 kHz sounds as
        /// fast as 10 kHz → 20 kHz. Snaps when within 1 Hz.
        /// </summary>
        public static float GlideCutoff(float current, float target, float factor)
        {
            current = Mathf.Clamp(current, MinCutoffHz, OpenCutoffHz);
            target = Mathf.Clamp(target, MinCutoffHz, OpenCutoffHz);
            float octaves = Mathf.Lerp(Mathf.Log(current, 2f), Mathf.Log(target, 2f), factor);
            float next = Mathf.Pow(2f, octaves);
            return Mathf.Abs(next - target) < 1f ? target : next;
        }

        /// <summary>Moves a 0..1 mix value towards its target. Snaps when within 0.001.</summary>
        public static float GlideMix(float current, float target, float factor)
        {
            float next = Mathf.Lerp(current, target, factor);
            return Mathf.Abs(next - target) < 0.001f ? target : next;
        }
    }
}
