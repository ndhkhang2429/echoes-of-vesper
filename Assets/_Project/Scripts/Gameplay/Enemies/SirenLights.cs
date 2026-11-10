using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// The Patrol Cruiser's roof siren (visual only, Update, never changes gameplay): switches its glow lights on
    /// one after another (red, blue, red …) and keeps the siren on the car's roof when the car turns round
    /// (the sprite flips, so the siren's X is mirrored with it). Light2D lives in URP, which this assembly does not
    /// reference, so the lights are kept as Behaviour (colours are set in the prefab), like TrafficLightCycle.
    /// </summary>
    public class SirenLights : MonoBehaviour
    {
        [SerializeField] private EnemyBrain _brain;
        [Tooltip("Glow lights, switched on in turn (red, blue).")]
        [SerializeField] private Behaviour[] _lights = new Behaviour[0];
        [Tooltip("Light changes per second.")]
        [SerializeField, Min(0.1f)] private float _flashesPerSecond = 4f;
        [Tooltip("Tick if the source art looks to the left (the Warped City police car does).")]
        [SerializeField] private bool _spriteFacesLeft = true;

        private float _time;
        private int _shown = -1;
        private float _homeX;

        private void Awake()
        {
            _homeX = transform.localPosition.x;
        }

        private void OnEnable()
        {
            if (_brain == null || _lights.Length == 0)
            {
                Debug.LogError($"{name}: {nameof(SirenLights)} needs the Brain and at least one light.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            _time += Time.deltaTime;
            int index = (int)(_time * _flashesPerSecond) % _lights.Length;
            if (index != _shown)
            {
                _shown = index;
                for (int i = 0; i < _lights.Length; i++)
                {
                    if (_lights[i] != null)
                    {
                        _lights[i].enabled = i == index;
                    }
                }
            }

            bool isFlipped = _spriteFacesLeft ? _brain.Facing > 0 : _brain.Facing < 0;
            Vector3 position = transform.localPosition;
            float x = isFlipped ? -_homeX : _homeX;
            if (position.x != x)
            {
                position.x = x;
                transform.localPosition = position;
            }
        }
    }
}
