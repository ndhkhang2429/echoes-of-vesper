using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Journal;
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
    /// Builds Scenes/MainMenu.unity in one click (menu EchoGame → UI → Build Main Menu Scene): a camera, the
    /// menu canvas (drifting Undercity backdrop, title, New Game / Continue, Levels, Journal, Settings, Controls, Credits, Quit),
    /// the level select and settings screens, and a Journal prefab, every reference wired. Adds the scene to
    /// the Scene List right after Boot. Running it again rebuilds the scene from scratch.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        private const string BuilderName = "Build Main Menu Scene";
        private const string ScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string JournalPrefabPath = "Assets/_Project/Prefabs/UI/Journal.prefab";
        private const string LevelCatalogPath = "Assets/_Project/Data/Levels/LevelCatalog.asset";
        private const string FragmentCatalogPath = "Assets/_Project/Data/Fragments/FragmentCatalog.asset";
        private const string MusicPath = "Assets/_Project/Data/Audio/Cue_Music_Undercity.asset";
        private const string BackgroundFolder = "Assets/ThirdParty/WarpedCity/ENVIRONMENT/background/";

        // Below the dialogue box / journal (30), so the journal opens on top.
        private const int CanvasSortOrder = 10;
        // 20 levels in the whole game (06_Levels, task 3.7b: 3-6 and 3-7 added). The panel shows 14 rows at a time and scrolls.
        private const int LevelRowCount = 20;
        private const int VisibleLevelRows = 14;
        // Image tiles 1:1 in game pixels: sprites are 16 PPU, the canvas reference is 100 PPU.
        private const float PixelsPerUnitMultiplier = 100f / 16f;

        private static readonly Color SkyColor = new Color32(14, 12, 34, 255);
        private static readonly Color ShadeColor = new Color32(4, 4, 12, 110);
        private static readonly Vector2 LevelPanelSize = new Vector2(296f, 184f);

        [MenuItem("EchoGame/UI/Build Main Menu Scene")]
        private static void Build()
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            TMP_FontAsset titleFont = FindFont(TitleFontFolder);
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalogSO>(LevelCatalogPath);
            var journalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(JournalPrefabPath);
            if (font == null || titleFont == null || catalog == null || journalPrefab == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing files. Needed:\n- a TextMeshPro Font Asset inside " + TinyFontFolder
                    + "\n- a TextMeshPro Font Asset inside " + TitleFontFolder + "\n- " + LevelCatalogPath + "\n- " + JournalPrefabPath, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            if (exists && !EditorUtility.DisplayDialog(BuilderName,
                    "MainMenu.unity already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            BuildCanvas(font, titleFont, catalog, journalPrefab);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"Could not save {ScenePath}.");
                return;
            }

            AddToSceneList();
            Debug.Log($"Built {ScenePath} and put it in the Scene List after Boot.", AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath));
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6.75f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraObject.AddComponent<AudioListener>();
        }

        private static void BuildCanvas(TMP_FontAsset font, TMP_FontAsset titleFont, LevelCatalogSO catalog, GameObject journalPrefab)
        {
            Cues cues = Cues.Load(BuilderName);
            GameObject root = CreateCanvas("MainMenu", CanvasSortOrder);
            var presenter = root.AddComponent<MainMenuPresenter>();
            RectTransform frame = CreateFrame("Frame", root.transform);
            frame.gameObject.AddComponent<RectMask2D>();

            BuildBackdrop(root, frame);
            BuildTitle(frame, font, titleFont);

            // Title menu.
            MenuScreen title = CreateScreen("TitleMenu", frame, false);
            const float rowX = 32f;
            const float top = -100f; // 8 rows since task 4.4c (WARDROBE), so the list still clears the hint.
            const float width = 96f;
            MenuRow play = CreateButtonRow("Play", title.transform, new Vector2(rowX, top), width, font, "NEW GAME", cues, out TMP_Text playLabel);
            MenuRow levels = CreateButtonRow("Levels", title.transform, new Vector2(rowX, top - RowStep), width, font, "LEVELS", cues, out _);
            MenuRow wardrobeRow = CreateButtonRow("Wardrobe", title.transform, new Vector2(rowX, top - 2f * RowStep), width, font, "WARDROBE", cues, out _);
            MenuRow journal = CreateButtonRow("Journal", title.transform, new Vector2(rowX, top - 3f * RowStep), width, font, "JOURNAL", cues, out _);
            MenuRow settingsRow = CreateButtonRow("Settings", title.transform, new Vector2(rowX, top - 4f * RowStep), width, font, "SETTINGS", cues, out _);
            MenuRow controlsRow = CreateButtonRow("Controls", title.transform, new Vector2(rowX, top - 5f * RowStep), width, font, "CONTROLS", cues, out _);
            MenuRow creditsRow = CreateButtonRow("Credits", title.transform, new Vector2(rowX, top - 6f * RowStep), width, font, "CREDITS", cues, out _);
            MenuRow quit = CreateButtonRow("Quit", title.transform, new Vector2(rowX, top - 7f * RowStep), width, font, "QUIT", cues, out _);
            LinkVertical(play.AsSelectable(), levels.AsSelectable(), wardrobeRow.AsSelectable(), journal.AsSelectable(), settingsRow.AsSelectable(),
                controlsRow.AsSelectable(), creditsRow.AsSelectable(), quit.AsSelectable());
            SetFirstRow(title, play);
            AddText(CreateRect("Hint", title.transform, BottomRight, BottomRight, new Vector2(-Padding, 6f), new Vector2(200f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopRight, "W/S  MOVE      ENTER  SELECT");

            LevelSelectMenu levelSelect = BuildLevelSelect(frame, font, cues, catalog);
            SettingsMenu settings = BuildSettings(frame, font, cues, true);
            ControlsMenu controls = ControlsScreenBuilder.BuildControls(frame, font, cues, true);
            CreditsMenu credits = CreditsScreenBuilder.BuildCredits(frame, font, cues, true, CreditsScreenBuilder.LoadOrCreateCredits());
            WardrobeMenu wardrobe = WardrobeScreenBuilder.BuildWardrobe(frame, font, cues, true, WardrobeScreenBuilder.LoadCatalog());

            var journalInstance = (GameObject)PrefabUtility.InstantiatePrefab(journalPrefab);
            journalInstance.name = "Journal";

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_inputReader").objectReferenceValue = LoadAsset<InputReaderSO>(InputReaderPath, BuilderName);
            presenterObject.FindProperty("_catalog").objectReferenceValue = catalog;
            presenterObject.FindProperty("_titleScreen").objectReferenceValue = title;
            presenterObject.FindProperty("_playButton").objectReferenceValue = play.GetComponent<Button>();
            presenterObject.FindProperty("_playLabel").objectReferenceValue = playLabel;
            presenterObject.FindProperty("_levelsButton").objectReferenceValue = levels.GetComponent<Button>();
            presenterObject.FindProperty("_journalButton").objectReferenceValue = journal.GetComponent<Button>();
            presenterObject.FindProperty("_settingsButton").objectReferenceValue = settingsRow.GetComponent<Button>();
            presenterObject.FindProperty("_quitButton").objectReferenceValue = quit.GetComponent<Button>();
            presenterObject.FindProperty("_levelSelect").objectReferenceValue = levelSelect;
            presenterObject.FindProperty("_settings").objectReferenceValue = settings;
            presenterObject.FindProperty("_journal").objectReferenceValue = journalInstance.GetComponent<JournalPresenter>();
            presenterObject.FindProperty("_journalToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_JournalToggled.asset", BuilderName);
            presenterObject.FindProperty("_music").objectReferenceValue = LoadAsset<AudioCueSO>(MusicPath, BuilderName);
            presenterObject.FindProperty("_backCue").objectReferenceValue = cues.Back;
            presenterObject.ApplyModifiedPropertiesWithoutUndo();
            ControlsScreenBuilder.Wire(presenter, controlsRow, controls);
            CreditsScreenBuilder.Wire(presenter, creditsRow, credits, CreditsScreenBuilder.LoadOrCreateRequest());
            WardrobeScreenBuilder.Wire(presenter, wardrobeRow, wardrobe);
        }

        // Sky colour, then the three Undercity layers tiled sideways and drifting at different speeds, with flying cars.
        private static void BuildBackdrop(GameObject root, RectTransform frame)
        {
            RectTransform backdrop = CreateStretch("Backdrop", frame, 0f, 0f, 0f, 0f);
            CreateImage(backdrop, SkyColor);

            var layers = new List<(RectTransform rect, float speed, float tile)>();
            AddLayer(backdrop, "Far", "skyline-a.png", new Color32(150, 150, 190, 255), 0f, 2f, layers);
            AddLayer(backdrop, "Mid", "buildings-bg.png", new Color32(110, 110, 160, 255), 0f, 5f, layers);
            AddLayer(backdrop, "Near", "near-buildings-bg.png", new Color32(70, 70, 105, 255), 0f, 10f, layers);
            AmbientTrafficSO traffic = EchoGame.Editor.Level.AmbientTrafficInstaller.LoadOrCreateConfig(null);
            if (traffic != null)
            {
                // Flying cars between the Far and Mid layers (task 2.17).
                EchoGame.Editor.Level.AmbientTrafficInstaller.AddMenuTraffic(backdrop, traffic);
            }

            CreateImage(CreateStretch("Shade", backdrop, 0f, 0f, 0f, 0f), ShadeColor);

            var drift = root.AddComponent<MenuBackdrop>();
            var driftObject = new SerializedObject(drift);
            SerializedProperty layersProperty = driftObject.FindProperty("_layers");
            layersProperty.arraySize = layers.Count;
            for (int i = 0; i < layers.Count; i++)
            {
                SerializedProperty element = layersProperty.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("Rect").objectReferenceValue = layers[i].rect;
                element.FindPropertyRelative("Speed").floatValue = layers[i].speed;
                element.FindPropertyRelative("TileWidth").floatValue = layers[i].tile;
            }

            driftObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddLayer(RectTransform parent, string name, string file, Color tint, float bottom, float speed,
            List<(RectTransform rect, float speed, float tile)> layers)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundFolder + file);
            if (sprite == null)
            {
                Debug.LogWarning($"{BuilderName}: {BackgroundFolder + file} not found, layer {name} skipped.");
                return;
            }

            Vector2 tile = sprite.rect.size;
            // One tile wider than the frame, so sliding left by up to one tile never shows an edge.
            RectTransform rect = CreateRect(name, parent, BottomLeft, BottomLeft, new Vector2(0f, bottom),
                new Vector2(FrameSize.x + tile.x, tile.y));
            Image image = CreateImage(rect, tint);
            image.sprite = sprite;
            image.type = Image.Type.Tiled;
            image.pixelsPerUnitMultiplier = PixelsPerUnitMultiplier;
            layers.Add((rect, speed, tile.x));
        }

        private static void BuildTitle(RectTransform frame, TMP_FontAsset font, TMP_FontAsset titleFont)
        {
            RectTransform title = CreateStretch("Title", frame, 0f, 0f, 0f, 0f);
            AddText(CreateRect("Echoes", title, TopLeft, TopLeft, new Vector2(28f, -26f), new Vector2(300f, 32f)),
                titleFont, AccentColor, TextAlignmentOptions.TopLeft, "ECHOES", 32f);
            AddText(CreateRect("OfVesper", title, TopLeft, TopLeft, new Vector2(30f, -60f), new Vector2(300f, 16f)),
                titleFont, TextColor, TextAlignmentOptions.TopLeft, "OF VESPER", 16f);
            AddText(CreateRect("Tagline", title, TopLeft, TopLeft, new Vector2(30f, -82f), new Vector2(340f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, "Every time you fall, you leave a version of yourself behind.");
        }

        private static LevelSelectMenu BuildLevelSelect(RectTransform frame, TMP_FontAsset font, Cues cues, LevelCatalogSO catalog)
        {
            MenuScreen screen = CreateScreen("LevelSelect", frame, true);
            RectTransform panel = CreatePanel("Panel", screen.transform, LevelPanelSize);
            CreateHeader(panel, font, "SELECT LEVEL");
            TMP_Text count = AddText(CreateRect("Count", panel, TopRight, TopRight, new Vector2(-Padding, -6f),
                new Vector2(80f, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopRight, "0/1 CLEAR");

            const float listTop = -24f;
            const float rowX = 8f;
            const float rowWidth = 128f;
            const float columnX = 140f;
            const float detailsX = 148f;
            const float detailsWidth = 140f;
            CreateImage(CreateRect("ColumnRule", panel, TopLeft, TopLeft, new Vector2(columnX, listTop),
                new Vector2(1f, LevelPanelSize.y + listTop - 18f)), RuleColor);

            // The rows live in ListContent inside a clipped ListViewport; LevelSelectMenu slides the content by
            // whole rows to keep the selected row in view (task 3.7). RectMask2D also stops clicks on hidden rows.
            RectTransform viewport = CreateRect("ListViewport", panel, TopLeft, TopLeft, new Vector2(rowX, listTop),
                new Vector2(rowWidth, VisibleLevelRows * LineHeight));
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = CreateRect("ListContent", viewport, TopLeft, TopLeft, Vector2.zero,
                new Vector2(rowWidth, LevelRowCount * LineHeight));
            GameObject moreAbove = CreateMoreArrow("MoreAbove", panel, new Vector2(columnX + 2f, listTop - 1f), true);
            GameObject moreBelow = CreateMoreArrow("MoreBelow", panel, new Vector2(columnX + 2f, listTop - VisibleLevelRows * LineHeight + 4f), false);

            var rows = new MenuRow[LevelRowCount];
            var statuses = new TMP_Text[LevelRowCount];
            var selectables = new Selectable[LevelRowCount + 1];
            for (int i = 0; i < LevelRowCount; i++)
            {
                rows[i] = CreateButtonRow("Level" + (i + 1).ToString("00"), content, new Vector2(0f, -i * LineHeight), rowWidth,
                    font, "1-" + (i + 1) + " ? ? ?", cues, out _, 90f);
                statuses[i] = AddText(CreateRect("Status", rows[i].transform, TopRight, TopRight, Vector2.zero, new Vector2(34f, LineHeight)),
                    font, SoftTextColor, TextAlignmentOptions.TopRight, "LOCKED");
                selectables[i] = rows[i].AsSelectable();
            }

            MenuRow back = CreateButtonRow("Back", panel, new Vector2(rowX, -(LevelPanelSize.y - 15f)), 60f, font, "BACK", cues, out _);
            selectables[LevelRowCount] = back.AsSelectable();
            LinkVertical(selectables);
            SetFirstRow(screen, rows[0]);

            TMP_Text area = AddText(CreateRect("Area", panel, TopLeft, TopLeft, new Vector2(detailsX, listTop), new Vector2(detailsWidth, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, "THE UNDERCITY");
            TMP_Text levelTitle = AddText(CreateRect("LevelTitle", panel, TopLeft, TopLeft, new Vector2(detailsX, listTop - LineHeight),
                new Vector2(detailsWidth, LineHeight)), font, AccentColor, TextAlignmentOptions.TopLeft, "1-2 FIRST ECHO");
            TMP_Text record = AddText(CreateRect("Record", panel, TopLeft, TopLeft, new Vector2(detailsX, listTop - 3f * LineHeight),
                new Vector2(detailsWidth, LineHeight)), font, TextColor, TextAlignmentOptions.TopLeft, "BEST 1 ECHO  PAR 1");
            TMP_Text fragment = AddText(CreateRect("Fragment", panel, TopLeft, TopLeft, new Vector2(detailsX, listTop - 4f * LineHeight),
                new Vector2(detailsWidth, LineHeight)), font, TextColor, TextAlignmentOptions.TopLeft, "MEMORY FRAGMENT  FOUND");
            TMP_Text hint = AddText(CreateRect("Hint", panel, BottomRight, BottomRight, new Vector2(-Padding, 5f), new Vector2(detailsWidth, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopRight, "ENTER  PLAY");

            var menu = screen.gameObject.AddComponent<LevelSelectMenu>();
            var menuObject = new SerializedObject(menu);
            menuObject.FindProperty("_screen").objectReferenceValue = screen;
            menuObject.FindProperty("_catalog").objectReferenceValue = catalog;
            menuObject.FindProperty("_fragments").objectReferenceValue =
                LoadAsset<MemoryFragmentCatalogSO>(FragmentCatalogPath, BuilderName);
            SerializedProperty rowsProperty = menuObject.FindProperty("_rows");
            SerializedProperty statusProperty = menuObject.FindProperty("_rowStatus");
            rowsProperty.arraySize = LevelRowCount;
            statusProperty.arraySize = LevelRowCount;
            for (int i = 0; i < LevelRowCount; i++)
            {
                rowsProperty.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
                statusProperty.GetArrayElementAtIndex(i).objectReferenceValue = statuses[i];
            }

            menuObject.FindProperty("_listContent").objectReferenceValue = content;
            menuObject.FindProperty("_visibleRows").intValue = VisibleLevelRows;
            menuObject.FindProperty("_rowHeight").floatValue = LineHeight;
            menuObject.FindProperty("_moreAbove").objectReferenceValue = moreAbove;
            menuObject.FindProperty("_moreBelow").objectReferenceValue = moreBelow;
            menuObject.FindProperty("_backRow").objectReferenceValue = back;
            menuObject.FindProperty("_countText").objectReferenceValue = count;
            menuObject.FindProperty("_areaText").objectReferenceValue = area;
            menuObject.FindProperty("_titleText").objectReferenceValue = levelTitle;
            menuObject.FindProperty("_recordText").objectReferenceValue = record;
            menuObject.FindProperty("_fragmentText").objectReferenceValue = fragment;
            menuObject.FindProperty("_hintText").objectReferenceValue = hint;
            menuObject.FindProperty("_lockedCue").objectReferenceValue = cues.Locked;
            menuObject.ApplyModifiedPropertiesWithoutUndo();

            // Task 4.4b: row stars, best time and star times, same as the Add Star Ratings menu.
            Sprite star = LoadStarSprite(BuilderName);
            if (star != null)
            {
                StarRatingsBuilder.AddToLevelSelect(menu, font, star);
            }

            return menu;
        }

        // A small 5 × 3 px triangle (rows of 5, 3 and 1 pixels) just right of the column rule: up when rows are hidden above,
        // down when rows are hidden below. Hidden until the list scrolls.
        private static GameObject CreateMoreArrow(string name, RectTransform panel, Vector2 topLeft, bool pointsUp)
        {
            RectTransform arrow = CreateRect(name, panel, TopLeft, TopLeft, topLeft, new Vector2(5f, 3f));
            for (int row = 0; row < 3; row++)
            {
                int width = pointsUp ? 1 + 2 * row : 5 - 2 * row;
                CreateImage(CreateRect("Row" + row, arrow, TopLeft, TopLeft, new Vector2((5 - width) * 0.5f, -row),
                    new Vector2(width, 1f)), SoftTextColor);
            }

            arrow.gameObject.SetActive(false);
            return arrow.gameObject;
        }

        private static void AddToSceneList()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(entry => entry.path == ScenePath);
            int bootIndex = scenes.FindIndex(entry => entry.path.EndsWith("/Boot.unity"));
            scenes.Insert(bootIndex >= 0 ? bootIndex + 1 : 0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
