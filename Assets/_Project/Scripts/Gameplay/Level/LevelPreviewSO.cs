using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>Tuning of the level preview flyover (task 4.1b). One asset shared by every level.</summary>
    [CreateAssetMenu(fileName = "LevelPreview", menuName = "EchoGame/Level/Level Preview Settings")]
    public class LevelPreviewSO : ScriptableObject
    {
        [Header("Timing (seconds, unscaled)")]
        [Tooltip("Time the camera stays on the exit gate first (after the screen has faded in).")]
        [SerializeField, Min(0f)] private float _holdOnExit = 1f;
        [Tooltip("Time the camera stays on Wren at the end, so the follow camera's damping settles.")]
        [SerializeField, Min(0f)] private float _holdOnWren = 0.5f;
        [Tooltip("Travel speed from the exit back to Wren, in units (tiles) per second.")]
        [SerializeField, Min(0.1f)] private float _speed = 14f;
        [Tooltip("Travel never takes less than this.")]
        [SerializeField, Min(0f)] private float _minTravel = 1.5f;
        [Tooltip("Travel never takes more than this: long levels fly faster.")]
        [SerializeField, Min(0f)] private float _maxTravel = 7f;

        [Header("Route")]
        [Tooltip("Points of interest closer than this to the previous stop are skipped (already on screen).")]
        [SerializeField, Min(0f)] private float _mergeDistance = 5f;
        [Tooltip("No preview when the route is shorter than this: the exit is already on screen next to Wren.")]
        [SerializeField, Min(0f)] private float _minRouteLength = 3f;
        [Tooltip("Size of the view in units: 384 x 216 px at 16 px per unit.")]
        [SerializeField] private Vector2 _viewSize = new Vector2(24f, 13.5f);

        public float HoldOnExit => _holdOnExit;
        public float HoldOnWren => _holdOnWren;
        public float Speed => _speed;
        public float MinTravel => _minTravel;
        public float MaxTravel => Mathf.Max(_minTravel, _maxTravel);
        public float MergeDistance => _mergeDistance;
        public float MinRouteLength => _minRouteLength;
        public Vector2 ViewSize => _viewSize;
    }
}
