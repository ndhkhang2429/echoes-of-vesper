using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>On only while every source is on.</summary>
    [CreateAssetMenu(fileName = "Logic_And", menuName = "EchoGame/Puzzle/Logic AND")]
    public class AndActivationLogicSO : ActivationLogicSO
    {
        /// <inheritdoc />
        public override bool Evaluate(int activeCount, int sourceCount, bool turnedOn, bool wasActive)
        {
            return sourceCount > 0 && activeCount == sourceCount;
        }
    }
}
