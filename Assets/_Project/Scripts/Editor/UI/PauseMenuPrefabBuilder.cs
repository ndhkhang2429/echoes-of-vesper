using EchoGame.Core.Events;
using EchoGame.Gameplay.Input;
using EchoGame.UI.Menu;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Builds Prefabs/UI/PauseMenu.prefab in one click (menu EchoGame → UI → Build Pause Menu Prefab):
    /// an overlay canvas above the dialogue box with a dimmed backdrop, the pause panel (Resume, Journal,
    /// Settings, Controls, Main Menu) and the settings screen, every reference wired except the level's Journal.
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class PauseMenuPrefabBuilder
    {
        private const string BuilderName = "Build Pause Menu Prefab";
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/PauseMenu.prefab";

        // Above the HUD (10) and the dialogue box (20), below the journal (30) it can open, and the Boot fade (1000).
        private const int CanvasSortOrder = 25;
        private static readonly Vector2 PanelSize = new Vector2(112f, 96f);

        [MenuItem("EchoGame/UI/Build Pause Menu Prefab")]
        private static void Build()
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            if (font == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing file. Needed: a TextMeshPro Font Asset inside " + TinyFontFolder, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog(BuilderName,
                    "PauseMenu.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
            {
                return;
            }

            GameObject root = BuildHierarchy(font);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool isSaved);
            Object.DestroyImmediate(root);

            if (!isSaved)
            {
                Debug.LogError($"Could not save {PrefabPath}.");
                return;
            }

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"Built {PrefabPath}. Put it inside LevelRig (next to Journal) and set its Journal.", prefab);
        }

        private static GameObject BuildHierarchy(TMP_FontAsset font)
        {
            Cues cues = Cues.Load(BuilderName);
            GameObject root = CreateCanvas("PauseMenu", CanvasSortOrder);
            var presenter = root.AddComponent<PauseMenuPresenter>();

            // Backdrop dims the whole screen, windowbox bars too.
            RectTransform backdrop = CreateStretch("Backdrop", root.transform, 0f, 0f, 0f, 0f);
            var backdropGroup = backdrop.gameObject.AddComponent<CanvasGroup>();
            backdropGroup.alpha = 0f;
            backdropGroup.interactable = false;
            backdropGroup.blocksRaycasts = false;
            CreateImage(backdrop, DimColor, true);

            RectTransform frame = CreateFrame("Frame", root.transform);
            MenuScreen main = CreateScreen("Main", frame, false);
            RectTransform panel = CreatePanel("Panel", main.transform, PanelSize);
            CreateHeader(panel, font, "PAUSED");

            const float rowX = 8f;
            const float top = -26f;
            float width = PanelSize.x - 2f * rowX;
            MenuRow resume = CreateButtonRow("Resume", panel, new Vector2(rowX, top), width, font, "RESUME", cues, out _);
            MenuRow journal = CreateButtonRow("Journal", panel, new Vector2(rowX, top - RowStep), width, font, "JOURNAL", cues, out _);
            MenuRow settingsRow = CreateButtonRow("Settings", panel, new Vector2(rowX, top - 2f * RowStep), width, font, "SETTINGS", cues, out _);
            MenuRow controlsRow = CreateButtonRow("Controls", panel, new Vector2(rowX, top - 3f * RowStep), width, font, "CONTROLS", cues, out _);
            MenuRow mainMenu = CreateButtonRow("MainMenu", panel, new Vector2(rowX, top - 4f * RowStep), width, font, "MAIN MENU", cues, out _);
            LinkVertical(resume.AsSelectable(), journal.AsSelectable(), settingsRow.AsSelectable(), controlsRow.AsSelectable(), mainMenu.AsSelectable());
            SetFirstRow(main, resume);

            SettingsMenu settings = BuildSettings(frame, font, cues, false);
            ControlsMenu controls = ControlsScreenBuilder.BuildControls(frame, font, cues, false);

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_inputReader").objectReferenceValue = LoadAsset<InputReaderSO>(InputReaderPath, BuilderName);
            presenterObject.FindProperty("_backdrop").objectReferenceValue = backdropGroup;
            presenterObject.FindProperty("_mainScreen").objectReferenceValue = main;
            presenterObject.FindProperty("_resumeButton").objectReferenceValue = resume.GetComponent<Button>();
            presenterObject.FindProperty("_journalButton").objectReferenceValue = journal.GetComponent<Button>();
            presenterObject.FindProperty("_settingsButton").objectReferenceValue = settingsRow.GetComponent<Button>();
            presenterObject.FindProperty("_mainMenuButton").objectReferenceValue = mainMenu.GetComponent<Button>();
            presenterObject.FindProperty("_settings").objectReferenceValue = settings;
            presenterObject.FindProperty("_journalToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_JournalToggled.asset", BuilderName);
            presenterObject.FindProperty("_pauseToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_PauseToggled.asset", BuilderName);
            presenterObject.FindProperty("_openCue").objectReferenceValue = cues.Confirm;
            presenterObject.FindProperty("_backCue").objectReferenceValue = cues.Back;
            presenterObject.ApplyModifiedPropertiesWithoutUndo();
            ControlsScreenBuilder.Wire(presenter, controlsRow, controls);
            return root;
        }
    }
}
