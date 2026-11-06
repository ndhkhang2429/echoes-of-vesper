using EchoGame.UI.Menu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// The CONTROLS screen (task 2.16): a list of every key and what it does, shared by the pause menu
    /// and the main menu. BuildControls is used by both builders. The menu EchoGame → UI → Add Controls Screen
    /// adds the screen and a CONTROLS row to the existing PauseMenu prefab and MainMenu scene without
    /// rebuilding them, so references set by hand (the pause menu's Journal, the main menu's scene objects) stay.
    /// </summary>
    internal static class ControlsScreenBuilder
    {
        private const string BuilderName = "Add Controls Screen";
        private const string PauseMenuPath = "Assets/_Project/Prefabs/UI/PauseMenu.prefab";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string ScreenName = "Controls";
        private const string RowName = "Controls";

        private static readonly Vector2 PanelSize = new Vector2(248f, 148f);
        private const float KeyColumnX = 8f;
        private const float KeyColumnWidth = 84f;
        private const float ActionColumnX = 96f;

        // Key, then what it does. Plain ASCII: the Tiny5 font has no arrow glyphs.
        private static readonly string[,] Rows =
        {
            { "A D / ARROWS", "MOVE" },
            { "SPACE", "JUMP (HOLD TO JUMP HIGHER)" },
            { "E", "USE LEVER / READ TERMINAL" },
            { "F", "END RUN: IT BECOMES AN ECHO" },
            { "Q", "ERASE THE NEWEST ECHO" },
            { "R", "RESTART LEVEL, NO ECHOES" },
            { "J / TAB", "JOURNAL" },
            { "ESC", "PAUSE" },
        };

        /// <summary>Builds the screen under <paramref name="frame"/> (the 384 × 216 game frame) with ControlsMenu wired.</summary>
        public static ControlsMenu BuildControls(Transform frame, TMP_FontAsset font, Cues cues, bool hasDim)
        {
            MenuScreen screen = CreateScreen(ScreenName, frame, hasDim);
            RectTransform panel = CreatePanel("Panel", screen.transform, PanelSize);
            CreateHeader(panel, font, "CONTROLS");

            const float top = -26f;
            int count = Rows.GetLength(0);
            for (int i = 0; i < count; i++)
            {
                float y = top - i * LineHeight;
                AddText(CreateRect("Key" + i, panel, TopLeft, TopLeft, new Vector2(KeyColumnX, y), new Vector2(KeyColumnWidth, LineHeight)),
                    font, AccentColor, TextAlignmentOptions.TopLeft, Rows[i, 0]);
                AddText(CreateRect("Action" + i, panel, TopLeft, TopLeft, new Vector2(ActionColumnX, y),
                        new Vector2(PanelSize.x - ActionColumnX - Padding, LineHeight)),
                    font, TextColor, TextAlignmentOptions.TopLeft, Rows[i, 1]);
            }

            MenuRow back = CreateButtonRow("Back", panel, new Vector2(KeyColumnX, top - count * LineHeight - 6f), 60f, font, "BACK", cues, out _);
            LinkVertical(back.AsSelectable());
            AddText(CreateRect("Footer", panel, BottomCentre, BottomCentre, new Vector2(0f, 5f), new Vector2(PanelSize.x - 16f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.Top, "ESC  BACK");
            SetFirstRow(screen, back);

            var controls = screen.gameObject.AddComponent<ControlsMenu>();
            var controlsObject = new SerializedObject(controls);
            controlsObject.FindProperty("_screen").objectReferenceValue = screen;
            controlsObject.FindProperty("_backButton").objectReferenceValue = back.GetComponent<Button>();
            controlsObject.ApplyModifiedPropertiesWithoutUndo();
            return controls;
        }

        /// <summary>Wires the row and the screen into a PauseMenuPresenter or MainMenuPresenter.</summary>
        public static void Wire(Object presenter, MenuRow row, ControlsMenu controls)
        {
            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_controlsButton").objectReferenceValue = row.GetComponent<Button>();
            presenterObject.FindProperty("_controls").objectReferenceValue = controls;
            presenterObject.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("EchoGame/UI/Add Controls Screen")]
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
            string pause = AddToPauseMenu(font, cues);
            string main = AddToMainMenu(font, cues);
            Debug.Log($"{BuilderName}: {pause} {main}");
            EditorUtility.DisplayDialog(BuilderName, pause + "\n" + main, "OK");
        }

        private static string AddToPauseMenu(TMP_FontAsset font, Cues cues)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PauseMenuPath) == null)
            {
                return PauseMenuPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PauseMenuPath);
            try
            {
                var presenter = root.GetComponent<PauseMenuPresenter>();
                Transform frame = root.transform.Find("Frame");
                var panel = root.transform.Find("Frame/Main/Panel") as RectTransform;
                if (presenter == null || frame == null || panel == null)
                {
                    return "PauseMenu: layout not recognised, rebuild it with EchoGame → UI → Build Pause Menu Prefab.";
                }

                if (panel.Find(RowName) != null)
                {
                    return "PauseMenu already has CONTROLS.";
                }

                Selectable resume = Row(panel, "Resume");
                Selectable journal = Row(panel, "Journal");
                Selectable settings = Row(panel, "Settings");
                Selectable mainMenu = Row(panel, "MainMenu");
                if (resume == null || journal == null || settings == null || mainMenu == null)
                {
                    return "PauseMenu: rows not found, rebuild it with EchoGame → UI → Build Pause Menu Prefab.";
                }

                // The panel is centred, so growing it moves its top up; the rows hang from the top and move with it.
                panel.sizeDelta += new Vector2(0f, RowStep);
                var mainMenuRect = (RectTransform)mainMenu.transform;
                Vector2 rowPosition = mainMenuRect.anchoredPosition;
                mainMenuRect.anchoredPosition = rowPosition - new Vector2(0f, RowStep);
                MenuRow row = CreateButtonRow(RowName, panel, rowPosition, mainMenuRect.sizeDelta.x, font, "CONTROLS", cues, out _);
                row.transform.SetSiblingIndex(mainMenu.transform.GetSiblingIndex());
                LinkVertical(resume, journal, settings, row.AsSelectable(), mainMenu);

                ControlsMenu controls = BuildControls(frame, font, cues, false);
                Wire(presenter, row, controls);
                PrefabUtility.SaveAsPrefabAsset(root, PauseMenuPath);
                return "PauseMenu: CONTROLS added.";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static string AddToMainMenu(TMP_FontAsset font, Cues cues)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath) == null)
            {
                return MainMenuScenePath + " not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            MainMenuPresenter presenter = Object.FindFirstObjectByType<MainMenuPresenter>();
            Transform frame = presenter != null ? presenter.transform.Find("Frame") : null;
            Transform title = frame != null ? frame.Find("TitleMenu") : null;
            if (title == null)
            {
                return "MainMenu: layout not recognised, rebuild it with EchoGame → UI → Build Main Menu Scene.";
            }

            if (title.Find(RowName) != null)
            {
                return "MainMenu already has CONTROLS.";
            }

            Selectable play = Row(title, "Play");
            Selectable levels = Row(title, "Levels");
            Selectable journal = Row(title, "Journal");
            Selectable settings = Row(title, "Settings");
            Selectable quit = Row(title, "Quit");
            if (play == null || levels == null || journal == null || settings == null || quit == null)
            {
                return "MainMenu: rows not found, rebuild it with EchoGame → UI → Build Main Menu Scene.";
            }

            var quitRect = (RectTransform)quit.transform;
            Vector2 rowPosition = quitRect.anchoredPosition;
            quitRect.anchoredPosition = rowPosition - new Vector2(0f, RowStep);
            MenuRow row = CreateButtonRow(RowName, title, rowPosition, quitRect.sizeDelta.x, font, "CONTROLS", cues, out _);
            row.transform.SetSiblingIndex(quit.transform.GetSiblingIndex());
            LinkVertical(play, levels, journal, settings, row.AsSelectable(), quit);

            ControlsMenu controls = BuildControls(frame, font, cues, true);
            Wire(presenter, row, controls);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "MainMenu: CONTROLS added.";
        }

        private static Selectable Row(Transform parent, string name)
        {
            Transform row = parent.Find(name);
            return row != null ? row.GetComponent<Selectable>() : null;
        }
    }
}
