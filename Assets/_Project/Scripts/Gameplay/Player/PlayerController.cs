using System;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Player
{
    /// <summary>
    /// Turns player input into commands and runs them on the CharacterMotor.
    /// Input events are only buffered; commands are issued in FixedUpdate,
    /// so every command belongs to exactly one tick (needed for recording and echoes).
    /// A command is issued only when input changes, which keeps recordings small.
    /// Resettable: every run starts from the spot and state Wren had when the level loaded.
    /// Dies when the HazardSensor on the same GameObject (optional) touches a hazard.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class PlayerController : MonoBehaviour, ICommandSource, IResettable
    {
        // Below this horizontal speed the player counts as standing still.
        private const float RunSpeedThreshold = 0.1f;
        // Above this vertical speed the player counts as rising.
        private const float RiseSpeedThreshold = 0.01f;
        // Walking into the exit gate (task 4.1c): close enough to its centre, in tiles.
        private const float ExitArriveDistance = 0.1f;

        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;

        [Header("Broadcasting on")]
        [Tooltip("Raised once when the player dies. Optional in test scenes.")]
        [SerializeField] private VoidEventChannelSO _playerDied;

        private CharacterMotor _motor;
        private HazardSensor _hazardSensor;
        private CharacterAnimator _characterAnimator;
        private PlayerState _currentState;
        private MoveCommand _lastMove;
        private MotorSnapshot _spawnState;

        // Input that arrived since the last tick.
        private bool _isJumpReleasePending;
        private bool _isJumpPressPending;
        private bool _isJumpReleaseAfterPressPending;
        private bool _isInteractPending;

        // Walk into the exit gate after the level is completed (task 4.1c). Never recorded: the run has ended.
        private bool _isWalkingToExit;
        private float _exitTargetX;
        private float _exitDirection;

        /// <summary>Raised for every command sent to the motor. CommandRecorder listens to this.</summary>
        public event Action<ICommand> OnCommandIssued;

        /// <summary>Raised when the state changes. Animation and audio can listen to this.</summary>
        public event Action<PlayerStateId> OnStateChanged;

        public PlayerStateId CurrentStateId => _currentState.Id;
        public bool IsDead => _currentState == DeadState;
        public bool IsFinished => _currentState == FinishedState;

        /// <summary>True once Wren, finished, has walked to the exit gate's centre (WalkToExit).</summary>
        public bool IsAtExit { get; private set; }
        public CharacterMotor Motor => _motor;

        internal PlayerState IdleState { get; private set; }
        internal PlayerState RunState { get; private set; }
        internal PlayerState JumpState { get; private set; }
        internal PlayerState FallState { get; private set; }
        internal PlayerState DeadState { get; private set; }
        internal PlayerState FinishedState { get; private set; }

        internal bool IsGrounded => _motor.IsGrounded;
        internal bool IsRising => _motor.Velocity.y > RiseSpeedThreshold;
        internal bool IsMovingHorizontally => Mathf.Abs(_motor.Velocity.x) > RunSpeedThreshold;

        /// <summary>Idle or Run, whichever fits the current speed. Used when landing.</summary>
        internal PlayerState GroundedState => IsMovingHorizontally ? RunState : IdleState;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            TryGetComponent(out _hazardSensor);
            TryGetComponent(out _characterAnimator);

            IdleState = new PlayerIdleState(this);
            RunState = new PlayerRunState(this);
            JumpState = new PlayerJumpState(this);
            FallState = new PlayerFallState(this);
            DeadState = new PlayerDeadState(this);
            FinishedState = new PlayerFinishedState(this);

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
            if (_hazardSensor != null)
            {
                _hazardSensor.OnHazardTouched += Kill;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnJumpPressed -= HandleJumpPressed;
            _inputReader.OnJumpReleased -= HandleJumpReleased;
            _inputReader.OnInteractPressed -= HandleInteractPressed;
            if (_hazardSensor != null)
            {
                _hazardSensor.OnHazardTouched -= Kill;
            }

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

        /// <summary>Kills the player, e.g. when touching a hazard. Does nothing if already dead or finished.</summary>
        public void Kill()
        {
            if (IsDead || IsFinished)
            {
                return;
            }

            ChangeState(DeadState);
            if (_playerDied != null)
            {
                _playerDied.Raise();
            }
        }

        /// <summary>Wren reached the exit: stop and ignore input until the level restarts.</summary>
        public void Finish()
        {
            if (IsDead || IsFinished)
            {
                return;
            }

            ChangeState(FinishedState);
        }

        /// <summary>
        /// After the level is completed: walks Wren to <paramref name="targetX"/> (the exit gate's centre) through
        /// the motor, then stops and sets IsAtExit. The recording has already ended, so nothing here is recorded
        /// and echoes are not affected. Does nothing unless Wren is finished.
        /// </summary>
        public void WalkToExit(float targetX)
        {
            if (!IsFinished)
            {
                return;
            }

            _exitTargetX = targetX;
            float offset = targetX - _motor.Position.x;
            _exitDirection = Mathf.Abs(offset) <= ExitArriveDistance ? 0f : Mathf.Sign(offset);
            _isWalkingToExit = _exitDirection != 0f;
            IsAtExit = !_isWalkingToExit;
        }

        /// <inheritdoc />
        public void CaptureState()
        {
            _spawnState = _motor.CaptureSnapshot();
        }

        /// <summary>
        /// Puts Wren back at the spawn, alive and idle. Not a command and not recorded:
        /// echoes start from the same state through their own MotorSnapshot.
        /// </summary>
        public void RestoreState()
        {
            _motor.RestoreSnapshot(_spawnState);
            // Match the motor's restored input, so a key still held is re-issued on tick 0.
            _lastMove = MoveCommand.FromAxis(_spawnState.MoveInput);
            ClearPendingInput();
            _isWalkingToExit = false;
            IsAtExit = false;

            if (_currentState != IdleState)
            {
                ChangeState(IdleState);
            }
        }

        /// <summary>Stops all movement through commands, so the stop is recorded too.</summary>
        internal void StopMotor()
        {
            Issue(MoveCommand.Stop);
            _lastMove = MoveCommand.Stop;
            Issue(JumpReleaseCommand.Instance);
        }

        /// <summary>
        /// Called every tick by the Finished state: keeps walking towards the exit gate's centre, and stops once there
        /// (or once past it, so Wren never turns back and forth).
        /// </summary>
        internal void TickExitWalk()
        {
            if (!_isWalkingToExit)
            {
                return;
            }

            float remaining = (_exitTargetX - _motor.Position.x) * _exitDirection;
            MoveCommand move = remaining > ExitArriveDistance ? MoveCommand.FromAxis(_exitDirection) : MoveCommand.Stop;
            if (move != _lastMove)
            {
                _lastMove = move;
                Issue(move);
            }

            if (move == MoveCommand.Stop)
            {
                _isWalkingToExit = false;
                IsAtExit = true;
            }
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
            if (_characterAnimator != null)
            {
                _characterAnimator.SetHurt(_currentState == DeadState);
            }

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