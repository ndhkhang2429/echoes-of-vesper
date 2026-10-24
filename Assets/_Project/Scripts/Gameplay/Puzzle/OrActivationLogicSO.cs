using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>On while at least one source is on.</summary>
    [CreateAssetMenu(fileName = "Logic_Or", menuName = "EchoGame/Puzzle/Logic OR")]
    public class OrActivationLogicSO : ActivationLogicSO
    {
        /// <inheritdoc />
        public override bool Evaluate(int activeCount, int sourceCount, bool turnedOn, bool wasActive)
        {
            return activeCount > 0;
        }
    }
}
