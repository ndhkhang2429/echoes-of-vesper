using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Decides whether an enemy can attack a target it might pick (line of sight, same floor...).
    /// The enemy brain implements it, so TargetSelector stays a plain, testable class.
    /// </summary>
    public interface ITargetFilter
    {
        /// <summary>True if the enemy looking from <paramref name="eye"/> can attack <paramref name="target"/>.</summary>
        bool CanTarget(Vector2 eye, Vector2 target);
    }
}
