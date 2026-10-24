namespace EchoGame.Gameplay.Level
{
    /// <summary>Identifies the level's current state, for listeners such as the HUD or the debug overlay.</summary>
    public enum LevelStateId
    {
        Loading,
        Ready,
        Running,
        EndingRun,
        Resetting,
        Completed
    }
}
