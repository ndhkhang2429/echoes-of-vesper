namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// A command paired with the tick it takes effect on.
    /// Tick N means: applied before the motor's FixedUpdate of the N-th physics step of the run (0-based).
    /// </summary>
    public readonly struct TimedCommand
    {
        public readonly int Tick;
        public readonly ICommand Command;

        public TimedCommand(int tick, ICommand command)
        {
            Tick = tick;
            Command = command;
        }
    }
}
