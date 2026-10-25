using UnityEngine;
using UnityEngine.Pool;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Creates echoes from the Echo prefab and recycles them through an object pool.
    /// Factory: creating and naming an echo lives in one place, so EchoManager only asks
    /// for "an echo" and gives it back. Prewarm at level start, so no echo is ever
    /// instantiated while the level is being played.
    /// </summary>
    public class EchoFactory
    {
        private readonly EchoController _prefab;
        private readonly Transform _parent;
        private readonly ObjectPool<EchoController> _pool;
        private int _createdCount;

        public EchoFactory(EchoController prefab, Transform parent, int capacity)
        {
            _prefab = prefab;
            _parent = parent;
            _pool = new ObjectPool<EchoController>(
                Create,
                actionOnGet: null,
                actionOnRelease: ReleaseEcho,
                actionOnDestroy: DestroyEcho,
                collectionCheck: true,
                defaultCapacity: capacity,
                maxSize: capacity);
        }

        /// <summary>Echoes ever created by this factory.</summary>
        public int CreatedCount => _createdCount;

        /// <summary>Creates hidden echoes up front, until the pool holds <paramref name="count"/>.</summary>
        public void Prewarm(int count)
        {
            int missing = count - _pool.CountInactive;
            if (missing <= 0)
            {
                return;
            }

            // Take them all first, then give them back, so the pool really grows.
            var created = new EchoController[missing];
            for (int i = 0; i < missing; i++)
            {
                created[i] = _pool.Get();
            }

            for (int i = 0; i < missing; i++)
            {
                _pool.Release(created[i]);
            }
        }

        /// <summary>A hidden echo, ready for EchoController.Play().</summary>
        public EchoController Get()
        {
            return _pool.Get();
        }

        /// <summary>Hides the echo and puts it back in the pool.</summary>
        public void Release(EchoController echo)
        {
            _pool.Release(echo);
        }

        private EchoController Create()
        {
            _createdCount++;
            EchoController echo = Object.Instantiate(_prefab, _parent);
            echo.name = $"Echo_{_createdCount:00}";
            if (echo.Platform != null)
            {
                echo.Platform.name = $"{echo.name}_Platform";
            }

            echo.gameObject.SetActive(false);
            return echo;
        }

        private static void ReleaseEcho(EchoController echo)
        {
            echo.Despawn();
        }

        private static void DestroyEcho(EchoController echo)
        {
            if (echo != null)
            {
                Object.Destroy(echo.gameObject);
            }
        }
    }
}
