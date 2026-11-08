using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>Shared base: every egg turret state works on its EggTurretBrain.</summary>
    public abstract class EggTurretState : EnemyState
    {
        protected EggTurretState(EggTurretBrain brain)
        {
            Brain = brain;
        }

        protected EggTurretBrain Brain { get; }
    }

    /// <summary>Shell closed, looks for the nearest target in sight every tick.</summary>
    public sealed class EggWatchState : EggTurretState
    {
        public EggWatchState(EggTurretBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Idle;

        public override EnemyState Tick()
        {
            if (Brain.TryFindTarget(Brain.Settings.SightRadius, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                return Brain.AimState;
            }

            return this;
        }
    }

    /// <summary>
    /// Opens the shell and blinks red (the warning), turning to follow the nearest target, which may switch
    /// to a nearer echo. At the end the aim locks on where that target was last seen.
    /// </summary>
    public sealed class EggAimState : EggTurretState
    {
        private int _ticksLeft;

        public EggAimState(EggTurretBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Aim;

        public override void Enter()
        {
            _ticksLeft = EnemyBrain.ToTicks(Brain.Settings.AimSeconds);
            Brain.FaceTowards(Brain.LastSeenTarget.x);
        }

        public override EnemyState Tick()
        {
            if (Brain.TryFindTarget(Brain.Settings.SightRadius, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                Brain.FaceTowards(target.x);
            }

            if (--_ticksLeft > 0)
            {
                return this;
            }

            Brain.LockAim();
            return Brain.BurstState;
        }
    }

    /// <summary>Fires the burst along the locked line, one bullet every interval, the first at once.</summary>
    public sealed class EggBurstState : EggTurretState
    {
        private int _shotsLeft;
        private int _waitTicks;

        public EggBurstState(EggTurretBrain brain) : base(brain) { }

        public override EnemyStateId Id => EnemyStateId.Burst;

        public override void Enter()
        {
            _shotsLeft = Brain.Settings.BurstCount;
            _waitTicks = 0;
        }

        public override EnemyState Tick()
        {
            if (_waitTicks > 0)
            {
                _waitTicks--;
                return this;
            }

            Brain.FireAimed();
            if (--_shotsLeft <= 0)
            {
                return Brain.CooldownState;
            }

            _waitTicks = Mathf.Max(0, EnemyBrain.ToTicks(Brain.Settings.BurstIntervalSeconds) - 1);
            return this;
        }
    }

    /// <summary>Shell closes; after the pause it aims again if a target is in sight, else watches.</summary>
    public sealed class EggCooldownState : EggTurretState
    {
        private int _ticksLeft;

        public EggCooldownState(EggTurretBrain brain) : base(brain) { }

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

            if (Brain.TryFindTarget(Brain.Settings.SightRadius, out Vector2 target))
            {
                Brain.LastSeenTarget = target;
                return Brain.AimState;
            }

            return Brain.WatchState;
        }
    }
}
