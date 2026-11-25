using System;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Wardrobe;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Drives a CharacterMotor from a Recording instead of from input.
    /// This is the only difference between an echo and the player.
    /// Runs before the motor (order 50 &lt; 100), so a command recorded on tick N
    /// is applied on the echo's tick N, exactly like it was for the player.
    /// Vanishes for the rest of the run when the HazardSensor on the same GameObject (optional)
    /// touches a hazard (GDD 4.5); the next Play() brings it back.
    /// When solid, it carries an EchoPlatform on its head that Wren can stand on (task 1.13).
    /// </summary>
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(CharacterMotor))]
    public class EchoController : MonoBehaviour
    {
        [Header("Solid Top")]
        [Tooltip("Wren (and younger echoes) can stand on this echo's head.")]
        [SerializeField] private bool _hasPlatform = true;
        [Tooltip("Thickness of the standing surface on the head, in units (1 px = 0.0625).")]
        [SerializeField, Min(0.0625f)] private float _platformThickness = 0.125f;

        private readonly RecordingPlayback _playback = new RecordingPlayback();
        private CharacterMotor _motor;
        private HazardSensor _hazardSensor;
        private EchoPlatform _platform;
        private SpriteRenderer _renderer;
        private CharacterOutfit _outfit;
        private bool _isPlaying;

        /// <summary>Raised once, on the first tick after the last recorded tick. Passes this echo.</summary>
        public event Action<EchoController> OnPlaybackFinished;

        /// <summary>Raised when the echo touches a hazard, just before it hides. Passes this echo.</summary>
        public event Action<EchoController> OnVanished;

        /// <summary>True from touching a hazard until the next Play().</summary>
        public bool IsVanished { get; private set; }

        /// <summary>True while ticks of the recording are still being replayed.</summary>
        public bool IsPlaying => _isPlaying;

        /// <summary>Tick the next physics step will replay.</summary>
        public int CurrentTick => _playback.CurrentTick;

        public CharacterMotor Motor => _motor;

        /// <summary>The solid top, or null when this echo has none.</summary>
        public EchoPlatform Platform => _platform;
        
        /// <summary>The echo's sprite (child Visual). Read by visual effects only.</summary>
        public SpriteRenderer Renderer => _renderer;

        /// <summary>What the echo wears (task 4.4d), or null. Read by visual effects only.</summary>
        public CharacterOutfit Outfit => _outfit;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            TryGetComponent(out _hazardSensor);
            _renderer = GetComponentInChildren<SpriteRenderer>(true);
            TryGetComponent(out _outfit);

            if (_hasPlatform && TryGetComponent(out BoxCollider2D body))
            {
                // Created once, when the pool creates the echo; never while playing.
                _platform = EchoPlatform.Create(_motor, body, _platformThickness);
            }
        }

        private void OnEnable()
        {
            if (_hazardSensor != null)
            {
                _hazardSensor.OnHazardTouched += Vanish;
            }

            if (_platform != null)
            {
                _platform.gameObject.SetActive(true);
            }
        }

        private void OnDisable()
        {
            if (_hazardSensor != null)
            {
                _hazardSensor.OnHazardTouched -= Vanish;
            }

            // Vanished, replaced or deleted echoes cannot be stood on.
            if (_platform != null)
            {
                _platform.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_platform != null)
            {
                Destroy(_platform.gameObject);
            }
        }

        /// <summary>
        /// Shows the echo, puts its motor in the state the run started from,
        /// and replays the recording from tick 0 on the next physics step.
        /// </summary>
        public void Play(Recording recording, in MotorSnapshot startState)
        {
            // Activating first runs Awake the first time, so _motor is ready below.
            gameObject.SetActive(true);
            _motor.RestoreSnapshot(startState);
            if (_platform != null)
            {
                _platform.SnapToOwner();
            }

            _playback.Begin(recording);
            _isPlaying = true;
            IsVanished = false;
        }

        /// <summary>Stops the replay and hides the echo.</summary>
        public void Despawn()
        {
            _playback.Clear();
            _isPlaying = false;
            IsVanished = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Hides the echo until the next run (GDD 4.5). Keeps its recording, so the next Play()
        /// replays it from tick 0 again. Called by the HazardSensor before this tick's replay,
        /// so the echo stops on exactly the tick and spot where Wren touched the hazard.
        /// </summary>
        public void Vanish()
        {
            if (IsVanished || !gameObject.activeSelf)
            {
                return;
            }

            _isPlaying = false;
            IsVanished = true;
            // Raised while still active, so listeners can read the final position.
            OnVanished?.Invoke(this);
            // EchoVanishEffect copies the last pose from OnVanished and dissolves it (task 2.4).
            gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (!_isPlaying || _playback.Step(_motor))
            {
                return;
            }

            // Out of input: stand still at the final spot until the run ends (GDD 4.4).
            _isPlaying = false;
            MoveCommand.Stop.Execute(_motor);
            JumpReleaseCommand.Instance.Execute(_motor);
            OnPlaybackFinished?.Invoke(this);
        }
    }
}