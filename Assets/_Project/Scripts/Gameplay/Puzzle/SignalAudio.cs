using EchoGame.Core.Audio;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Plays a sound when a puzzle part switches on or off during a run: a plate pressed, a lever pulled,
    /// a door opening. Put it on the same GameObject as a SignalSource (plate, lever, button)
    /// or a SignalReceiver (door). Resets are silent, because neither raises its event when a run restarts.
    /// Sound only: it never changes the signal.
    /// </summary>
    public class SignalAudio : MonoBehaviour
    {
        [Header("Cues")]
        [SerializeField] private AudioCueSO _onCue;
        [SerializeField] private AudioCueSO _offCue;

        private SignalSource _source;
        private SignalReceiver _receiver;
        private IAudioService _audio;

        private void Awake()
        {
            TryGetComponent(out _source);
            TryGetComponent(out _receiver);
            if (_source == null && _receiver == null)
            {
                Debug.LogError($"{name}: {nameof(SignalAudio)} needs a SignalSource or SignalReceiver on the same object.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _audio);
            if (_source != null)
            {
                _source.OnSignalChanged += HandleChanged;
            }

            if (_receiver != null)
            {
                _receiver.OnActiveChanged += HandleChanged;
            }
        }

        private void OnDisable()
        {
            if (_source != null)
            {
                _source.OnSignalChanged -= HandleChanged;
            }

            if (_receiver != null)
            {
                _receiver.OnActiveChanged -= HandleChanged;
            }
        }

        private void HandleChanged(bool isOn)
        {
            AudioCueSO cue = isOn ? _onCue : _offCue;
            if (_audio != null && cue != null)
            {
                _audio.PlayAt(cue, transform.position);
            }
        }
    }
}
