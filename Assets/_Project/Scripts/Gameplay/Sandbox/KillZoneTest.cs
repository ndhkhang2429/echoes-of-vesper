using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: kills the player on touch, to test the Dead state.
    /// Real hazards arrive in later tasks.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class KillZoneTest : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerController player))
            {
                player.Kill();
            }
        }
    }
}
