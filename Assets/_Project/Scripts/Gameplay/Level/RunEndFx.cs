using EchoGame.Core.Events;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Short chromatic aberration "time glitch" when a run ends (GDD 11, task 2.5).
    /// Drives the weight of a dedicated global Volume (profile with only Chromatic Aberration)
    /// from the curve's start value down to 0, then switches itself off so Update costs nothing.
    /// Uses unscaled time so the pulse still finishes if the game is paused while it plays.
    /// Purely visual: it never touches physics, so it cannot affect echo playback.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class RunEndFx : MonoBehaviour
    {
        [Header("Listens to")]
        [SerializeField] private VoidEventChannelSO _runEnded;

        [Tooltip("Length of the pulse in seconds.")]
        [SerializeField, Min(0.01f)] private float _duration = 0.35f;

        [Tooltip("Volume weight over the pulse (x 0..1 = normalized time, y = weight).")]
        [SerializeField] private AnimationCurve _weightCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private Volume _volume;
        private float _elapsed;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.weight = 0f;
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
        }

        private void OnDisable()
        {
            if (_volume != null)
            {
                _volume.weight = 0f;
            }
        }

        private void HandleRunEnded()
        {
            _elapsed = 0f;
            _volume.weight = _weightCurve.Evaluate(0f);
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
            _volume.weight = _weightCurve.Evaluate(t);
        }
    }
}
