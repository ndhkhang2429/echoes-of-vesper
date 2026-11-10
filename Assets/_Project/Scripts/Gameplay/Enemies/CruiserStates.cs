namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Shared base: both cruiser states fly the lane and follow the beat; they only differ in what the visuals show.
    /// Every tick: fly one step; count one beat tick; on a beat, drop if someone is below; otherwise Charge during
    /// the warning while someone is below, Patrol the rest of the time. Targets are only looked for on a beat or
    /// during the warning, so most ticks cost no raycast.
    /// </summary>
    public abstract class CruiserState : EnemyState
    {
        protected CruiserState(CruiserBrain brain)
        {
            Brain = brain;
        }

        protected CruiserBrain Brain { get; }

        public override EnemyState Tick()
        {
            Brain.Fly();
            if (Brain.Rhythm.Advance())
            {
                if (Brain.HasTargetBelow())
                {
                    Brain.Drop();
                }

                return Brain.PatrolState;
            }

            return Brain.Rhythm.IsWarning && Brain.HasTargetBelow() ? Brain.ChargeState : Brain.PatrolState;
        }
    }

    /// <summary>Flies the lane, nobody below (or no beat near).</summary>
    public sealed class CruiserPatrolState : CruiserState
    {
        public CruiserPatrolState(CruiserBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Patrol;
    }

    /// <summary>The warning before a drop, while someone is below: blinks red, hums. Keeps flying.</summary>
    public sealed class CruiserChargeState : CruiserState
    {
        public CruiserChargeState(CruiserBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Charge;
    }
}
