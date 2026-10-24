using System;
using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// Replays a finished Recording one tick at a time. Plain C# (no MonoBehaviour)
    /// so the tick rule can be tested in EditMode.
    /// Same convention as CommandRecorder: Step() runs every command stamped with the
    /// current tick, in recorded order, then advances. Call it once per physics step,
    /// before the target motor's FixedUpdate.
    /// </summary>
    public sealed class RecordingPlayback
    {
        private Recording _recording;
        private int _nextIndex;
        private int _currentTick;

        /// <summary>Tick the next Step() will play. 0 when nothing is loaded.</summary>
        public int CurrentTick => _currentTick;

        /// <summary>True when nothing is loaded or every tick has been played.</summary>
        public bool IsFinished => _recording == null || _currentTick > _recording.LastTick;

        /// <summary>Loads a recording and rewinds to tick 0.</summary>
        public void Begin(Recording recording)
        {
            if (recording == null)
            {
                throw new ArgumentNullException(nameof(recording));
            }

            if (!recording.IsFinished)
            {
                throw new InvalidOperationException("Only finished recordings can be played.");
            }

            _recording = recording;
            _nextIndex = 0;
            _currentTick = 0;
        }

        /// <summary>Unloads the recording.</summary>
        public void Clear()
        {
            _recording = null;
            _nextIndex = 0;
            _currentTick = 0;
        }

        /// <summary>
        /// Plays one tick on the target. Returns false (and does nothing)
        /// once every tick up to the recording's LastTick has been played.
        /// </summary>
        public bool Step(IControllable target)
        {
            if (IsFinished)
            {
                return false;
            }

            // <= instead of == so a command can never be skipped, even if ticks were malformed.
            while (_nextIndex < _recording.Count && _recording[_nextIndex].Tick <= _currentTick)
            {
                _recording[_nextIndex].Command.Execute(target);
                _nextIndex++;
            }

            _currentTick++;
            return true;
        }
    }
}
