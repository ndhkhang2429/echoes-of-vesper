using System.Collections.Generic;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Picks the target an enemy attacks: the nearest of Wren and the echoes (GDD 4.5, 7), so an echo can be a decoy.
    /// Candidates are always listed in the same order (Wren, then echoes oldest first) and only a strictly
    /// nearer one replaces the current pick, so two targets at the same distance always give the same answer
    /// and a replay meets the same enemy moves. Plain C# (no MonoBehaviour), so it can be tested in EditMode.
    /// </summary>
    public sealed class TargetSelector
    {
        private const int InitialCapacity = 8;

        private readonly List<Vector2> _candidates = new List<Vector2>(InitialCapacity);

        /// <summary>Number of candidates found by the last Refresh (or added by hand).</summary>
        public int Count => _candidates.Count;

        /// <summary>Removes every candidate.</summary>
        public void Clear()
        {
            _candidates.Clear();
        }

        /// <summary>Adds one candidate position. Order matters: the first of two equally near candidates wins.</summary>
        public void Add(Vector2 position)
        {
            _candidates.Add(position);
        }

        /// <summary>
        /// Lists this tick's candidates: Wren if alive and still playing, then every visible echo, oldest first.
        /// Reads physics positions (not the interpolated Transform). Allocation-free.
        /// </summary>
        public void Refresh(PlayerController player, EchoManager echoes)
        {
            _candidates.Clear();
            if (player != null && player.isActiveAndEnabled && !player.IsDead && !player.IsFinished)
            {
                _candidates.Add(player.Motor.Position);
            }

            if (echoes == null)
            {
                return;
            }

            for (int i = 0; i < echoes.Count; i++)
            {
                EchoController echo = echoes.GetEcho(i);
                if (echo.gameObject.activeInHierarchy && !echo.IsVanished)
                {
                    _candidates.Add(echo.Motor.Position);
                }
            }
        }

        /// <summary>
        /// Finds the nearest candidate within <paramref name="maxDistance"/> of <paramref name="eye"/>
        /// that the filter accepts. The filter (e.g. a raycast) is only asked about candidates nearer than
        /// the best so far. False when there is none.
        /// </summary>
        public bool TryPickNearest(Vector2 eye, float maxDistance, ITargetFilter filter, out Vector2 target)
        {
            float bestSqr = maxDistance * maxDistance;
            int best = -1;
            for (int i = 0; i < _candidates.Count; i++)
            {
                Vector2 candidate = _candidates[i];
                float sqr = (candidate - eye).sqrMagnitude;
                bool isNearer = best < 0 ? sqr <= bestSqr : sqr < bestSqr;
                if (!isNearer)
                {
                    continue;
                }

                if (filter != null && !filter.CanTarget(eye, candidate))
                {
                    continue;
                }

                best = i;
                bestSqr = sqr;
            }

            target = best >= 0 ? _candidates[best] : Vector2.zero;
            return best >= 0;
        }
    }
}
