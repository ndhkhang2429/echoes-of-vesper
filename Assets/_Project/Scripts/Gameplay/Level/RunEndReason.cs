namespace EchoGame.Gameplay.Level
{
    /// <summary>Why a run ended (GDD 4.1, 4.3).</summary>
    public enum RunEndReason
    {
        PlayerDied,
        EndRunPressed,
        TimeUp,
        /// <summary>Q: the newest echo is removed and this run is thrown away.</summary>
        DeleteEchoPressed,
        /// <summary>R: every echo is removed and the level starts over from run 1.</summary>
        RestartPressed,
        /// <summary>Wren reached the exit gate. The level is finished; the run never becomes an echo.</summary>
        LevelCompleted,
        /// <summary>Dev tool (desync test): this run is thrown away and the echoes stay as they are.</summary>
        DebugReplay
    }

    public static class RunEndReasonExtensions
    {
        /// <summary>True if the finished run becomes a new echo.</summary>
        public static bool CreatesEcho(this RunEndReason reason)
        {
            return reason == RunEndReason.PlayerDied
                || reason == RunEndReason.EndRunPressed
                || reason == RunEndReason.TimeUp;
        }
    }
}