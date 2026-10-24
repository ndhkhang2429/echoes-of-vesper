using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>Jump button went down. Stateless, so one shared instance is enough.</summary>
    public sealed class JumpPressCommand : ICommand
    {
        public static readonly JumpPressCommand Instance = new JumpPressCommand();

        private JumpPressCommand() { }

        public void Execute(IControllable target)
        {
            target.PressJump();
        }
    }
}