using System;
using System.Collections.Generic;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// Every command of one run, in the order it was issued, plus the run's last tick.
    /// Written only by CommandRecorder; once finished it is read-only and replayed by echoes.
    /// </summary>
    public sealed class Recording
    {
        private readonly List<TimedCommand> _commands;

        /// <summary>Number of recorded commands.</summary>
        public int Count => _commands.Count;

        /// <summary>Last tick of the run. -1 until the recording is finished.</summary>
        public int LastTick { get; private set; } = -1;

        /// <summary>Length of the run in ticks (LastTick + 1).</summary>
        public int TickCount => LastTick + 1;

        /// <summary>True once the run has ended. A finished recording never changes again.</summary>
        public bool IsFinished { get; private set; }

        public TimedCommand this[int index] => _commands[index];

        /// <param name="capacity">Pre-sized so recording never allocates during play.</param>
        public Recording(int capacity)
        {
            _commands = new List<TimedCommand>(capacity);
        }

        /// <summary>Appends a command. Ticks must never go backwards.</summary>
        public void Add(int tick, ICommand command)
        {
            if (IsFinished)
            {
                throw new InvalidOperationException("Cannot add to a finished recording.");
            }

            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (tick < 0 || (Count > 0 && tick < _commands[Count - 1].Tick))
            {
                throw new ArgumentOutOfRangeException(nameof(tick), "Ticks must be >= 0 and never decrease.");
            }

            _commands.Add(new TimedCommand(tick, command));
        }

        /// <summary>
        /// Ends the recording. LastTick is never earlier than the last command,
        /// so a command issued on the final tick (e.g. stopping on death) is still replayed.
        /// </summary>
        public void Finish(int lastTick)
        {
            if (IsFinished)
            {
                return;
            }

            int lastCommandTick = Count > 0 ? _commands[Count - 1].Tick : -1;
            LastTick = Math.Max(Math.Max(lastTick, lastCommandTick), 0);
            IsFinished = true;
        }
    }
}
