using System;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>How a moving platform uses its signal (GDD 6).</summary>
    public enum PlatformMode
    {
        /// <summary>While on, travels back and forth through every stop, pausing at each. Off: freezes where it is.</summary>
        LoopWhileOn = 0,

        /// <summary>On: travels to the last stop and stays there. Off: travels back to the first stop.</summary>
        GoToEndWhileOn = 1,
    }

    /// <summary>
    /// Where a moving platform is, tick by tick. Plain C# (no MonoBehaviour) so it can be tested in EditMode,
    /// like ButtonTimer. Only counts ticks and fixed steps, never reads time, so the same signals always
    /// give the same positions on the same ticks: echoes riding it replay exactly.
    /// </summary>
    public sealed class PlatformPath
    {
        private readonly Vector2[] _points;
        private readonly float _stepPerTick;
        private readonly int _waitTicks;
        private readonly PlatformMode _mode;

        private int _from;
        private int _to;
        private int _direction;
        private int _waitLeft;
        private bool _isOn;

        /// <param name="points">Stops in world space, in travel order. Needs at least one.</param>
        /// <param name="stepPerTick">Distance travelled per tick (speed × fixed delta time).</param>
        /// <param name="waitTicks">Pause at each stop in LoopWhileOn mode.</param>
        public PlatformPath(Vector2[] points, float stepPerTick, int waitTicks, PlatformMode mode)
        {
            if (points == null || points.Length == 0)
            {
                throw new ArgumentException("A platform path needs at least one point.", nameof(points));
            }

            _points = points;
            _stepPerTick = Mathf.Max(0f, stepPerTick);
            _waitTicks = Mathf.Max(0, waitTicks);
            _mode = mode;
            Reset();
        }

        /// <summary>Current position.</summary>
        public Vector2 Position { get; private set; }

        /// <summary>True while the signal (or Always On) lets the platform run.</summary>
        public bool IsOn => _isOn;

        /// <summary>Back to the first stop, switched off, not moving.</summary>
        public void Reset()
        {
            Position = _points[0];
            _from = 0;
            _to = 0;
            _direction = 1;
            _waitLeft = 0;
            _isOn = false;

            if (_mode == PlatformMode.LoopWhileOn)
            {
                _to = _points.Length > 1 ? 1 : 0;
            }
            else
            {
                // Resting at home: "heading back" so switching on turns it around.
                _direction = -1;
            }
        }

        /// <summary>Signal changed. Takes effect on the next Step.</summary>
        public void SetOn(bool isOn)
        {
            _isOn = isOn;
            if (_mode != PlatformMode.GoToEndWhileOn)
            {
                return;
            }

            int direction = isOn ? 1 : -1;
            if (direction == _direction)
            {
                return;
            }

            _direction = direction;
            if (_from == _to)
            {
                // Resting at a stop: leave towards the next one, if there is one.
                int next = _from + direction;
                if (next >= 0 && next < _points.Length)
                {
                    _to = next;
                }
            }
            else
            {
                // Between two stops: turn around on the spot.
                (_from, _to) = (_to, _from);
            }
        }

        /// <summary>Advances one tick and returns the new position.</summary>
        public Vector2 Step()
        {
            if (_mode == PlatformMode.LoopWhileOn)
            {
                if (!_isOn || _points.Length < 2)
                {
                    return Position;
                }

                if (_waitLeft > 0)
                {
                    _waitLeft--;
                    return Position;
                }
            }
            else if (_from == _to)
            {
                return Position;
            }

            Vector2 target = _points[_to];
            Position = Vector2.MoveTowards(Position, target, _stepPerTick);
            if (Position == target)
            {
                Arrive();
            }

            return Position;
        }

        private void Arrive()
        {
            _from = _to;
            int next = _to + _direction;

            if (_mode == PlatformMode.LoopWhileOn)
            {
                if (next < 0 || next >= _points.Length)
                {
                    _direction = -_direction;
                    next = _to + _direction;
                }

                _to = next;
                _waitLeft = _waitTicks;
                return;
            }

            // GoToEndWhileOn: keep going through middle stops, rest at the last (or first) one.
            if (next >= 0 && next < _points.Length)
            {
                _to = next;
            }
        }
    }
}
