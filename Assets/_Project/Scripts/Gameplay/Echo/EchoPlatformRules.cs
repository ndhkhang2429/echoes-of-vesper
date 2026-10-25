using EchoGame.Gameplay.Actors;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Decides, every tick, who collides with each echo's platform (GDD 4.5):
    /// - Solid from above only: a character lands on a platform when its feet are at or above
    ///   the platform's top, and passes through it from the sides and from below.
    /// - Wren can stand on every echo.
    /// - An echo can only stand on OLDER echoes. Those are exactly the echoes that existed when
    ///   Wren played that run, so the echo repeats what Wren did, standing included.
    /// - An echo never stands on itself or on a younger echo.
    /// Uses Physics2D.IgnoreCollision per pair; CharacterMotor skips ignored ground too.
    /// Runs right after LevelManager (-100), so it sees the positions of this tick's start
    /// (after any reset) and is done before any motor looks for ground.
    /// </summary>
    [DefaultExecutionOrder(-95)]
    public class EchoPlatformRules : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EchoManager _echoManager;
        [SerializeField] private CharacterMotor _player;

        [Header("Tuning")]
        [Tooltip("How far (units) the feet may be below a platform's top and still land on it.")]
        [SerializeField, Min(0f)] private float _landTolerance = 0.05f;
        [Tooltip("How far (units) the feet may sink below the top of a platform already stood on, e.g. while it rises fast.")]
        [SerializeField, Min(0f)] private float _keepTolerance = 0.25f;

        private void Awake()
        {
            if (_echoManager == null || _player == null)
            {
                Debug.LogError($"{nameof(EchoPlatformRules)} needs the Echo Manager and the Player motor.", this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            int count = _echoManager.Count;
            for (int owner = 0; owner < count; owner++)
            {
                EchoPlatform platform = _echoManager.GetEcho(owner).Platform;
                if (platform == null || !platform.isActiveAndEnabled)
                {
                    continue;
                }

                float top = platform.Top;
                Collider2D surface = platform.Collider;
                SetSolid(_player.Collider, surface, top);

                // Index order is age order: 0 is the oldest echo.
                for (int rider = 0; rider < count; rider++)
                {
                    EchoController echo = _echoManager.GetEcho(rider);
                    if (!echo.isActiveAndEnabled)
                    {
                        continue;
                    }

                    if (rider > owner)
                    {
                        SetSolid(echo.Motor.Collider, surface, top);
                    }
                    else
                    {
                        SetIgnored(echo.Motor.Collider, surface, true);
                    }
                }
            }
        }

        private void SetSolid(Collider2D body, Collider2D surface, float top)
        {
            bool isSolidNow = !Physics2D.GetIgnoreCollision(body, surface);
            // Already standing on it: allow a deeper dip, so a fast rising echo does not drop Wren.
            float tolerance = isSolidNow ? _keepTolerance : _landTolerance;
            bool isAbove = body.bounds.min.y >= top - tolerance;
            SetIgnored(body, surface, !isAbove);
        }

        private static void SetIgnored(Collider2D body, Collider2D surface, bool ignore)
        {
            if (Physics2D.GetIgnoreCollision(body, surface) != ignore)
            {
                Physics2D.IgnoreCollision(body, surface, ignore);
            }
        }
    }
}
