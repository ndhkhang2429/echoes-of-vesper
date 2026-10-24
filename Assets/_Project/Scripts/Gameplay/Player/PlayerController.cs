using System;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Input;
using UnityEngine;

namespace EchoGame.Gameplay.Player
{
    /// <summary>
    /// Turns player input into commands and runs them on the CharacterMotor.
    /// Input events are only buffered; commands are issued in FixedUpdate,
    /// so every command belongs to exactly one tick (needed for recording and echoes).
    /// A command is issued only when input changes, which keeps recordings small.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class PlayerController : MonoBehaviour, ICommandSource
    {
        // Below this horizontal speed the player counts as standing still.
        private const float RunSpeedThreshold = 0.1f;
        // Above this vertical speed the player counts as rising.
        private const float RiseSpeedThreshold = 0.01f;

        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;

        [Header("Broadcasting on")]
        [Tooltip("Raised once when the player dies. Optional in test scenes.")]
        [SerializeField] private VoidEventChannelSO _playerDied;

        private CharacterMotor _motor;
        private PlayerState _currentState;
        private MoveCommand _lastMove;

        // Input that arrived since the last tick.
        private bool _isJumpReleasePending;
        private bool _isJumpPressPending;
        private bool _isJumpReleaseAfterPressPending;
        private bool _isInteractPending;

        /// <summary>Raised for every command sent to the motor. CommandRecorder listens to this.</summary>
        public event Action<ICommand> OnCommandIssued;

        /// <summary>Raised when the state changes. Animation and audio can listen to this.</summary>
        public event Action<PlayerStateId> OnStateChanged;

        public PlayerStateId CurrentStateId => _currentState.Id;
        public bool IsDead => _currentState == DeadState;

        internal PlayerState IdleState { get; private set; }
        internal PlayerState RunState { get; private set; }
        internal PlayerState JumpState { get; private set; }
        internal PlayerState FallState { get; private set; }
        internal PlayerState DeadState { get; private set; }

        internal bool IsGrounded => _motor.IsGrounded;
        internal bool IsRising => _motor.Velocity.y > RiseSpeedThreshold;
        internal bool IsMovingHorizontally => Mathf.Abs(_motor.Velocity.x) > RunSpeedThreshold;

        /// <summary>Idle or Run, whichever fits the current speed. Used when landing.</summary>
        internal PlayerState GroundedState => IsMovingHorizontally ? RunState : IdleState;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();

            IdleState = new PlayerIdleState(this);
            RunState = new PlayerRunState(this);
            JumpState = new PlayerJumpState(this);
            FallState = new PlayerFallState(this);
            DeadState = new PlayerDeadState(this);

            _currentState = IdleState;
            // The motor starts with no move input, which matches Stop.
            _lastMove = MoveCommand.Stop;
        }

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnJumpPressed += HandleJumpPressed;
            _inputReader.OnJumpReleased += HandleJumpReleased;
            _inputReader.OnInteractPressed += HandleInteractPressed;
        }

        private void OnDisable()
        {
            _inputReader.OnJumpPressed -= HandleJumpPressed;
            _inputReader.OnJumpReleased -= HandleJumpReleased;
            _inputReader.OnInteractPressed -= HandleInteractPressed;
            ClearPendingInput();
        }

        private void FixedUpdate()
        {
            if (_currentState.AcceptsInput)
            {
                IssueInputCommands();
            }
            else
            {
                ClearPendingInput();
            }

            PlayerState next = _currentState.CheckTransitions();
            if (next != _currentState)
            {
                ChangeState(next);
            }
        }

        /// <summary>Kills the player, e.g. when touching a hazard. Does nothing if already dead.</summary>
        public void Kill()
        {
            if (IsDead)
            {
                return;
            }

            ChangeState(DeadState);
            if (_playerDied != null)
            {
                _playerDied.Raise();
            }
        }

        /// <summary>Stops all movement through commands, so the stop is recorded too.</summary>
        internal void StopMotor()
        {
            Issue(MoveCommand.Stop);
            _lastMove = MoveCommand.Stop;
            Issue(JumpReleaseCommand.Instance);
        }

        private void IssueInputCommands()
        {
            MoveCommand move = MoveCommand.FromAxis(_inputReader.MoveValue);
            if (move != _lastMove)
            {
                _lastMove = move;
                Issue(move);
            }

            // Keep the real order when a press and a release both land between two ticks.
            if (_isJumpReleasePending)
            {
                Issue(JumpReleaseCommand.Instance);
            }

            if (_isJumpPressPending)
            {
                Issue(JumpPressCommand.Instance);
            }

            if (_isJumpReleaseAfterPressPending)
            {
                Issue(JumpReleaseCommand.Instance);
            }

            if (_isInteractPending)
            {
                Issue(InteractCommand.Instance);
            }

            ClearPendingInput();
        }

        private void Issue(ICommand command)
        {
            command.Execute(_motor);
            OnCommandIssued?.Invoke(command);
        }

        private void ChangeState(PlayerState next)
        {
            _currentState.Exit();
            _currentState = next;
            _currentState.Enter();
            OnStateChanged?.Invoke(_currentState.Id);
        }

        private void ClearPendingInput()
        {
            _isJumpReleasePending = false;
            _isJumpPressPending = false;
            _isJumpReleaseAfterPressPending = false;
            _isInteractPending = false;
        }

        private void HandleJumpPressed()
        {
            _isJumpPressPending = true;
        }

        private void HandleJumpReleased()
        {
            if (_isJumpPressPending)
            {
                _isJumpReleaseAfterPressPending = true;
            }
            else
            {
                _isJumpReleasePending = true;
            }
        }

        private void HandleInteractPressed()
        {
            _isInteractPending = true;
        }
    }
}
