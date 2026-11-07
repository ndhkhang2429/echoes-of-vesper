using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Line-of-sight check for enemies: is there a wall (Ground layer: tiles, doors, moving platforms)
    /// between two points? One allocation-free linecast; a closed door blocks sight, an open one does not.
    /// </summary>
    public sealed class SightLine
    {
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[1];
        private ContactFilter2D _filter;

        public SightLine(LayerMask blockers)
        {
            _filter = new ContactFilter2D();
            _filter.SetLayerMask(blockers);
            _filter.useTriggers = false;
        }

        /// <summary>True when nothing on the blocking layers lies between the two points.</summary>
        public bool IsClear(Vector2 from, Vector2 to)
        {
            return Physics2D.Linecast(from, to, _filter, _hits) == 0;
        }
    }
}
