using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Flips every time any source turns on; a source turning off changes nothing.
    /// Starts off at level load.
    /// </summary>
    [CreateAssetMenu(fileName = "Logic_Toggle", menuName = "EchoGame/Puzzle/Logic TOGGLE")]
    public class ToggleActivationLogicSO : ActivationLogicSO
    {
        /// <inheritdoc />
        public override bool Evaluate(int activeCount, int sourceCount, bool turnedOn, bool wasActive)
        {
            return turnedOn ? !wasActive : wasActive;
        }
    }
}
