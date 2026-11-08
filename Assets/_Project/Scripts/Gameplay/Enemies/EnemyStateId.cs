namespace EchoGame.Gameplay.Enemies
{
    /// <summary>Identifies an enemy's current state, for visuals, audio and debug tools.</summary>
    public enum EnemyStateId
    {
        Patrol,
        Windup,
        Dive,
        Recover,
        Return,
        Aim,
        Cooldown,
        Destroyed,

        // Added in task 3.3 (kept after Destroyed so earlier values do not move).
        Idle,
        Charge,
        Burst
    }
}
