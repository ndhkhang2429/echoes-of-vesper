using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace EchoGame.Core.Scenes
{
    /// <summary>
    /// Scene loading with a fade to black. Lives on the Services object in the Boot scene
    /// (kept across scenes) and fades a full-screen black CanvasGroup on top of everything.
    /// Fades use unscaled time, so they still run while the game is paused.
    /// </summary>
    public class SceneService : MonoBehaviour, ISceneService
    {
        // Longest frame a fade step may count. A load hitch would otherwise skip the fade in.
        private const float MaxFadeStep = 1f / 30f;

        [Header("References")]
        [Tooltip("CanvasGroup on the full-screen black Image. Alpha 1 = black.")]
        [SerializeField] private CanvasGroup _fader;

        [Header("Timing (seconds, unscaled)")]
        [SerializeField, Min(0f)] private float _fadeOutDuration = 0.35f;
        [SerializeField, Min(0f)] private float _fadeInDuration = 0.35f;

        public bool IsTransitioning { get; private set; }

        private void Awake()
        {
            if (_fader == null)
            {
                Debug.LogError($"{nameof(SceneService)} needs a Fader (CanvasGroup).", this);
                enabled = false;
            }
        }

        public void LoadScene(string scene)
        {
            if (!enabled)
            {
                return;
            }

            if (IsTransitioning)
            {
                Debug.LogWarning($"{nameof(SceneService)}: already loading a scene, ignored '{scene}'.", this);
                return;
            }

            StartCoroutine(TransitionRoutine(scene));
        }

        public void ReloadActiveScene()
        {
            LoadScene(SceneManager.GetActiveScene().path);
        }

        private IEnumerator TransitionRoutine(string scene)
        {
            IsTransitioning = true;
            _fader.blocksRaycasts = true; // Swallow UI clicks while the screen is dark.

            yield return Fade(1f, _fadeOutDuration);

            AsyncOperation load = StartLoad(scene);
            if (load == null)
            {
                Debug.LogError($"{nameof(SceneService)}: cannot load '{scene}'. Is it in File → Build Profiles → Scene List?", this);
            }
            else
            {
                while (!load.isDone)
                {
                    yield return null;
                }

                // One frame for the new scene's Awake / Start and first render, still behind black.
                yield return null;
            }

            yield return Fade(0f, _fadeInDuration);

            _fader.blocksRaycasts = false;
            IsTransitioning = false;
        }

        private IEnumerator Fade(float target, float duration)
        {
            float start = _fader.alpha;
            if (Mathf.Approximately(start, target))
            {
                yield break;
            }

            float t = 0f;
            while (t < 1f)
            {
                t = duration > 0f ? t + Mathf.Min(Time.unscaledDeltaTime, MaxFadeStep) / duration : 1f;
                _fader.alpha = Mathf.Lerp(start, target, t);
                yield return null;
            }
        }

        private static AsyncOperation StartLoad(string scene)
        {
#if UNITY_EDITOR
            // In the Editor, an asset path can load any scene, even one not in the build
            // (Sandbox scenes). Used when pressing Play in such a scene.
            if (scene.EndsWith(".unity"))
            {
                return EditorSceneManager.LoadSceneAsyncInPlayMode(scene, new LoadSceneParameters(LoadSceneMode.Single));
            }
#endif
            return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
        }
    }
}
