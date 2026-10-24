using UnityEngine;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// Records every command from the ICommandSource on the same GameObject into a Recording, by tick.
    /// Runs after the motor (order 1000) and advances the tick at the end of each physics step, so:
    /// - commands issued in a step's FixedUpdate get that step's tick;
    /// - commands issued from collision callbacks (e.g. death) get the next tick,
    ///   which is exactly when the motor first acts on them.
    /// EchoController (task 1.7) must replay with the same rule to stay in sync.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class CommandRecorder : MonoBehaviour
    {
        private ICommandSource _source;
        private Recording _current;
        private int _currentTick;

        public bool IsRecording => _current != null;

        /// <summary>Tick that newly issued commands are stamped with. 0 when not recording.</summary>
        public int CurrentTick => IsRecording ? _currentTick : 0;

        /// <summary>Commands recorded so far in the current run. For the debug overlay.</summary>
        public int CommandCount => IsRecording ? _current.Count : 0;

        private void Awake()
        {
            _source = GetComponent<ICommandSource>();
            if (_source == null)
            {
                Debug.LogError($"{nameof(CommandRecorder)} needs a component that implements {nameof(ICommandSource)} on the same GameObject.", this);
            }
        }

        private void OnEnable()
        {
            if (_source != null)
            {
                _source.OnCommandIssued += HandleCommandIssued;
            }
        }

        private void OnDisable()
        {
            if (_source != null)
            {
                _source.OnCommandIssued -= HandleCommandIssued;
            }
        }

        private void FixedUpdate()
        {
            if (IsRecording)
            {
                _currentTick++;
            }
        }

        /// <summary>
        /// Starts a new recording. Allocates once here (not during play),
        /// sized for the longest possible run. Any unfinished recording is dropped.
        /// </summary>
        /// <param name="maxRunDuration">Longest run in seconds (LevelDataSO.maxRunDuration from task 1.9).</param>
        public void BeginRecording(float maxRunDuration)
        {
            int maxTicks = Mathf.CeilToInt(maxRunDuration / Time.fixedDeltaTime);
            _current = new Recording(maxTicks);
            _currentTick = 0;
        }

        /// <summary>Stops recording and returns the finished run, or null if nothing was being recorded.</summary>
        public Recording EndRecording()
        {
            if (!IsRecording)
            {
                return null;
            }

            Recording finished = _current;
            // _currentTick is the step that has not run yet; the last completed step is one before it.
            finished.Finish(_currentTick - 1);
            _current = null;
            _currentTick = 0;
            return finished;
        }

        private void HandleCommandIssued(ICommand command)
        {
            if (IsRecording)
            {
                _current.Add(_currentTick, command);
            }
        }
    }
}
