using UnityEngine;

namespace EchoGame.Core.Audio
{
    /// <summary>
    /// How the level music changes with the number of echoes (GDD 11, task 4.2). The tracks are
    /// finished mixes with no separate instrument stems, so each echo "adds a layer" by opening a
    /// low-pass filter (alone = muffled, more echoes = brighter) and raising a delay on the Music
    /// group (the music literally echoes). Index of each table = echoes on screen (vanished ones do
    /// not count); counts past the end use the last entry. Outside a level the music is untouched.
    /// One asset: Data/Settings/MusicLayers, on the AudioService in Boot. Can be tuned in Play mode.
    /// </summary>
    [CreateAssetMenu(fileName = "MusicLayers", menuName = "EchoGame/Audio/Music Layers")]
    public class MusicLayersSO : ScriptableObject
    {
        [Tooltip("Low-pass cutoff in Hz for 0, 1, 2, 3+ echoes. 22000 = filter fully open.")]
        [SerializeField] private float[] _cutoffHz = { 5500f, 10000f, 16000f, 22000f };

        [Tooltip("Delay (Echo effect) wet mix, 0..1, for 0, 1, 2, 3+ echoes.")]
        [SerializeField] private float[] _echoWet = { 0f, 0.12f, 0.2f, 0.28f };

        [Tooltip("Seconds for the music to settle after the echo count changes (unscaled time).")]
        [SerializeField, Min(0f)] private float _smoothTime = 0.8f;

        public float SmoothTime => _smoothTime;

        /// <summary>Cutoff for this many echoes; -1 (outside a level) = fully open.</summary>
        public float CutoffFor(int layer)
        {
            return MusicLayerMath.Evaluate(_cutoffHz, layer, MusicLayerMath.OpenCutoffHz);
        }

        /// <summary>Delay wet mix for this many echoes; -1 (outside a level) = 0.</summary>
        public float EchoWetFor(int layer)
        {
            return Mathf.Clamp01(MusicLayerMath.Evaluate(_echoWet, layer, 0f));
        }
    }
}
