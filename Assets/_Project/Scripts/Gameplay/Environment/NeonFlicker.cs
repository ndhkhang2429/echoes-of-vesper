using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Makes a neon sign flicker now and then (task 2.17): dims its sprites and switches its glow lights
    /// off for a few quick blinks, following a FlickerPattern. The lights are kept as Behaviour (Light2D is
    /// one), so this assembly needs no URP reference. Scaled time: it freezes while the game is paused and
    /// is not IResettable, so restarting a run does not touch it. Purely visual, cannot affect echoes.
    /// </summary>
    public class NeonFlicker : MonoBehaviour
    {
        [SerializeField] private NeonFlickerSO _settings;
        [Tooltip("Sprites dimmed while the tube is 'off'.")]
        [SerializeField] private SpriteRenderer[] _renderers = new SpriteRenderer[0];
        [Tooltip("Light 2D components switched off while the tube is 'off'.")]
        [SerializeField] private Behaviour[] _lights = new Behaviour[0];

        private FlickerPattern _pattern;
        private Color[] _litColors = new Color[0];

        public void Setup(NeonFlickerSO settings, SpriteRenderer[] renderers, Behaviour[] lights)
        {
            _settings = settings;
            _renderers = renderers;
            _lights = lights;
        }

        private void Awake()
        {
            if (_settings == null)
            {
                Debug.LogWarning($"{nameof(NeonFlicker)} on {name}: no settings, flicker disabled.", this);
                enabled = false;
                return;
            }

            _pattern = new FlickerPattern(_settings, System.Environment.TickCount ^ GetInstanceID());
            _litColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _litColors[i] = _renderers[i] != null ? _renderers[i].color : Color.white;
            }
        }

        private void Update()
        {
            if (_pattern.Tick(Time.deltaTime))
            {
                Apply(_pattern.IsLit);
            }
        }

        private void Apply(bool isLit)
        {
            float brightness = isLit ? 1f : _settings.OffBrightness;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] == null)
                {
                    continue;
                }

                Color color = _litColors[i];
                _renderers[i].color = new Color(color.r * brightness, color.g * brightness, color.b * brightness, color.a);
            }

            for (int i = 0; i < _lights.Length; i++)
            {
                if (_lights[i] != null)
                {
                    _lights[i].enabled = isLit;
                }
            }
        }
    }
}
