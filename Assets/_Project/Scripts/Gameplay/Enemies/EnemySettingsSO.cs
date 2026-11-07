using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>Settings every enemy type shares. Each type adds its own (DroneSettingsSO, CopSettingsSO).</summary>
    public abstract class EnemySettingsSO : ScriptableObject
    {
        [Header("Layers")]
        [Tooltip("What the enemy hunts and hits: Player and Echo.")]
        [SerializeField] private LayerMask _targetLayers;
        [Tooltip("What blocks its sight and what it crashes into: Ground.")]
        [SerializeField] private LayerMask _sightBlockers;

        public LayerMask TargetLayers => _targetLayers;
        public LayerMask SightBlockers => _sightBlockers;
    }
}
