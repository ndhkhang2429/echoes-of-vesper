using System.Collections.Generic;
using EchoGame.Gameplay.Enemies;
using EchoGame.Gameplay.Puzzle;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Level preview flyover before run 1 (task 4.1b). Reuses the follow camera instead of a second camera:
    /// it points the camera at a hidden target, shows the exit gate, glides the target back past the
    /// level's doors, plates, lasers, platforms and enemies to Wren, then hands the camera back to Wren.
    /// The route is built at load from the objects in the scene (PreviewRoute), so every level gets one
    /// with no extra data, and a level rebuilt by the builders keeps working.
    /// LevelManager drives it from the Ready state with unscaled time while the world is frozen
    /// (time scale 0), so nothing moves, nobody can hurt Wren and run 1 still starts on tick 0: purely visual.
    /// Same GameObject as CameraRig (FollowCamera in LevelRig).
    /// </summary>
    public class LevelPreview : MonoBehaviour
    {
        private const int PointCapacity = 64;

        private enum Phase
        {
            Idle,
            HoldOnExit,
            Travel,
            HoldOnWren
        }

        [SerializeField] private LevelPreviewSO _settings;

        [Header("References")]
        [Tooltip("The follow camera (this object). Its Tracking Target must be Wren.")]
        [SerializeField] private CinemachineCamera _followCamera;
        [Tooltip("The follow camera's Confiner 2D: the route stays inside its bounding shape.")]
        [SerializeField] private CinemachineConfiner2D _confiner;
        [Tooltip("Optional. CinemachineBrain on Main Camera; found on Camera.main when empty. Set to ignore time scale while the world is frozen.")]
        [SerializeField] private CinemachineBrain _brain;

        private readonly List<Vector2> _points = new List<Vector2>(PointCapacity);
        private readonly List<Vector2> _route = new List<Vector2>(PointCapacity);
        private Transform _wren;
        private Transform _target;
        private Phase _phase;
        private float _phaseTime;
        private float _routeLength;
        private float _travelSeconds;
        // Every brain on the output camera: all must ignore time scale, or one of them freezes the camera.
        private CinemachineBrain[] _brains;
        private bool[] _brainsIgnoredTimeScale;

        /// <summary>True from Begin until the flyover ends or is skipped.</summary>
        public bool IsPlaying => _phase != Phase.Idle;

        private void Awake()
        {
            if (_brain == null && Camera.main != null)
            {
                _brain = Camera.main.GetComponent<CinemachineBrain>();
            }

            if (_settings == null || _followCamera == null || _brain == null)
            {
                Debug.LogError($"{nameof(LevelPreview)} needs the Settings, the Follow Camera and a CinemachineBrain on Main Camera.", this);
                enabled = false;
                return;
            }

            _brains = _brain.GetComponents<CinemachineBrain>();
            _brainsIgnoredTimeScale = new bool[_brains.Length];
            if (_brains.Length > 1)
            {
                Debug.LogWarning($"{_brain.name} has {_brains.Length} CinemachineBrain components. Keep only one.", _brain);
            }

            _wren = _followCamera.Follow;
            // Created in the level's own scene (not the active Boot scene), so it goes away with the level.
            var targetObject = new GameObject("PreviewTarget");
            SceneManager.MoveGameObjectToScene(targetObject, gameObject.scene);
            _target = targetObject.transform;
        }

        private void OnDisable()
        {
            // Leaving the level mid-flyover (F5) must give the camera back.
            if (IsPlaying)
            {
                Stop(true);
            }
        }

        private void OnDestroy()
        {
            if (_target != null)
            {
                Destroy(_target.gameObject);
            }
        }

        /// <summary>
        /// Builds the route and puts the camera on the exit gate at once (a cut, while the screen is still dark).
        /// Returns false, and changes nothing, when there is nothing to show: no exit gate, or the exit is already
        /// on screen next to Wren (a level not bigger than one screen).
        /// </summary>
        public bool Begin()
        {
            if (!enabled || _wren == null)
            {
                return false;
            }

            ExitGate exit = FindAnyObjectByType<ExitGate>();
            if (exit == null)
            {
                return false;
            }

            CollectPoints();
            Rect area = CameraArea();
            PreviewRoute.Build(exit.transform.position, _wren.position, _points, area, _settings.MergeDistance, _route);
            _routeLength = PreviewRoute.Length(_route);
            if (_routeLength < _settings.MinRouteLength)
            {
                return false;
            }

            _travelSeconds = PreviewRoute.TravelSeconds(_routeLength, _settings.Speed, _settings.MinTravel, _settings.MaxTravel);
            for (int i = 0; i < _brains.Length; i++)
            {
                _brainsIgnoredTimeScale[i] = _brains[i].IgnoreTimeScale;
                _brains[i].IgnoreTimeScale = true;
            }

            _target.position = ToWorld(_route[0]);
            _followCamera.Follow = _target;
            _followCamera.PreviousStateIsValid = false;
            SetPhase(Phase.HoldOnExit);
            return true;
        }

        /// <summary>
        /// Advances the flyover by unscaled seconds. While <paramref name="isWaiting"/> (the screen is still
        /// fading in) the camera stays on the exit. Returns false once the flyover has ended.
        /// </summary>
        public bool Tick(float deltaTime, bool isWaiting)
        {
            if (!IsPlaying)
            {
                return false;
            }

            if (isWaiting)
            {
                return true;
            }

            _phaseTime += deltaTime;
            switch (_phase)
            {
                case Phase.HoldOnExit:
                    if (_phaseTime >= _settings.HoldOnExit)
                    {
                        SetPhase(Phase.Travel);
                    }

                    break;
                case Phase.Travel:
                    float progress = PreviewRoute.Ease(_phaseTime / _travelSeconds);
                    _target.position = ToWorld(PreviewRoute.Sample(_route, progress * _routeLength));
                    if (_phaseTime >= _travelSeconds)
                    {
                        SetPhase(Phase.HoldOnWren);
                    }

                    break;
                case Phase.HoldOnWren:
                    if (_phaseTime >= _settings.HoldOnWren)
                    {
                        Stop(false);
                    }

                    break;
            }

            return IsPlaying;
        }

        /// <summary>Ends the flyover at once and cuts the camera back to Wren.</summary>
        public void Skip()
        {
            if (IsPlaying)
            {
                Stop(true);
            }
        }

        private void Stop(bool cut)
        {
            _phase = Phase.Idle;
            _followCamera.Follow = _wren;
            if (cut)
            {
                _followCamera.PreviousStateIsValid = false;
            }

            for (int i = 0; i < _brains.Length; i++)
            {
                if (_brains[i] != null)
                {
                    _brains[i].IgnoreTimeScale = _brainsIgnoredTimeScale[i];
                }
            }
        }

        private void SetPhase(Phase phase)
        {
            _phase = phase;
            _phaseTime = 0f;
        }

        // Things the player plans around. Fragments are left out on purpose: finding them is the fun.
        private void CollectPoints()
        {
            _points.Clear();
            AddPoints(FindObjectsByType<SignalSource>(FindObjectsSortMode.None));
            AddPoints(FindObjectsByType<SignalReceiver>(FindObjectsSortMode.None));
            AddPoints(FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None));
        }

        private void AddPoints(Component[] components)
        {
            for (int i = 0; i < components.Length && _points.Count < PointCapacity; i++)
            {
                _points.Add(components[i].transform.position);
            }
        }

        // Where the camera centre can go: inside the confiner's shape minus half a view.
        private Rect CameraArea()
        {
            if (_confiner == null || _confiner.BoundingShape2D == null)
            {
                return new Rect(-100000f, -100000f, 200000f, 200000f);
            }

            Bounds bounds = _confiner.BoundingShape2D.bounds;
            var rect = new Rect(bounds.min, bounds.size);
            return PreviewRoute.CameraCentres(rect, _settings.ViewSize);
        }

        private Vector3 ToWorld(Vector2 point)
        {
            return new Vector3(point.x, point.y, _wren.position.z);
        }
    }
}
