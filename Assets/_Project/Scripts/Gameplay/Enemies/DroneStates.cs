using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>Shared base: every drone state works on its DroneBrain.</summary>
    public abstract class DroneState : EnemyState
    {
        protected DroneState(DroneBrain brain)
        {
            Brain = brain;
        }

        protected DroneBrain Brain { get; }
    }

    /// <summary>Flies the route; looks for the nearest target in sight every tick.</summary>
    public sealed class DronePatrolState : DroneState
    {
        public DronePatrolState(DroneBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Patrol;

        public override EnemyState Tick()
        {
            if (Brain.TryFindTarget(Brain.Settings.SightRadius, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                return Brain.WindupState;
            }

            if (Brain.MoveTowards(Brain.CurrentPatrolPoint, EnemyBrain.PerTick(Brain.Settings.PatrolSpeed)))
            {
                Brain.AdvancePatrolPoint();
            }

            return this;
        }
    }

    /// <summary>Hovers and blinks (the warning), tracking the target, then aims the dive.</summary>
    public sealed class DroneWindupState : DroneState
    {
        private int _ticksLeft;

        public DroneWindupState(DroneBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Windup;

        public override void Enter()
        {
            _ticksLeft = EnemyBrain.ToTicks(Brain.Settings.WindupSeconds);
            Brain.ReturnPoint = Brain.Position;
            Brain.FaceTowards(Brain.LastSeenTarget.x);
        }

        public override EnemyState Tick()
        {
            // Keeps following the nearest visible target; if it hides, the dive goes where it was last seen.
            if (Brain.TryFindTarget(Brain.Settings.SightRadius, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                Brain.FaceTowards(target.x);
            }

            if (--_ticksLeft > 0)
            {
                return this;
            }

            Brain.AimDive();
            return Brain.DiveState;
        }
    }

    /// <summary>Straight line through the aim point. Crashing into a wall blows it up.</summary>
    public sealed class DroneDiveState : DroneState
    {
        public DroneDiveState(DroneBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Dive;

        public override EnemyState Tick()
        {
            if (Brain.IsTouchingWall())
            {
                Brain.Explode();
                return this;
            }

            return Brain.MoveTowards(Brain.DiveEnd, EnemyBrain.PerTick(Brain.Settings.DiveSpeed))
                ? Brain.RecoverState
                : this;
        }
    }

    /// <summary>Hovers for a moment after a missed dive.</summary>
    public sealed class DroneRecoverState : DroneState
    {
        private int _ticksLeft;

        public DroneRecoverState(DroneBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Recover;

        public override void Enter()
        {
            _ticksLeft = EnemyBrain.ToTicks(Brain.Settings.RecoverSeconds);
        }

        public override EnemyState Tick()
        {
            return --_ticksLeft > 0 ? this : Brain.ReturnState;
        }
    }

    /// <summary>Flies back along the dive line to where it left the route. Does not look for targets.</summary>
    public sealed class DroneReturnState : DroneState
    {
        public DroneReturnState(DroneBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Return;

        public override EnemyState Tick()
        {
            return Brain.MoveTowards(Brain.ReturnPoint, EnemyBrain.PerTick(Brain.Settings.ReturnSpeed))
                ? Brain.PatrolState
                : this;
        }
    }
}
