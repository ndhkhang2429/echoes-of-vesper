using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>Shared base: every cop state works on its CopBrain.</summary>
    public abstract class CopState : EnemyState
    {
        protected CopState(CopBrain brain)
        {
            Brain = brain;
        }

        protected CopBrain Brain { get; }
    }

    /// <summary>Walks to one end, stops, turns, walks to the other. Looks for a target every tick.</summary>
    public sealed class CopPatrolState : CopState
    {
        private int _pauseTicksLeft;

        public CopPatrolState(CopBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Patrol;

        public override void Enter()
        {
            _pauseTicksLeft = 0;
        }

        public override EnemyState Tick()
        {
            if (Brain.TryFindTarget(Brain.Settings.SightRange, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                return Brain.AimState;
            }

            if (Brain.IsGuard)
            {
                return this;
            }

            if (_pauseTicksLeft > 0)
            {
                if (--_pauseTicksLeft == 0)
                {
                    Turn();
                }

                return this;
            }

            float endX = Brain.Heading < 0 ? Brain.LeftX : Brain.RightX;
            if (Brain.MoveTowards(new Vector2(endX, Brain.Position.y), Brain.PatrolStep))
            {
                _pauseTicksLeft = EnemyBrain.ToTicks(Brain.Settings.TurnPauseSeconds);
                if (_pauseTicksLeft == 0)
                {
                    Turn();
                }
            }

            return this;
        }

        // Faces the other end at once, so the cop looks the way it is about to walk.
        private void Turn()
        {
            Brain.Heading = -Brain.Heading;
            Brain.FaceTowards(Brain.Heading < 0 ? Brain.LeftX : Brain.RightX);
        }
    }

    /// <summary>Stands, faces the target and blinks red, then fires one shot.</summary>
    public sealed class CopAimState : CopState
    {
        private int _ticksLeft;

        public CopAimState(CopBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Aim;

        public override void Enter()
        {
            _ticksLeft = EnemyBrain.ToTicks(Brain.Settings.AimSeconds);
            Brain.FaceTowards(Brain.LastSeenTarget.x);
        }

        public override EnemyState Tick()
        {
            if (Brain.TryFindTarget(Brain.Settings.SightRange, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                Brain.FaceTowards(target.x);
            }

            if (--_ticksLeft > 0)
            {
                return this;
            }

            Brain.Fire();
            return Brain.CooldownState;
        }
    }

    /// <summary>Holds its gun up after a shot; aims again if a target is still in sight, else patrols on.</summary>
    public sealed class CopCooldownState : CopState
    {
        private int _ticksLeft;

        public CopCooldownState(CopBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Cooldown;

        public override void Enter()
        {
            _ticksLeft = EnemyBrain.ToTicks(Brain.Settings.CooldownSeconds);
        }

        public override EnemyState Tick()
        {
            if (--_ticksLeft > 0)
            {
                return this;
            }

            if (Brain.TryFindTarget(Brain.Settings.SightRange, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                return Brain.AimState;
            }

            // Back to walking the way it was heading, facing that way.
            Brain.FaceTowards(Brain.Heading < 0 ? Brain.LeftX : Brain.RightX);
            return Brain.PatrolState;
        }
    }
}
