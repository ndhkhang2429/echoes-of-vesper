namespace EchoGame.Gameplay.Player
{
    /// <summary>Identifies the player's current state, for listeners such as animation or audio.</summary>
    public enum PlayerStateId
    {
        Idle,
        Run,
        Jump,
        Fall,
        Dead,
        Finished
    }
}
