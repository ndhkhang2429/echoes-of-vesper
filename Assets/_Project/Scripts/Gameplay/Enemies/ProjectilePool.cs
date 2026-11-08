using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// A shooter's bullets (Object Pool): all made once when the level loads, reused for the whole level, never
    /// created or destroyed during play (no GC, no Instantiate spikes). The shooter steps them in pool order at the
    /// start of its tick (EnemyBrain.OnTick), so the result never depends on the order Unity runs scripts in.
    /// Shared by every enemy that shoots (cop, turret, egg turret). Plain C# owned by the shooter.
    /// </summary>
    public sealed class ProjectilePool
    {
        private readonly EnemyProjectile[] _items;

        /// <summary>
        /// Makes <paramref name="size"/> bullets beside <paramref name="owner"/> (same parent, not under it,
        /// so they do not move with it).
        /// </summary>
        public ProjectilePool(EnemyProjectile prefab, int size, Transform owner, LayerMask targets, LayerMask walls)
        {
            _items = new EnemyProjectile[Mathf.Max(1, size)];
            Transform parent = owner.parent;
            for (int i = 0; i < _items.Length; i++)
            {
                EnemyProjectile projectile = Object.Instantiate(prefab, owner.position, Quaternion.identity, parent);
                projectile.name = $"{owner.name}_Bullet{i}";
                if (parent == null)
                {
                    SceneManager.MoveGameObjectToScene(projectile.gameObject, owner.gameObject.scene);
                }

                projectile.Initialize(targets, walls);
                _items[i] = projectile;
            }
        }

        /// <summary>Number of bullets in the pool.</summary>
        public int Count => _items.Length;

        /// <summary>One tick of flight for every bullet, in pool order.</summary>
        public void StepAll()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                _items[i].Step();
            }
        }

        /// <summary>Puts every bullet away without effects (start of a new run).</summary>
        public void ClearAll()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                _items[i].Clear();
            }
        }

        /// <summary>
        /// Fires the first free bullet. False (no shot) when every bullet is still flying: give the pool enough
        /// bullets for the shooter's range and rhythm.
        /// </summary>
        public bool TryLaunch(Vector2 from, Vector2 stepPerTick, float range)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].IsFlying)
                {
                    continue;
                }

                _items[i].Launch(from, stepPerTick, range);
                return true;
            }

            return false;
        }
    }
}
