namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Shared base: both turret states follow the same rhythm and only differ in what the visuals show.
    /// Every tick: count one tick; fire on a shot tick; otherwise Charge during the warning, Idle the rest of the time.
    /// </summary>
    public abstract class TurretState : EnemyState
    {
        protected TurretState(TurretBrain brain)
        {
            Brain = brain;
        }

        protected TurretBrain Brain { get; }

        public override EnemyState Tick()
        {
            if (Brain.Rhythm.Advance())
            {
                Brain.Fire();
                return Brain.IdleState;
            }

            return Brain.Rhythm.IsWarning ? Brain.ChargeState : Brain.IdleState;
        }
    }

    /// <summary>Waits for the next beat.</summary>
    public sealed class TurretIdleState : TurretState
    {
        public TurretIdleState(TurretBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Idle;
    }

    /// <summary>The warning before a shot: blinks red, hums.</summary>
    public sealed class TurretChargeState : TurretState
    {
        public TurretChargeState(TurretBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Charge;
    }
}
