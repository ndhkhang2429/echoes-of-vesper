using EchoGame.Gameplay.Narrative;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// The 19:48 dawn of the ending (task 3.8, 02_Story 5): the first warm colour of Khu 3. EndingDirector drives
    /// it with SetProgress(0 → 1): the level's two Light 2D lights turn from the cold tower blue to dawn gold,
    /// the dawn Volume (vol_Dawn) fades in over vol_Tower, and the sun rises behind the city.
    /// Purely visual and only used after the level is completed, so it cannot affect echoes.
    /// This is why the Gameplay assembly references URP (Light2D) since task 3.8.
    /// </summary>
    public class DawnLighting : MonoBehaviour
    {
        [Header("Lights (LevelRig)")]
        [SerializeField] private Light2D _globalLight;
        [SerializeField] private Color _globalDawnColor = new Color32(255, 214, 176, 255);
        [SerializeField, Min(0f)] private float _globalDawnIntensity = 1.05f;
        [SerializeField] private Light2D _backgroundLight;
        [SerializeField] private Color _backgroundDawnColor = new Color32(255, 150, 110, 255);
        [SerializeField, Min(0f)] private float _backgroundDawnIntensity = 1f;

        [Header("Post-processing")]
        [Tooltip("Global Volume with vol_Dawn, weight 0 at start, priority above the level's Global Volume.")]
        [SerializeField] private Volume _dawnVolume;

        [Header("Sun")]
        [Tooltip("Optional. Fades in and rises by Sun Rise while the dawn plays.")]
        [SerializeField] private SpriteRenderer _sun;
        [SerializeField] private Vector2 _sunRise = new Vector2(0f, 5f);

        private Color _globalStartColor;
        private float _globalStartIntensity;
        private Color _backgroundStartColor;
        private float _backgroundStartIntensity;
        private Vector3 _sunStart;
        private Color _sunColor;

        private void Awake()
        {
            if (_globalLight != null)
            {
                _globalStartColor = _globalLight.color;
                _globalStartIntensity = _globalLight.intensity;
            }

            if (_backgroundLight != null)
            {
                _backgroundStartColor = _backgroundLight.color;
                _backgroundStartIntensity = _backgroundLight.intensity;
            }

            if (_sun != null)
            {
                _sunStart = _sun.transform.position;
                _sunColor = _sun.color;
            }

            SetProgress(0f);
        }

        /// <summary>0 = the cold tower at 19:47, 1 = full dawn at 19:48. Eased inside.</summary>
        public void SetProgress(float progress)
        {
            float t = EndingMath.Smooth(progress);
            if (_globalLight != null)
            {
                _globalLight.color = Color.Lerp(_globalStartColor, _globalDawnColor, t);
                _globalLight.intensity = Mathf.Lerp(_globalStartIntensity, _globalDawnIntensity, t);
            }

            if (_backgroundLight != null)
            {
                _backgroundLight.color = Color.Lerp(_backgroundStartColor, _backgroundDawnColor, t);
                _backgroundLight.intensity = Mathf.Lerp(_backgroundStartIntensity, _backgroundDawnIntensity, t);
            }

            if (_dawnVolume != null)
            {
                _dawnVolume.weight = t;
            }

            if (_sun != null)
            {
                _sun.transform.position = _sunStart + (Vector3)(_sunRise * t);
                Color color = _sunColor;
                color.a = _sunColor.a * t;
                _sun.color = color;
            }
        }
    }
}
