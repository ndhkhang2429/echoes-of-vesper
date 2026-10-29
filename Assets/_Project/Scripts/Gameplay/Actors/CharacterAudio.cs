using EchoGame.Core.Audio;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Footsteps, jump and landing sounds from what the CharacterMotor does, so Wren and every echo
    /// share one script. Echoes set Channel to Echo (quieter, with the echo effect in the mixer).
    /// Sound only: listens to the motor and never changes movement, so it cannot cause desync.
    /// Runs after the motor each tick, so it sees this tick's result.
    /// Silent when no audio service is registered (e.g. Play From Boot switched off).
    /// </summary>
    [DefaultExecutionOrder(110)]
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterAudio : MonoBehaviour
    {
        // Same threshold as CharacterAnimator, so steps play exactly while the Run animation does.
        private const float RunSpeedThreshold = 0.1f;

        [Header("Cues")]
        [SerializeField] private AudioCueSO _stepCue;
        [SerializeField] private AudioCueSO _jumpCue;
        [SerializeField] private AudioCueSO _landCue;

        [Header("Routing")]
        [Tooltip("Sfx for Wren, Echo for the Echo prefab.")]
        [SerializeField] private AudioChannel _channel = AudioChannel.Sfx;

        [Header("Timing")]
        [Tooltip("Seconds between footsteps while running. Two steps per Run animation loop.")]
        [SerializeField, Min(0.05f)] private float _stepInterval = 0.5f;
        [Tooltip("Landings slower than this (units/s) are silent, e.g. stepping down a tiny ledge.")]
        [SerializeField, Min(0f)] private float _minLandSpeed = 3f;

        private CharacterMotor _motor;
        private IAudioService _audio;
        private float _stepTimer;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        private void OnEnable()
        {
            // Looked up on every enable: pooled echoes are enabled again for each run.
            ServiceLocator.TryGet(out _audio);
            _stepTimer = 0f;
            _motor.OnJumped += HandleJumped;
            _motor.OnLanded += HandleLanded;
        }

        private void OnDisable()
        {
            _motor.OnJumped -= HandleJumped;
            _motor.OnLanded -= HandleLanded;
        }

        private void FixedUpdate()
        {
            float relativeSpeed = _motor.Velocity.x - _motor.GroundVelocity.x;
            bool isRunning = _motor.IsGrounded && Mathf.Abs(relativeSpeed) > RunSpeedThreshold;
            if (!isRunning)
            {
                // The first step plays as soon as running starts.
                _stepTimer = 0f;
                return;
            }

            _stepTimer -= Time.fixedDeltaTime;
            if (_stepTimer <= 0f)
            {
                _stepTimer += _stepInterval;
                Play(_stepCue);
            }
        }

        private void HandleJumped()
        {
            Play(_jumpCue);
        }

        private void HandleLanded(float fallSpeed)
        {
            // Landing counts as a step, so running on does not add one on the same tick.
            _stepTimer = _stepInterval;
            if (fallSpeed >= _minLandSpeed)
            {
                Play(_landCue);
            }
        }

        private void Play(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.PlayAt(cue, _motor.Position, _channel);
            }
        }
    }
}
