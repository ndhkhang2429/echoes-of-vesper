using EchoGame.UI.Ending;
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
    /// The CREDITS screen (task 4.4). The menu EchoGame → UI → Add Credits Screen:
    /// 1. creates Data/UI/Credits.asset (the text, from 05_Assets section 8) and Data/UI/CreditsRequest.asset if missing;
    /// 2. adds a CREDITS row (above QUIT) and the rolling credits screen to the existing MainMenu scene, without
    ///    rebuilding it, so references set by hand stay;
    /// 3. sets the Credits Request on the ending card in Level_3-F, so the credits roll after THE END.
    /// Objects are found by component type, not by name (lesson from 4.3: a name like "Back" is used twice).
    /// Running it again changes nothing that is already there; the text lives in the Credits asset.
    /// </summary>
    internal static class CreditsScreenBuilder
    {
        private const string BuilderName = "Add Credits Screen";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string FinaleScenePath = "Assets/_Project/Scenes/Levels/Level_3-F.unity";
        private const string DataFolder = "Assets/_Project/Data/UI";
        public const string CreditsPath = DataFolder + "/Credits.asset";
        public const string CreditsRequestPath = DataFolder + "/CreditsRequest.asset";
        private const string ScreenName = "Credits";
        private const string RowName = "Credits";

        private static readonly Vector2 PanelSize = new Vector2(264f, 192f);
        private const float WindowTop = -24f;
        private const float WindowHeight = 140f;
        private const float WindowInset = 8f;
        private const float TextInset = 4f;

        /// <summary>Builds the screen under <paramref name="frame"/> (the 384 × 216 game frame) with CreditsMenu wired.</summary>
        public static CreditsMenu BuildCredits(Transform frame, TMP_FontAsset font, Cues cues, bool hasDim, CreditsSO credits)
        {
            MenuScreen screen = CreateScreen(ScreenName, frame, hasDim);
            RectTransform panel = CreatePanel("Panel", screen.transform, PanelSize);
            CreateHeader(panel, font, "CREDITS");

            float windowWidth = PanelSize.x - 2f * WindowInset;
            RectTransform window = CreateRect("Window", panel, TopLeft, TopLeft, new Vector2(WindowInset, WindowTop),
                new Vector2(windowWidth, WindowHeight));
            window.gameObject.AddComponent<RectMask2D>();
            var top = new Vector2(0.5f, 1f);
            TMP_Text text = AddText(CreateRect("Text", window, top, top, Vector2.zero, new Vector2(windowWidth - 2f * TextInset, WindowHeight)),
                font, TextColor, TextAlignmentOptions.Top, "CREDITS");
            text.textWrappingMode = TextWrappingModes.Normal;
            text.richText = true;

            MenuRow back = CreateButtonRow("Back", panel, new Vector2(WindowInset, -(PanelSize.y - 15f)), 60f, font, "BACK", cues, out _);
            LinkVertical(back.AsSelectable());
            AddText(CreateRect("Footer", panel, BottomRight, BottomRight, new Vector2(-Padding, 5f), new Vector2(120f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopRight, "ESC  BACK");
            SetFirstRow(screen, back);

            var menu = screen.gameObject.AddComponent<CreditsMenu>();
            var menuObject = new SerializedObject(menu);
            menuObject.FindProperty("_screen").objectReferenceValue = screen;
            menuObject.FindProperty("_backButton").objectReferenceValue = back.GetComponent<Button>();
            menuObject.FindProperty("_credits").objectReferenceValue = credits;
            menuObject.FindProperty("_window").objectReferenceValue = window;
            menuObject.FindProperty("_text").objectReferenceValue = text;
            menuObject.FindProperty("_headingColor").colorValue = AccentColor;
            menuObject.ApplyModifiedPropertiesWithoutUndo();
            return menu;
        }

        /// <summary>Wires the row, the screen and the request into a MainMenuPresenter.</summary>
        public static void Wire(MainMenuPresenter presenter, MenuRow row, CreditsMenu credits, CreditsRequestSO request)
        {
            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_creditsButton").objectReferenceValue = row.GetComponent<Button>();
            presenterObject.FindProperty("_credits").objectReferenceValue = credits;
            presenterObject.FindProperty("_creditsRequest").objectReferenceValue = request;
            presenterObject.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Loads Data/UI/Credits.asset, or creates it with the default credits.</summary>
        public static CreditsSO LoadOrCreateCredits()
        {
            var credits = AssetDatabase.LoadAssetAtPath<CreditsSO>(CreditsPath);
            if (credits != null)
            {
                return credits;
            }

            EnsureFolder();
            credits = ScriptableObject.CreateInstance<CreditsSO>();
            credits.SetSections(DefaultSections());
            AssetDatabase.CreateAsset(credits, CreditsPath);
            AssetDatabase.SaveAssets();
            return credits;
        }

        /// <summary>Loads Data/UI/CreditsRequest.asset, or creates it.</summary>
        public static CreditsRequestSO LoadOrCreateRequest()
        {
            var request = AssetDatabase.LoadAssetAtPath<CreditsRequestSO>(CreditsRequestPath);
            if (request != null)
            {
                return request;
            }

            EnsureFolder();
            request = ScriptableObject.CreateInstance<CreditsRequestSO>();
            AssetDatabase.CreateAsset(request, CreditsRequestPath);
            AssetDatabase.SaveAssets();
            return request;
        }

        [MenuItem("EchoGame/UI/Add Credits Screen")]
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
            CreditsSO credits = LoadOrCreateCredits();
            CreditsRequestSO request = LoadOrCreateRequest();
            string main = AddToMainMenu(font, cues, credits, request);
            string finale = WireEnding(request);
            string report = "Data/UI: Credits and CreditsRequest ready.\n" + main + "\n" + finale;
            Debug.Log($"{BuilderName}: {report}");
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        private static string AddToMainMenu(TMP_FontAsset font, Cues cues, CreditsSO credits, CreditsRequestSO request)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath) == null)
            {
                return MainMenuScenePath + " not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            // Opening a scene unloads assets that nothing references yet, so a Credits asset created a moment ago
            // would be wired as empty (same as AmbientTrafficInstaller). Load both again by path.
            credits = AssetDatabase.LoadAssetAtPath<CreditsSO>(CreditsPath);
            request = AssetDatabase.LoadAssetAtPath<CreditsRequestSO>(CreditsRequestPath);
            MainMenuPresenter presenter = Object.FindFirstObjectByType<MainMenuPresenter>();
            if (presenter == null)
            {
                return "MainMenu: no MainMenuPresenter in the scene.";
            }

            CreditsMenu existing = presenter.GetComponentInChildren<CreditsMenu>(true);
            if (existing != null)
            {
                // Running again fills empty slots (e.g. a Credits asset lost by the first run).
                var existingObject = new SerializedObject(existing);
                SerializedProperty creditsProperty = existingObject.FindProperty("_credits");
                var presenterCheck = new SerializedObject(presenter);
                SerializedProperty requestProperty = presenterCheck.FindProperty("_creditsRequest");
                if (creditsProperty.objectReferenceValue != null && requestProperty.objectReferenceValue != null)
                {
                    return "MainMenu already has CREDITS.";
                }

                creditsProperty.objectReferenceValue = credits;
                existingObject.ApplyModifiedPropertiesWithoutUndo();
                requestProperty.objectReferenceValue = request;
                presenterCheck.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                return "MainMenu already had CREDITS: empty Credits / Credits Request slots filled.";
            }

            // The title screen and its rows come from the presenter's own references, not from object names.
            var presenterObject = new SerializedObject(presenter);
            var title = presenterObject.FindProperty("_titleScreen").objectReferenceValue as MenuScreen;
            var quit = presenterObject.FindProperty("_quitButton").objectReferenceValue as Button;
            if (title == null || quit == null || quit.transform.parent != title.transform)
            {
                return "MainMenu: title screen or QUIT row not found, rebuild it with EchoGame → UI → Build Main Menu Scene.";
            }

            Transform frame = title.transform.parent;
            Selectable[] rows = TitleRows(title, out int quitIndex, quit);
            if (quitIndex < 0)
            {
                return "MainMenu: QUIT is not a menu row, rebuild it with EchoGame → UI → Build Main Menu Scene.";
            }

            var quitRect = (RectTransform)quit.transform;
            Vector2 rowPosition = quitRect.anchoredPosition;
            quitRect.anchoredPosition = rowPosition - new Vector2(0f, RowStep);
            MenuRow row = CreateButtonRow(RowName, title.transform, rowPosition, quitRect.sizeDelta.x, font, "CREDITS", cues, out _);
            row.transform.SetSiblingIndex(quit.transform.GetSiblingIndex());

            // Up / Down order: every row above QUIT, then CREDITS, then QUIT.
            var order = new Selectable[rows.Length + 1];
            for (int i = 0, j = 0; i < rows.Length; i++, j++)
            {
                if (i == quitIndex)
                {
                    order[j++] = row.AsSelectable();
                }

                order[j] = rows[i];
            }

            LinkVertical(order);

            CreditsMenu menu = BuildCredits(frame, font, cues, true, credits);
            Wire(presenter, row, menu, request);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "MainMenu: CREDITS row and screen added.";
        }

        // The title's rows (direct children with a Button, top to bottom), and where QUIT is among them.
        private static Selectable[] TitleRows(MenuScreen title, out int quitIndex, Button quit)
        {
            var list = new System.Collections.Generic.List<Selectable>();
            foreach (Transform child in title.transform)
            {
                var button = child.GetComponent<Button>();
                if (button != null && child.GetComponent<MenuRow>() != null)
                {
                    list.Add(button);
                }
            }

            list.Sort((a, b) => ((RectTransform)b.transform).anchoredPosition.y.CompareTo(((RectTransform)a.transform).anchoredPosition.y));
            quitIndex = list.IndexOf(quit);
            return list.ToArray();
        }

        private static string WireEnding(CreditsRequestSO request)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(FinaleScenePath) == null)
            {
                return FinaleScenePath + " not found, the credits will not roll after the ending.";
            }

            Scene scene = EditorSceneManager.OpenScene(FinaleScenePath, OpenSceneMode.Single);
            request = AssetDatabase.LoadAssetAtPath<CreditsRequestSO>(CreditsRequestPath);
            EndingCardPresenter card = Object.FindFirstObjectByType<EndingCardPresenter>(FindObjectsInactive.Include);
            if (card == null)
            {
                return "Level_3-F: no EndingCardPresenter, rebuild the ending with its builder.";
            }

            var cardObject = new SerializedObject(card);
            SerializedProperty property = cardObject.FindProperty("_creditsRequest");
            if (property.objectReferenceValue == request)
            {
                return "Level_3-F: ending card already opens the credits.";
            }

            property.objectReferenceValue = request;
            cardObject.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "Level_3-F: ending card now opens the credits after THE END.";
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(DataFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Data", "UI");
            }
        }

        // 05_Assets section 8, in simple English. Tiny5 has lower case; plain ASCII plus the em dash.
        private static CreditsSection[] DefaultSections()
        {
            return new[]
            {
                Section("ECHOES OF VESPER", "A game by Hoang Khang"),
                Section("DESIGN, CODE AND LEVELS", "Hoang Khang"),
                Section("ART", "\"Warped City\" and \"Warped City 2\"\nby Luis Zuno (ansimuz) — CC0\nExtra sprites and effects made for this game"),
                Section("MUSIC",
                    "\"Lost and Faltering\" by Eric Matyas\nwww.soundimage.org — CC BY\n\n"
                    + "\"Observation\" and \"Reunion\"\nfrom \"Ambient Synths\" by Robot Meadows\n\n"
                    + "Music from \"Warped City 2\"\nby Luis Zuno (ansimuz) — CC0"),
                Section("SOUND EFFECTS", "Made for this game"),
                Section("FONTS", "\"Silkscreen\" by Jason Kottke\n\"Tiny5\" by Gissio\nSIL Open Font License 1.1"),
                Section("MADE WITH", "Unity"),
                Section(string.Empty, "Thank you for playing."),
            };
        }

        private static CreditsSection Section(string heading, string lines)
        {
            return new CreditsSection { Heading = heading, Lines = lines };
        }
    }
}
