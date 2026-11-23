using System.Collections.Generic;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// The look of the exit gate (task 4.1c), on the same object as ExitGate. The gate opens while Wren is near
    /// (never for echoes), shows an "E" sign while she stands in it, and after the winning press walks her to the
    /// centre, fades her into the gate and closes behind her. The frames and timings come from an ExitGateStyleSO,
    /// so another world only needs another style asset.
    /// Visual only: reads Wren's position in Update and starts the walk only after the run has ended (the walk is
    /// never recorded), so echoes cannot drift. Resettable: Replay (or any reset) shows Wren again and closes the gate.
    /// </summary>
    [RequireComponent(typeof(ExitGate))]
    public class ExitGateView : MonoBehaviour, IResettable
    {
        private enum Phase
        {
            Idle,
            Walking,
            Fading,
            Inside,
        }

        [SerializeField] private ExitGateStyleSO _style;

        [Header("Parts")]
        [Tooltip("SpriteRenderer of the child Visual.")]
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Optional. Child Gate Light: dim while closed.")]
        [SerializeField] private Light2D _light;
        [Tooltip("Optional. \"E\" sign shown while Wren stands in the gate (child Prompt).")]
        [SerializeField] private GameObject _prompt;

        private readonly List<SpriteRenderer> _wrenRenderers = new List<SpriteRenderer>(4);
        private readonly List<Color> _wrenColors = new List<Color>(4);
        private readonly List<Light2D> _wrenLights = new List<Light2D>(2);
        private readonly List<float> _wrenLightIntensities = new List<float>(2);

        private ExitGate _gate;
        private Phase _phase;
        private float _openAmount;
        private float _phaseTime;
        private float _lightIntensity;
        private Sprite _shownFrame;

        private void Awake()
        {
            _gate = GetComponent<ExitGate>();
            if (_style == null || _renderer == null)
            {
                Debug.LogError($"{name}: {nameof(ExitGateView)} needs a Style and the Visual's SpriteRenderer.", this);
                enabled = false;
                return;
            }

            _lightIntensity = _light != null ? _light.intensity : 0f;
            SetPromptVisible(false);
            ShowOpenAmount(0f);
        }

        private void OnEnable()
        {
            _gate.OnEntered += HandleEntered;
        }

        private void OnDisable()
        {
            _gate.OnEntered -= HandleEntered;
        }

        private void Update()
        {
            LevelManager levelManager = _gate.LevelManager;
            if (levelManager == null || levelManager.Player == null)
            {
                return;
            }

            PlayerController wren = levelManager.Player;
            float deltaTime = Time.deltaTime;
            _phaseTime += deltaTime;

            switch (_phase)
            {
                case Phase.Walking:
                    if (wren.IsAtExit || _phaseTime >= _style.MaxWalkSeconds)
                    {
                        CollectWren(wren);
                        SetPhase(Phase.Fading);
                    }

                    break;
                case Phase.Fading:
                    float alpha = 1f - Mathf.Clamp01(_phaseTime / _style.FadeSeconds);
                    SetWrenAlpha(alpha);
                    if (alpha <= 0f)
                    {
                        SetPhase(Phase.Inside);
                    }

                    break;
            }

            // Open while Wren is near (or going in); closed once she is inside, or for a dead Wren.
            bool shouldOpen = _phase == Phase.Walking || _phase == Phase.Fading
                || (_phase == Phase.Idle && !wren.IsDead
                    && ExitGateMath.IsNear(transform.position, levelManager.PlayerPosition, _style.OpenDistance, _style.OpenHeight));
            float step = deltaTime / _style.OpenSeconds;
            float target = shouldOpen ? 1f : 0f;
            ShowOpenAmount(Mathf.MoveTowards(_openAmount, target, step));

            SetPromptVisible(_phase == Phase.Idle && _gate.IsWrenInside && !wren.IsDead && !wren.IsFinished);
        }

        /// <inheritdoc />
        public void CaptureState()
        {
        }

        /// <inheritdoc />
        public void RestoreState()
        {
            // Replay after a completed level: Wren comes back, the gate is closed again.
            if (_phase == Phase.Fading || _phase == Phase.Inside)
            {
                SetWrenAlpha(1f);
            }

            SetPhase(Phase.Idle);
            ShowOpenAmount(0f);
            SetPromptVisible(false);
        }

        private void HandleEntered()
        {
            LevelManager levelManager = _gate.LevelManager;
            LevelDataSO level = levelManager.LevelData;
            // The finale keeps Wren outside: the ending (EndingDirector) needs her.
            bool goesInside = _style.TakesWrenInside && (level == null || !level.IsFinale);
            SetPromptVisible(false);
            if (!goesInside)
            {
                return;
            }

            levelManager.Player.WalkToExit(transform.position.x);
            SetPhase(Phase.Walking);
        }

        private void SetPhase(Phase phase)
        {
            _phase = phase;
            _phaseTime = 0f;
        }

        private void ShowOpenAmount(float openAmount)
        {
            _openAmount = openAmount;
            Sprite frame = _style.FrameAt(openAmount);
            if (frame != null && frame != _shownFrame)
            {
                _shownFrame = frame;
                _renderer.sprite = frame;
            }

            if (_light != null)
            {
                _light.intensity = _lightIntensity * Mathf.Lerp(_style.ClosedLight, 1f, openAmount);
            }
        }

        // Read once, when the fade starts (not every frame), like EndingDirector.
        private void CollectWren(PlayerController wren)
        {
            _wrenRenderers.Clear();
            _wrenColors.Clear();
            _wrenLights.Clear();
            _wrenLightIntensities.Clear();
            wren.GetComponentsInChildren(true, _wrenRenderers);
            for (int i = 0; i < _wrenRenderers.Count; i++)
            {
                _wrenColors.Add(_wrenRenderers[i].color);
            }

            wren.GetComponentsInChildren(true, _wrenLights);
            for (int i = 0; i < _wrenLights.Count; i++)
            {
                _wrenLightIntensities.Add(_wrenLights[i].intensity);
            }
        }

        private void SetWrenAlpha(float alpha)
        {
            for (int i = 0; i < _wrenRenderers.Count; i++)
            {
                if (_wrenRenderers[i] == null)
                {
                    continue;
                }

                Color color = _wrenColors[i];
                color.a *= alpha;
                _wrenRenderers[i].color = color;
            }

            for (int i = 0; i < _wrenLights.Count; i++)
            {
                if (_wrenLights[i] != null)
                {
                    _wrenLights[i].intensity = _wrenLightIntensities[i] * alpha;
                }
            }
        }

        private void SetPromptVisible(bool isVisible)
        {
            if (_prompt != null && _prompt.activeSelf != isVisible)
            {
                _prompt.SetActive(isVisible);
            }
        }
    }
}
