namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Anything that can be driven by commands: the player's motor and every echo's motor.
    /// </summary>
    public interface IControllable
    {
        /// <summary>Sets the held horizontal input. Value in [-1, 1].</summary>
        void SetMoveInput(float x);

        /// <summary>Called on the tick the jump button goes down.</summary>
        void PressJump();

        /// <summary>Called on the tick the jump button goes up (ends a variable-height jump).</summary>
        void ReleaseJump();

        /// <summary>Called on the tick the interact button is pressed.</summary>
        void Interact();
    }
}