using System;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Drives a CharacterMotor from a Recording instead of from input.
    /// This is the only difference between an echo and the player.
    /// Runs before the motor (order 50 &lt; 100), so a command recorded on tick N
    /// is applied on the echo's tick N, exactly like it was for the player.
    /// </summary>
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(CharacterMotor))]
    public class EchoController : MonoBehaviour
    {
        private readonly RecordingPlayback _playback = new RecordingPlayback();
        private CharacterMotor _motor;
        private bool _isPlaying;

        /// <summary>Raised once, on the first tick after the last recorded tick. Passes this echo.</summary>
        public event Action<EchoController> OnPlaybackFinished;

        /// <summary>True while ticks of the recording are still being replayed.</summary>
        public bool IsPlaying => _isPlaying;

        /// <summary>Tick the next physics step will replay.</summary>
        public int CurrentTick => _playback.CurrentTick;

        public CharacterMotor Motor => _motor;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        /// <summary>
        /// Shows the echo, puts its motor in the state the run started from,
        /// and replays the recording from tick 0 on the next physics step.
        /// </summary>
        public void Play(Recording recording, in MotorSnapshot startState)
        {
            // Activating first runs Awake the first time, so _motor is ready below.
            gameObject.SetActive(true);
            _motor.RestoreSnapshot(startState);
            _playback.Begin(recording);
            _isPlaying = true;
        }

        /// <summary>Stops the replay and hides the echo.</summary>
        public void Despawn()
        {
            _playback.Clear();
            _isPlaying = false;
            gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (!_isPlaying || _playback.Step(_motor))
            {
                return;
            }

            // Out of input: stand still at the final spot until the run ends (GDD 4.4).
            _isPlaying = false;
            MoveCommand.Stop.Execute(_motor);
            JumpReleaseCommand.Instance.Execute(_motor);
            OnPlaybackFinished?.Invoke(this);
        }
    }
}