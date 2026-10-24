using System;

namespace EchoGame.Gameplay.Commands
{
    /// <summary>
    /// Anything that issues commands which can be recorded (the player's controller).
    /// Lets CommandRecorder listen without depending on the Player folder.
    /// </summary>
    public interface ICommandSource
    {
        /// <summary>Raised for every command sent to the motor.</summary>
        event Action<ICommand> OnCommandIssued;
    }
}
