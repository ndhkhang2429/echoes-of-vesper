using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Tuning for the patrol drone (GDD 7): flies its route, spots the nearest target in range,
    /// blinks for a moment, then dives in a straight line at where the target was.
    /// One asset (Data/Settings/Enemy_Drone) shared by every drone.
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_Drone", menuName = "EchoGame/Enemies/Drone Settings")]
    public class DroneSettingsSO : EnemySettingsSO
    {
        [Header("Patrol")]
        [Tooltip("Units per second along the route. Wren runs at 7.")]
        [SerializeField, Min(0.1f)] private float _patrolSpeed = 2.5f;
        [Tooltip("Spots a target this close (units) when no wall is in between.")]
        [SerializeField, Min(0.5f)] private float _sightRadius = 6f;

        [Header("Attack")]
        [Tooltip("Seconds it hovers and blinks before diving: the player's warning.")]
        [SerializeField, Min(0f)] private float _windupSeconds = 0.5f;
        [Tooltip("Dive speed, units per second.")]
        [SerializeField, Min(0.1f)] private float _diveSpeed = 9f;
        [Tooltip("How far the dive goes past the point it aimed at, in units.")]
        [SerializeField, Min(0f)] private float _diveOvershoot = 1.5f;
        [Tooltip("Explodes when it touches Wren or an echo (the target dies or vanishes). Off: flies on through.")]
        [SerializeField] private bool _explodesOnContact = true;

        [Header("After a miss")]
        [Tooltip("Seconds it hovers after a missed dive.")]
        [SerializeField, Min(0f)] private float _recoverSeconds = 0.5f;
        [Tooltip("Speed back to where the dive started, units per second. It does not look for targets meanwhile.")]
        [SerializeField, Min(0.1f)] private float _returnSpeed = 3f;

        public float PatrolSpeed => _patrolSpeed;
        public float SightRadius => _sightRadius;
        public float WindupSeconds => _windupSeconds;
        public float DiveSpeed => _diveSpeed;
        public float DiveOvershoot => _diveOvershoot;
        public bool ExplodesOnContact => _explodesOnContact;
        public float RecoverSeconds => _recoverSeconds;
        public float ReturnSpeed => _returnSpeed;
    }
}
