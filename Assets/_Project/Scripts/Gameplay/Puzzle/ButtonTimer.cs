using System;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Countdown rule of the timed button, in ticks. Plain C# (no MonoBehaviour) so it can be tested in EditMode.
    /// - A press is the first tick something touches the button while it is not counting down.
    /// - A press keeps the button on for exactly DurationTicks ticks. Touching again does not extend it,
    ///   so the window is fixed and the player has to time the puzzle.
    /// - After the window ends, the button only presses again once nothing touches it and something arrives,
    ///   so an echo parked on it at the end of its recording cannot keep it on forever.
    /// </summary>
    public sealed class ButtonTimer
    {
        private bool _wasTouched;

        /// <summary>How many ticks one press stays on.</summary>
        public int DurationTicks { get; }

        /// <summary>Ticks of the current window still to come, including this one. 0 when off.</summary>
        public int TicksLeft { get; private set; }

        /// <summary>True while a window is running.</summary>
        public bool IsActive => TicksLeft > 0;

        /// <summary>Part of the window still left, from 1 (just pressed) to 0 (off). For the timer bar.</summary>
        public float Remaining01 => (float)TicksLeft / DurationTicks;

        public ButtonTimer(int durationTicks)
        {
            if (durationTicks < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(durationTicks), "A press must last at least one tick.");
            }

            DurationTicks = durationTicks;
        }

        /// <summary>Advances one tick. Call exactly once per physics step. Returns IsActive.</summary>
        /// <param name="isTouched">True if Wren or an echo overlaps the button this tick.</param>
        public bool Tick(bool isTouched)
        {
            if (TicksLeft > 0)
            {
                TicksLeft--;
            }

            // Checked after the countdown, so a new arrival on the last tick is not lost.
            if (TicksLeft == 0 && isTouched && !_wasTouched)
            {
                TicksLeft = DurationTicks;
            }

            _wasTouched = isTouched;
            return IsActive;
        }

        /// <summary>Back to off and untouched, e.g. at the start of a run.</summary>
        public void Reset()
        {
            TicksLeft = 0;
            _wasTouched = false;
        }
    }
}
