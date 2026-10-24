namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Anything in a level that must look the same at the start of every run
    /// (the player, doors, plates, moving platforms...).
    /// Memento: each object stores and restores its own state, so LevelManager
    /// never needs to know what is inside.
    /// </summary>
    public interface IResettable
    {
        /// <summary>Called once when the level loads. Store the starting state here.</summary>
        void CaptureState();

        /// <summary>
        /// Called at the start of every new run, between two physics steps.
        /// Put the object back into the state stored by CaptureState.
        /// </summary>
        void RestoreState();
    }
}
