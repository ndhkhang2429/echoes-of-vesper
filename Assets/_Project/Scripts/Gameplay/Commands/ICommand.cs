using EchoGame.Gameplay.Actors;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// One recordable action. Commands must be immutable so the same instance
    /// can be stored in a recording and replayed any number of times.
    /// </summary>
    public interface ICommand
    {
        /// <summary>Applies this action to the target.</summary>
        void Execute(IControllable target);
    }
}