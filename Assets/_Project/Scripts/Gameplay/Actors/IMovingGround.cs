using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Ground that moves, e.g. the platform on an echo's head.
    /// A CharacterMotor standing on it moves along with it.
    /// </summary>
    public interface IMovingGround
    {
        /// <summary>Velocity the ground moved with in the last physics step.</summary>
        Vector2 Velocity { get; }
    }
}
