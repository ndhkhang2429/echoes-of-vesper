using EchoGame.Core.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Glue between the level events and the Cinemachine follow camera (task 2.3).
    /// On every run start Wren is teleported back to the spawn point, so the camera must cut there
    /// instead of gliding across the level with its damping. On death it plays a small impulse shake.
    /// Purely visual: it never touches physics, so it cannot affect echo playback.
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _followCamera;

        [Tooltip("Plays the death shake. Needs a CinemachineImpulseListener extension on the follow camera.")]
        [SerializeField] private CinemachineImpulseSource _impulseSource;

        [Header("Listens to")]
        [SerializeField] private VoidEventChannelSO _runStarted;
        [SerializeField] private VoidEventChannelSO _playerDied;

        [Tooltip("Multiplier on the impulse source's Default Velocity. Keep small: a few pixels at 384x216.")]
        [SerializeField, Min(0f)] private float _deathShakeForce = 1f;

        private void OnEnable()
        {
            if (_runStarted != null)
            {
                _runStarted.OnRaised += HandleRunStarted;
            }
            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }
        }

        private void OnDisable()
        {
            if (_runStarted != null)
            {
                _runStarted.OnRaised -= HandleRunStarted;
            }
            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
            }
        }

        private void HandleRunStarted()
        {
            // Forget the previous camera state: the next brain update places the camera
            // straight on Wren (still respecting the confiner), with no damping.
            if (_followCamera != null)
            {
                _followCamera.PreviousStateIsValid = false;
            }
        }

        private void HandlePlayerDied()
        {
            if (_impulseSource != null)
            {
                _impulseSource.GenerateImpulse(_deathShakeForce);
            }
        }
    }
}
