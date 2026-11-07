namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// One state of an enemy's state machine (State pattern, like PlayerState and LevelState).
    /// Tick runs once per physics step and returns the state for the next step (itself to stay).
    /// States only use ticks, never Time.time, so a replayed run meets the same enemy moves.
    /// </summary>
    public abstract class EnemyState
    {
        /// <summary>The id shown to visuals, audio and debug tools.</summary>
        public abstract EnemyStateId Id { get; }

        /// <summary>Called when the brain switches to this state (also on every reset for the first state).</summary>
        public virtual void Enter()
        {
        }

        /// <summary>One tick of behaviour. Returns the next state, or this to stay.</summary>
        public abstract EnemyState Tick();

        /// <summary>Called when the brain leaves this state.</summary>
        public virtual void Exit()
        {
        }
    }
}
