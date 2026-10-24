using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>Interact button was pressed. Stateless, so one shared instance is enough.</summary>
    public sealed class InteractCommand : ICommand
    {
        public static readonly InteractCommand Instance = new InteractCommand();

        private InteractCommand() { }

        public void Execute(IControllable target)
        {
            target.Interact();
        }
    }
}