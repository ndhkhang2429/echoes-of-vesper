using EchoGame.Core.Events;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Short "time rewind" glitch when a run ends (GDD 11, task 2.5, rewind shader task 4.1).
    /// Drives the weight of a dedicated global Volume (profile with only Chromatic Aberration)
    /// and the global shader float _RewindAmount read by sg_RunRewind (Full Screen Pass on Renderer2D)
    /// from the curve's start value down to 0, then switches itself off so Update costs nothing.
    /// _RewindAmount is a global (Shader.SetGlobalFloat), so the property must NOT be Exposed in the graph,
    /// and the material asset is never modified at runtime (no git noise).
    /// Uses unscaled time so the pulse still finishes if the game is paused while it plays.
    /// Purely visual: it never touches physics, so it cannot affect echo playback.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class RunEndFx : MonoBehaviour
    {
        // Global shader property read by sg_RunRewind. Cached ID: no string lookup per frame.
        private static readonly int RewindAmountId = Shader.PropertyToID("_RewindAmount");

        [Header("Listens to")]
        [SerializeField] private VoidEventChannelSO _runEnded;

        [Tooltip("Length of the pulse in seconds.")]
        [SerializeField, Min(0.01f)] private float _duration = 0.35f;

        [Tooltip("Volume weight over the pulse (x 0..1 = normalized time, y = weight).")]
        [SerializeField] private AnimationCurve _weightCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        [Tooltip("Peak of the rewind shader (_RewindAmount) at the start of the pulse. Follows the same curve. 0 = off.")]
        [SerializeField, Range(0f, 1f)] private float _rewindStrength = 1f;

        private Volume _volume;
        private float _elapsed;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.weight = 0f;
            Shader.SetGlobalFloat(RewindAmountId, 0f);
            // Runs only while a pulse plays.
            enabled = false;
            if (_runEnded != null)
            {
                // Subscribed for the object's lifetime (not OnEnable/OnDisable) because the
                // component disables itself between pulses.
                _runEnded.OnRaised += HandleRunEnded;
            }
        }

        private void OnDestroy()
        {
            if (_runEnded != null)
            {
                _runEnded.OnRaised -= HandleRunEnded;
            }
            // Never leave the screen glitched after leaving the level or Play Mode.
            Shader.SetGlobalFloat(RewindAmountId, 0f);
        }

        private void OnDisable()
        {
            if (_volume != null)
            {
                _volume.weight = 0f;
            }
            Shader.SetGlobalFloat(RewindAmountId, 0f);
        }

        private void HandleRunEnded()
        {
            _elapsed = 0f;
            Apply(_weightCurve.Evaluate(0f));
            enabled = true;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float t = _elapsed / _duration;
            if (t >= 1f)
            {
                enabled = false;
                return;
            }
            Apply(_weightCurve.Evaluate(t));
        }

        private void Apply(float weight)
        {
            _volume.weight = weight;
            Shader.SetGlobalFloat(RewindAmountId, weight * _rewindStrength);
        }
    }
}
