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
    /// - An echo's head is only solid while that echo stands on something (task 2.16). A jumping or
    ///   falling echo is not a step: riding a jumping echo and jumping off its apex reached higher
    ///   than two stacked echoes and broke 1-4. The rule is the same for Wren and for echoes, so an
    ///   echo still repeats exactly what Wren could do in its run.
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
        [Tooltip("Head is solid only while the echo is grounded (GDD 4.5). Off = old rule, for comparison only.")]
        [SerializeField] private bool _solidOnlyWhenGrounded = true;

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
                // Grounded state from the end of the last tick: the same for every rider, so replays stay exact.
                bool isStep = !_solidOnlyWhenGrounded || _echoManager.GetEcho(owner).Motor.IsGrounded;
                SetSolid(_player.Collider, surface, top, isStep);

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
                        SetSolid(echo.Motor.Collider, surface, top, isStep);
                    }
                    else
                    {
                        SetIgnored(echo.Motor.Collider, surface, true);
                    }
                }
            }
        }

        private void SetSolid(Collider2D body, Collider2D surface, float top, bool isStep)
        {
            if (!isStep)
            {
                SetIgnored(body, surface, true);
                return;
            }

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
