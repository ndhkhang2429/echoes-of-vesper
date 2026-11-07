using System;
using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Settings for the background flying cars of one district (task 2.17): which vehicles, how often,
    /// how fast, at which heights, and the depth lanes that make far cars smaller, darker and slower.
    /// Read by AmbientTraffic (levels) and MenuTraffic (main menu). Purely visual.
    /// </summary>
    [CreateAssetMenu(fileName = "AmbientTraffic_", menuName = "EchoGame/Environment/Ambient Traffic")]
    public class AmbientTrafficSO : ScriptableObject
    {
        [Serializable]
        public class Vehicle
        {
            [Tooltip("Side view facing LEFT (all Warped City vehicles do). Flipped when it flies right.")]
            [SerializeField] private Sprite _sprite;
            [Tooltip("Relative chance of being picked. 0 = never.")]
            [SerializeField, Min(0f)] private float _weight = 1f;

            public Sprite Sprite => _sprite;
            public float Weight => _sprite != null ? _weight : 0f;

            public Vehicle()
            {
            }

            public Vehicle(Sprite sprite, float weight)
            {
                _sprite = sprite;
                _weight = weight;
            }
        }

        [Serializable]
        public class Lane
        {
            [SerializeField] private string _name = "Lane";
            [Tooltip("Relative chance of being picked. 0 = never.")]
            [SerializeField, Min(0f)] private float _weight = 1f;
            [Tooltip("Sprite scale. Far lanes smaller.")]
            [SerializeField, Range(0.1f, 1f)] private float _scale = 0.5f;
            [Tooltip("Colour multiplier. Far lanes darker, closer to the sky colour.")]
            [SerializeField] private Color _tint = Color.white;
            [Tooltip("How much of the camera movement the lane copies. 0 = flies in the world like the Decor facades, 1 = glued to the screen. In between, a moving camera drags cars along (faster one way, slower the other). Undercity uses 0.5 (playtest, 07/11/2026).")]
            [SerializeField, Range(0f, 1f)] private float _follow = 0.5f;
            [Tooltip("Order in Layer on the Default sorting layer. Keep it below Decor (-20) and Ground (-10) so cars pass in front of the Background-layer skyline but always behind the level.")]
            [SerializeField] private int _sortingOrder = -25;
            [Tooltip("Speed in game pixels per second (x = min, y = max).")]
            [SerializeField] private Vector2 _speedRange = new Vector2(40f, 70f);

            public string Name => _name;
            public float Weight => _weight;
            public float Scale => _scale;
            public Color Tint => _tint;
            public float Follow => _follow;
            public int SortingOrder => _sortingOrder;
            public Vector2 SpeedRange => _speedRange;

            public Lane()
            {
            }

            public Lane(string name, float weight, float scale, Color tint, float follow, int sortingOrder, Vector2 speedRange)
            {
                _name = name;
                _weight = weight;
                _scale = scale;
                _tint = tint;
                _follow = follow;
                _sortingOrder = sortingOrder;
                _speedRange = speedRange;
            }
        }

        [SerializeField] private Vehicle[] _vehicles = new Vehicle[0];
        [SerializeField] private Lane[] _lanes = new Lane[0];

        [Header("Timing")]
        [Tooltip("Seconds between two cars (random in this range).")]
        [SerializeField] private Vector2 _intervalRange = new Vector2(6f, 15f);
        [Tooltip("Seconds before the first car after the scene loads, so the sky is not empty for long.")]
        [SerializeField] private Vector2 _firstDelayRange = new Vector2(1f, 4f);

        [Header("Placement")]
        [Tooltip("Height of a new car as a fraction of the view, from the bottom (0) to the top (1).")]
        [SerializeField] private Vector2 _heightRange = new Vector2(0.35f, 0.9f);
        [Tooltip("Hover bob, in game pixels up and down. 0 = none.")]
        [SerializeField, Min(0f)] private float _bobPixels = 1f;
        [Tooltip("Seconds for one full bob.")]
        [SerializeField, Min(0.1f)] private float _bobPeriod = 1.6f;

        [Header("Pool")]
        [Tooltip("Cars created when the scene loads. Also the most cars on screen at once.")]
        [SerializeField, Range(1, 8)] private int _poolSize = 3;
        [Tooltip("Sorting layer of the cars (the background layers use Default).")]
        [SerializeField] private string _sortingLayerName = "Default";

        public int VehicleCount => _vehicles.Length;
        public int LaneCount => _lanes.Length;
        public Vector2 IntervalRange => _intervalRange;
        public Vector2 FirstDelayRange => _firstDelayRange;
        public Vector2 HeightRange => _heightRange;
        public float BobPixels => _bobPixels;
        public float BobPeriod => _bobPeriod;
        public int PoolSize => _poolSize;
        public string SortingLayerName => _sortingLayerName;

        /// <summary>True when at least one vehicle and one lane can be picked.</summary>
        public bool CanSpawn => TotalWeight(true) > 0f && TotalWeight(false) > 0f;

        public Vehicle GetVehicle(int index) => _vehicles[index];
        public Lane GetLane(int index) => _lanes[index];

        public float GetVehicleWeight(int index) => _vehicles[index] != null ? _vehicles[index].Weight : 0f;
        public float GetLaneWeight(int index) => _lanes[index] != null ? _lanes[index].Weight : 0f;

        /// <summary>Used by the installer menu to fill a new asset.</summary>
        public void Configure(Vehicle[] vehicles, Lane[] lanes)
        {
            _vehicles = vehicles;
            _lanes = lanes;
        }

        private float TotalWeight(bool vehicles)
        {
            float total = 0f;
            int count = vehicles ? _vehicles.Length : _lanes.Length;
            for (int i = 0; i < count; i++)
            {
                total += vehicles ? GetVehicleWeight(i) : GetLaneWeight(i);
            }

            return total;
        }
    }
}
