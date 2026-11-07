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
        Destroyed
    }
}
