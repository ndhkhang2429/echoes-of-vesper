using EchoGame.Core.Boot;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Editor.Boot
{
    /// <summary>
    /// Makes Play in any scene start from the Boot scene, so global services (scene loading,
    /// later audio and save) exist exactly as in a build. The scene that was open is passed to
    /// the Bootstrapper through SessionState, and Boot loads it right after starting.
    /// Toggle with EchoGame → Play From Boot (on by default, remembered per machine).
    /// </summary>
    [InitializeOnLoad]
    public static class PlayFromBoot
    {
        private const string MenuPath = "EchoGame/Play From Boot";
        private const string EnabledPrefKey = "EchoGame.PlayFromBoot";
        private const string BootScenePath = "Assets/_Project/Scenes/Boot.unity";

        static PlayFromBoot()
        {
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
            // Asset loading is not safe inside an InitializeOnLoad constructor; wait one editor tick.
            EditorApplication.delayCall += ApplyStartScene;
        }

        private static bool IsEnabled
        {
            get => EditorPrefs.GetBool(EnabledPrefKey, true);
            set => EditorPrefs.SetBool(EnabledPrefKey, value);
        }

        [MenuItem(MenuPath, priority = 0)]
        private static void Toggle()
        {
            IsEnabled = !IsEnabled;
            ApplyStartScene();
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateToggle()
        {
            Menu.SetChecked(MenuPath, IsEnabled);
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        private static void ApplyStartScene()
        {
            if (!IsEnabled)
            {
                EditorSceneManager.playModeStartScene = null;
                return;
            }

            var boot = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath);
            if (boot == null)
            {
                Debug.LogWarning($"{nameof(PlayFromBoot)}: no Boot scene at {BootScenePath}. Play starts from the open scene.");
            }

            EditorSceneManager.playModeStartScene = boot;
        }

        private static void HandlePlayModeStateChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode)
            {
                return;
            }

            ApplyStartScene();
            if (!IsEnabled)
            {
                SessionState.EraseString(Bootstrapper.EditorStartSceneKey);
                return;
            }

            // Boot loads the open scene from disk, so unsaved edits would be missing in Play mode.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorApplication.isPlaying = false; // Cancel pressed: stay in Edit mode.
                return;
            }

            // Empty = no request: Boot loads its First Scene (Play in Boot itself, or an unsaved new scene).
            string openScene = SceneManager.GetActiveScene().path;
            SessionState.SetString(Bootstrapper.EditorStartSceneKey, openScene == BootScenePath ? string.Empty : openScene);
        }
    }
}
