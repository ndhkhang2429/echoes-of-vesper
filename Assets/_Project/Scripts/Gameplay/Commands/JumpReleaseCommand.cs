using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>Jump button went up. Stateless, so one shared instance is enough.</summary>
    public sealed class JumpReleaseCommand : ICommand
    {
        public static readonly JumpReleaseCommand Instance = new JumpReleaseCommand();

        private JumpReleaseCommand() { }

        public void Execute(IControllable target)
        {
            target.ReleaseJump();
        }
    }
}