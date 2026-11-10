using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Tuning shared by every Patrol Cruiser (GDD 7, task 3.3b): how it flies its lane, what counts as "below it",
    /// how long it warns and how its bombs fall. The lane and the rhythm are set per cruiser in the scene.
    /// One asset (Data/Settings/Enemy_Cruiser).
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_Cruiser", menuName = "EchoGame/Enemies/Cruiser Settings")]
    public class CruiserSettingsSO : EnemySettingsSO
    {
        [Header("Flight")]
        [Tooltip("Flying speed along the lane, units per second. Wren runs at 7.")]
        [SerializeField, Min(0f)] private float _flySpeed = 3f;
        [Tooltip("Seconds it hovers at each end of the lane before flying back.")]
        [SerializeField, Min(0f)] private float _turnPauseSeconds = 0.5f;

        [Header("Dropping")]
        [Tooltip("A target counts as below when its X is within this many units of the drop hatch.")]
        [SerializeField, Min(0.1f)] private float _dropHalfWidth = 1f;
        [Tooltip("How far down it looks, and how far a bomb falls before it disappears, in units.")]
        [SerializeField, Min(0.5f)] private float _dropRange = 12f;
        [Tooltip("Seconds it blinks red (and hums) before a drop, only while a target is below: the player's warning.")]
        [SerializeField, Min(0f)] private float _warnSeconds = 0.4f;
        [Tooltip("Falling speed of a bomb, units per second.")]
        [SerializeField, Min(0.1f)] private float _bombSpeed = 8f;
        [Tooltip("Bombs made when the level loads. Needs about Range ÷ (Speed × Period) + 1; a drop with none free is skipped.")]
        [SerializeField, Range(1, 8)] private int _poolSize = 3;

        public float FlySpeed => _flySpeed;
        public float TurnPauseSeconds => _turnPauseSeconds;
        public float DropHalfWidth => _dropHalfWidth;
        public float DropRange => _dropRange;
        public float WarnSeconds => _warnSeconds;
        public float BombSpeed => _bombSpeed;
        public int PoolSize => _poolSize;
    }
}
