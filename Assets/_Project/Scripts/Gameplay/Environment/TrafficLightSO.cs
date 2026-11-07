using System;
using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Colour cycle of the street traffic lights (task 2.17): e.g. green 5 s → amber 1.2 s → red 5 s, looping.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficLight_", menuName = "EchoGame/Environment/Traffic Light")]
    public class TrafficLightSO : ScriptableObject
    {
        [Serializable]
        public class Phase
        {
            [SerializeField] private string _name = "Green";
            [SerializeField] private Color _color = Color.green;
            [SerializeField, Min(0.1f)] private float _seconds = 5f;

            public string Name => _name;
            public Color Color => _color;
            public float Seconds => _seconds;

            public Phase()
            {
            }

            public Phase(string name, Color color, float seconds)
            {
                _name = name;
                _color = color;
                _seconds = seconds;
            }
        }

        [SerializeField] private Phase[] _phases = new Phase[0];

        public int PhaseCount => _phases.Length;
        public Phase GetPhase(int index) => _phases[index];

        public float CycleSeconds
        {
            get
            {
                float total = 0f;
                for (int i = 0; i < _phases.Length; i++)
                {
                    total += _phases[i].Seconds;
                }

                return total;
            }
        }

        public void Configure(Phase[] phases)
        {
            _phases = phases;
        }

        /// <summary>Which phase is showing <paramref name="time"/> seconds into the loop. -1 if there are no phases.</summary>
        public int PhaseAt(float time)
        {
            float cycle = CycleSeconds;
            if (_phases.Length == 0 || cycle <= 0f)
            {
                return -1;
            }

            float t = Mathf.Repeat(time, cycle);
            for (int i = 0; i < _phases.Length; i++)
            {
                if (t < _phases[i].Seconds)
                {
                    return i;
                }

                t -= _phases[i].Seconds;
            }

            return _phases.Length - 1;
        }
    }
}
