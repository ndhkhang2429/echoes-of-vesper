using EchoGame.Core.Events;
using EchoGame.Gameplay.Level;
using EchoGame.UI.Menu;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Task 4.3. The menu EchoGame → UI → Add Shake And VSync Settings upgrades what already exists, without
    /// rebuilding it (so later hand edits and the CONTROLS screen stay):
    /// 1. creates the event channel Data/Events/EVT_SettingsChanged if missing;
    /// 2. PauseMenu prefab and MainMenu scene: the SETTINGS panel grows by two rows, SCREEN SHAKE and VSYNC go
    ///    under FULLSCREEN, BACK moves down, up / down navigation is relinked and SettingsMenu is wired;
    /// 3. LevelRig prefab: adds ScreenShakeSetting next to the follow camera's CinemachineImpulseListener.
    /// Safe to run twice: rows that exist are only rewired.
    /// </summary>
    internal static class SettingsRowsBuilder
    {
        private const string BuilderName = "Add Shake And VSync Settings";
        private const string PauseMenuPath = "Assets/_Project/Prefabs/UI/PauseMenu.prefab";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string LevelRigPath = "Assets/_Project/Prefabs/Level/LevelRig.prefab";
        private const string ShakeRowName = "ScreenShake";
        private const string VSyncRowName = "VSync";

        [MenuItem("EchoGame/UI/Add Shake And VSync Settings")]
        private static void AddToExisting()
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            if (font == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing file. Needed: a TextMeshPro Font Asset inside " + TinyFontFolder, "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Cues cues = Cues.Load(BuilderName);
            VoidEventChannelSO settingsChanged = EnsureEventChannel(out string eventReport);
            string pause = AddToPauseMenu(font, cues, settingsChanged);
            string main = AddToMainMenu(font, cues, settingsChanged);
            string rig = AddToLevelRig(settingsChanged);
            string report = eventReport + "\n" + pause + "\n" + main + "\n" + rig;
            Debug.Log($"{BuilderName}:\n{report}");
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        private static VoidEventChannelSO EnsureEventChannel(out string report)
        {
            var channel = AssetDatabase.LoadAssetAtPath<VoidEventChannelSO>(SettingsChangedPath);
            if (channel != null)
            {
                report = "EVT_SettingsChanged already exists.";
                return channel;
            }

            channel = ScriptableObject.CreateInstance<VoidEventChannelSO>();
            var channelObject = new SerializedObject(channel);
            channelObject.FindProperty("_description").stringValue =
                "Raised by SettingsMenu after any setting changes. ScreenShakeSetting listens.";
            channelObject.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(channel, SettingsChangedPath);
            AssetDatabase.SaveAssets();
            report = "EVT_SettingsChanged created.";
            return channel;
        }

        private static string AddToPauseMenu(TMP_FontAsset font, Cues cues, VoidEventChannelSO settingsChanged)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PauseMenuPath) == null)
            {
                return PauseMenuPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PauseMenuPath);
            try
            {
                Transform screen = root.transform.Find("Frame/Settings");
                string result = Upgrade("PauseMenu", screen, font, cues, settingsChanged);
                PrefabUtility.SaveAsPrefabAsset(root, PauseMenuPath);
                return result;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static string AddToMainMenu(TMP_FontAsset font, Cues cues, VoidEventChannelSO settingsChanged)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath) == null)
            {
                return MainMenuScenePath + " not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            MainMenuPresenter presenter = Object.FindFirstObjectByType<MainMenuPresenter>();
            Transform screen = presenter != null ? presenter.transform.Find("Frame/Settings") : null;
            string result = Upgrade("MainMenu", screen, font, cues, settingsChanged);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return result;
        }

        private static string AddToLevelRig(VoidEventChannelSO settingsChanged)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(LevelRigPath) == null)
            {
                return LevelRigPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(LevelRigPath);
            try
            {
                var listener = root.GetComponentInChildren<CinemachineImpulseListener>(true);
                if (listener == null)
                {
                    return "LevelRig: no CinemachineImpulseListener found (it should be on FollowCamera).";
                }

                var setting = listener.GetComponent<ScreenShakeSetting>();
                bool isNew = setting == null;
                if (isNew)
                {
                    setting = listener.gameObject.AddComponent<ScreenShakeSetting>();
                }

                var settingObject = new SerializedObject(setting);
                settingObject.FindProperty("_settingsChanged").objectReferenceValue = settingsChanged;
                settingObject.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, LevelRigPath);
                return isNew
                    ? $"LevelRig: ScreenShakeSetting added to {listener.gameObject.name}."
                    : $"LevelRig: ScreenShakeSetting on {listener.gameObject.name} rewired.";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Adds the two rows to one settings screen (the object holding SettingsMenu, with a Panel child).</summary>
        private static string Upgrade(string where, Transform screen, TMP_FontAsset font, Cues cues, VoidEventChannelSO settingsChanged)
        {
            var settings = screen != null ? screen.GetComponent<SettingsMenu>() : null;
            var panel = screen != null ? screen.Find("Panel") as RectTransform : null;
            if (settings == null || panel == null)
            {
                return where + ": settings screen not recognised.";
            }

            Selectable music = Row(panel, "Music");
            Selectable sound = Row(panel, "Sound");
            Selectable fullscreen = Row(panel, "Fullscreen");
            Selectable back = Row(panel, "Back");
            if (music == null || sound == null || fullscreen == null || back == null)
            {
                return where + ": settings rows not found.";
            }

            Transform existingShake = panel.Find(ShakeRowName);
            Transform existingVSync = panel.Find(VSyncRowName);
            if (existingShake != null && existingVSync != null)
            {
                MenuRow oldShake = existingShake.GetComponent<MenuRow>();
                MenuRow oldVSync = existingVSync.GetComponent<MenuRow>();
                WireSettingsToggles(settings, oldShake, ValueText(existingShake), oldVSync, ValueText(existingVSync), settingsChanged);
                return where + ": SCREEN SHAKE and VSYNC already there, rewired.";
            }

            // The panel is centred, so growing it moves its top up; rows hang from the top and move with it.
            const float step = SettingsRowStep;
            panel.sizeDelta += new Vector2(0f, 2f * step);
            var backRect = (RectTransform)back.transform;
            backRect.anchoredPosition -= new Vector2(0f, 2f * step);

            var fullscreenRect = (RectTransform)fullscreen.transform;
            Vector2 start = fullscreenRect.anchoredPosition;
            float width = fullscreenRect.sizeDelta.x;
            MenuRow shake = CreateToggleRow(ShakeRowName, panel, start - new Vector2(0f, step), width, font, "SCREEN SHAKE", cues,
                out TMP_Text shakeValue);
            MenuRow vSync = CreateToggleRow(VSyncRowName, panel, start - new Vector2(0f, 2f * step), width, font, "VSYNC", cues,
                out TMP_Text vSyncValue);
            int backIndex = back.transform.GetSiblingIndex();
            shake.transform.SetSiblingIndex(backIndex);
            vSync.transform.SetSiblingIndex(backIndex + 1);

            LinkVertical(music, sound, fullscreen, shake.AsSelectable(), vSync.AsSelectable(), back);
            WireSettingsToggles(settings, shake, shakeValue, vSync, vSyncValue, settingsChanged);
            return where + ": SCREEN SHAKE and VSYNC added.";
        }

        // Looks at every child with the name: the panel's background image is also called "Back",
        // so Transform.Find("Back") would return that instead of the BACK row.
        private static Selectable Row(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == name && child.TryGetComponent(out Selectable selectable))
                {
                    return selectable;
                }
            }

            return null;
        }

        private static TMP_Text ValueText(Transform row)
        {
            Transform value = row.Find("Value");
            return value != null ? value.GetComponent<TMP_Text>() : null;
        }
    }
}
