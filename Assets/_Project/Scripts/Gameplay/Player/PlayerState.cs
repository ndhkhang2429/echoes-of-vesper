namespace EchoGame.Gameplay.Player
{
    /// <summary>
    /// Base class for one player state. Each state decides its own transitions,
    /// so PlayerController never needs a large if-else block.
    /// States are created once in Awake and reused, so switching never allocates.
    /// </summary>
    public abstract class PlayerState
    {
        protected readonly PlayerController Controller;

        protected PlayerState(PlayerController controller)
        {
            Controller = controller;
        }

        public abstract PlayerStateId Id { get; }

        /// <summary>False when input must be ignored (e.g. while dead).</summary>
        public virtual bool AcceptsInput => true;

        public virtual void Enter() { }

        public virtual void Exit() { }

        /// <summary>Called once per tick. Returns the next state, or itself to stay.</summary>
        public abstract PlayerState CheckTransitions();
    }
}
