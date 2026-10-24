namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Base class for one level state. Each state decides its own transitions,
    /// so LevelManager never needs a large if-else block.
    /// States are created once in Awake and reused, so switching never allocates.
    /// </summary>
    public abstract class LevelState
    {
        protected readonly LevelManager Manager;

        protected LevelState(LevelManager manager)
        {
            Manager = manager;
        }

        public abstract LevelStateId Id { get; }

        public virtual void Enter() { }

        public virtual void Exit() { }

        /// <summary>
        /// Called at the very start of each physics step, before any other gameplay script.
        /// Returns the next state, or itself to stay.
        /// </summary>
        public virtual LevelState FixedTick()
        {
            return this;
        }
    }
}
