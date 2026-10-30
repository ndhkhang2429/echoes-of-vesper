using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Core.Settings;
using UnityEngine;

namespace EchoGame.Core.Boot
{
    /// <summary>
    /// First thing that runs in the game (Boot scene). Keeps the Services object alive across
    /// scenes, registers the global services in the ServiceLocator (scene, audio, save), applies the saved
    /// settings (volumes, fullscreen), then loads the first scene (the main menu).
    /// The save is plain C# (JsonSaveService), created and loaded here, before any level.
    /// In the Editor, Play from any scene comes through here (see PlayFromBoot) and the
    /// scene that was open is loaded instead of the first scene.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class Bootstrapper : MonoBehaviour
    {
        /// <summary>SessionState key the Editor uses to ask Boot to load a given scene path.</summary>
        public const string EditorStartSceneKey = "EchoGame.EditorStartScene";

        [Header("Services")]
        [SerializeField] private SceneService _sceneService;
        [SerializeField] private AudioService _audioService;

        [Header("Flow")]
        [Tooltip("Scene loaded after boot, by name.")]
        [SerializeField] private string _firstScene = "MainMenu";

        private JsonSaveService _saveService;
        private bool _isOriginal;

        private void Awake()
        {
            // Booted already (Boot loaded a second time): keep the running services.
            if (ServiceLocator.TryGet(out ISceneService _))
            {
                Destroy(gameObject);
                return;
            }

            if (_sceneService == null || _audioService == null)
            {
                Debug.LogError($"{nameof(Bootstrapper)} needs a Scene Service and an Audio Service.", this);
                enabled = false;
                return;
            }

            _isOriginal = true;
            DontDestroyOnLoad(gameObject); // Must be a root object.
            ServiceLocator.Register<ISceneService>(_sceneService);
            ServiceLocator.Register<IAudioService>(_audioService);
            _saveService = new JsonSaveService(Application.persistentDataPath);
            ServiceLocator.Register<ISaveService>(_saveService);
        }

        private void Start()
        {
            if (!_isOriginal)
            {
                return;
            }

            // In Start, not Awake: the Audio Mixer ignores volume changes made during Awake.
            GameSettings.Apply(_saveService.Data.Settings, _audioService);
            _sceneService.LoadScene(ResolveFirstScene());
        }

        private void OnDestroy()
        {
            if (_isOriginal)
            {
                ServiceLocator.Unregister<ISceneService>(_sceneService);
                ServiceLocator.Unregister<IAudioService>(_audioService);
                ServiceLocator.Unregister<ISaveService>(_saveService);
            }
        }

        private string ResolveFirstScene()
        {
#if UNITY_EDITOR
            string requested = UnityEditor.SessionState.GetString(EditorStartSceneKey, string.Empty);
            if (!string.IsNullOrEmpty(requested))
            {
                return requested;
            }
#endif
            return _firstScene;
        }
    }
}
