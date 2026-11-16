using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Pure timing helpers of the ending (task 3.8), kept apart from EndingDirector so EditMode tests can check them.
    /// </summary>
    public static class EndingMath
    {
        /// <summary>0 → 1 over <paramref name="duration"/> seconds; 1 when the duration is 0 or less.</summary>
        public static float Progress(float elapsed, float duration)
        {
            return duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
        }

        /// <summary>Smoothstep: slow start, slow end, for fades and light changes.</summary>
        public static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// A dying flicker: <paramref name="blinks"/> off-on blinks spread over the progress 0 → 1, on at the start,
        /// off for good once the progress reaches 1. Used by the core switching off and the clock changing.
        /// </summary>
        public static bool IsFlickerOn(float progress, int blinks)
        {
            if (progress >= 1f)
            {
                return false;
            }

            if (progress <= 0f || blinks <= 0)
            {
                return true;
            }

            int half = Mathf.FloorToInt(progress * blinks * 2f);
            return half % 2 == 0;
        }

        /// <summary>The letter's path from Wren's hand to Iris: a straight line lifted by a small arc.</summary>
        public static Vector2 LetterPosition(Vector2 from, Vector2 to, float progress, float arcHeight)
        {
            float t = Smooth(progress);
            Vector2 point = Vector2.Lerp(from, to, t);
            point.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            return point;
        }
    }
}
