using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Street traffic light (task 2.17). The lamp panel is a white copy of the sign's red panel, tinted with
    /// the current phase colour; one glow light per phase is switched on with it (Light2D colours are set in
    /// the prefab, so no URP reference is needed here). Each light starts at a random point of the cycle.
    /// Scaled time (stops when paused), not IResettable. Purely visual.
    /// </summary>
    public class TrafficLightCycle : MonoBehaviour
    {
        [SerializeField] private TrafficLightSO _settings;
        [SerializeField] private SpriteRenderer _panel;
        [Tooltip("One glow light per phase, same order as the phases in the settings.")]
        [SerializeField] private Behaviour[] _phaseLights = new Behaviour[0];

        private float _time;
        private int _shownPhase = -1;

        public void Setup(TrafficLightSO settings, SpriteRenderer panel, Behaviour[] phaseLights)
        {
            _settings = settings;
            _panel = panel;
            _phaseLights = phaseLights;
        }

        private void Awake()
        {
            if (_settings == null || _panel == null)
            {
                Debug.LogWarning($"{nameof(TrafficLightCycle)} on {name}: needs settings and a panel.", this);
                enabled = false;
                return;
            }

            float cycle = _settings.CycleSeconds;
            _time = cycle > 0f ? (Mathf.Abs(GetInstanceID()) * 0.618f) % cycle : 0f;
            Show(_settings.PhaseAt(_time));
        }

        private void Update()
        {
            _time += Time.deltaTime;
            int phase = _settings.PhaseAt(_time);
            if (phase != _shownPhase)
            {
                Show(phase);
            }
        }

        private void Show(int phase)
        {
            _shownPhase = phase;
            if (phase < 0)
            {
                return;
            }

            _panel.color = _settings.GetPhase(phase).Color;
            for (int i = 0; i < _phaseLights.Length; i++)
            {
                if (_phaseLights[i] != null)
                {
                    _phaseLights[i].enabled = i == phase;
                }
            }
        }
    }
}
