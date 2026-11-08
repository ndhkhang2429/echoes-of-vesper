using EchoGame.Core.Audio;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Plays an enemy's sounds from its brain's events: a warning beep when it spots a target, a hum when a turret charges,
    /// a shot when it fires, a blast when it blows up. Resets are silent (the brain raises no event on reset). Sound only.
    /// </summary>
    public class EnemyAudio : MonoBehaviour
    {
        [SerializeField] private EnemyBrain _brain;

        [Header("Cues")]
        [Tooltip("Played when it starts warning (drone Windup, cop Aim).")]
        [SerializeField] private AudioCueSO _alertCue;
        [Tooltip("Played when a turret starts its warning before a shot (Charge).")]
        [SerializeField] private AudioCueSO _chargeCue;
        [SerializeField] private AudioCueSO _explodeCue;
        [SerializeField] private AudioCueSO _shootCue;

        private IAudioService _audio;

        private void OnEnable()
        {
            if (_brain == null)
            {
                Debug.LogError($"{name}: {nameof(EnemyAudio)} needs the Brain.", this);
                enabled = false;
                return;
            }

            ServiceLocator.TryGet(out _audio);
            _brain.OnStateChanged += HandleStateChanged;
            _brain.OnExploded += HandleExploded;
            _brain.OnFired += HandleFired;
        }

        private void OnDisable()
        {
            if (_brain == null)
            {
                return;
            }

            _brain.OnStateChanged -= HandleStateChanged;
            _brain.OnExploded -= HandleExploded;
            _brain.OnFired -= HandleFired;
        }

        private void HandleStateChanged(EnemyStateId state)
        {
            if (state == EnemyStateId.Windup || state == EnemyStateId.Aim)
            {
                Play(_alertCue);
            }
            else if (state == EnemyStateId.Charge)
            {
                Play(_chargeCue);
            }
        }

        private void HandleExploded()
        {
            Play(_explodeCue);
        }

        private void HandleFired()
        {
            Play(_shootCue);
        }

        private void Play(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.PlayAt(cue, _brain.Position);
            }
        }
    }
}
