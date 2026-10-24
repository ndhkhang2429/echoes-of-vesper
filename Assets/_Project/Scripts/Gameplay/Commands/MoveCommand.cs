using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// Sets the held horizontal direction. Only three cached instances exist,
    /// so creating move commands never allocates during gameplay.
    /// </summary>
    public sealed class MoveCommand : ICommand
    {
        private const float DeadZone = 0.5f;

        public static readonly MoveCommand Left = new MoveCommand(-1f);
        public static readonly MoveCommand Stop = new MoveCommand(0f);
        public static readonly MoveCommand Right = new MoveCommand(1f);

        public float Direction { get; }

        private MoveCommand(float direction)
        {
            Direction = direction;
        }

        /// <summary>Snaps a raw axis value to Left, Stop or Right.</summary>
        public static MoveCommand FromAxis(float axis)
        {
            if (axis <= -DeadZone)
            {
                return Left;
            }

            return axis >= DeadZone ? Right : Stop;
        }

        public void Execute(IControllable target)
        {
            target.SetMoveInput(Direction);
        }
    }
}