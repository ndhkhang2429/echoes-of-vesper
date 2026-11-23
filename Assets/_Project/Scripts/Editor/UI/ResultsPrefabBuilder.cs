using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Common;
using EchoGame.UI.Menu;
using EchoGame.UI.Results;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Builds Prefabs/UI/Results.prefab in one click (menu EchoGame → UI → Build Results Prefab): an overlay
    /// canvas with a dimmed backdrop and the results panel (level, stars, solve time, star times (task 4.4b), echoes / par, best, fragment, Next Level /
    /// Replay / Main Menu), every asset reference wired. Then puts it inside LevelRig (if it is not there yet)
    /// and links it to LevelRig's LevelManager. Running it again rebuilds the prefab, so hand edits are lost.
    /// </summary>
    public static class ResultsPrefabBuilder
    {
        private const string BuilderName = "Build Results Prefab";
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/Results.prefab";
        private const string LevelRigPath = "Assets/_Project/Prefabs/Level/LevelRig.prefab";
        private const string LevelCatalogPath = "Assets/_Project/Data/Levels/LevelCatalog.asset";
        private const string FragmentCatalogPath = "Assets/_Project/Data/Fragments/FragmentCatalog.asset";

        // Above the HUD (10) and the dialogue box (20), below the pause menu (25), the journal (30) and the Boot fade (1000).
        private const int CanvasSortOrder = 24;
        private static readonly Vector2 PanelSize = new Vector2(184f, 158f);

        [MenuItem("EchoGame/UI/Build Results Prefab")]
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
                    "Results.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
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

            string rigResult = AddToLevelRig(prefab);
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"Built {PrefabPath}. {rigResult}", prefab);
        }

        private static GameObject BuildHierarchy(TMP_FontAsset font)
        {
            Cues cues = Cues.Load(BuilderName);
            GameObject root = CreateCanvas("Results", CanvasSortOrder);
            var presenter = root.AddComponent<ResultsPresenter>();
            var view = root.AddComponent<ResultsView>();

            // Backdrop dims the whole screen, windowbox bars too; the level and its echoes stay visible behind.
            RectTransform backdrop = CreateStretch("Backdrop", root.transform, 0f, 0f, 0f, 0f);
            var backdropGroup = backdrop.gameObject.AddComponent<CanvasGroup>();
            backdropGroup.alpha = 0f;
            backdropGroup.interactable = false;
            backdropGroup.blocksRaycasts = false;
            CreateImage(backdrop, DimColor, true);

            RectTransform frame = CreateFrame("Frame", root.transform);
            MenuScreen main = CreateScreen("Main", frame, false);
            RectTransform panel = CreatePanel("Panel", main.transform, PanelSize);
            CreateHeader(panel, font, "LEVEL CLEAR");

            const float left = Padding;
            const float valueX = 76f;
            const float tagWidth = 60f;
            float innerWidth = PanelSize.x - 2f * Padding;

            TMP_Text levelName = AddText(CreateRect("LevelName", panel, TopLeft, TopLeft, new Vector2(left, -24f),
                new Vector2(innerWidth * 0.5f, LineHeight)), font, TextColor, TextAlignmentOptions.TopLeft, "FIRST ECHO");
            TMP_Text areaName = AddText(CreateRect("AreaName", panel, TopRight, TopRight, new Vector2(-Padding, -24f),
                new Vector2(innerWidth * 0.5f, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopRight, "THE UNDERCITY");

            // Task 4.4b: three stars (2× size) centred under the name, then the solve time and the star times.
            Sprite star = LoadStarSprite(BuilderName);
            const int starScale = 2;
            float starsWidth = 3f * (StarSize * starScale + starScale) - starScale;
            StarRow stars = CreateStarRow("Stars", panel, TopLeft, new Vector2((PanelSize.x - starsWidth) * 0.5f, -36f), starScale, star);
            CreateStat(panel, font, "Time", -54f, "TIME", valueX, tagWidth, out _, out TMP_Text timeValue, out TMP_Text timeTag,
                "0:42.5", "NEW BEST");
            AddText(CreateRect("GoalsLabel", panel, TopLeft, TopLeft, new Vector2(left, -64f), new Vector2(valueX - left, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, "STAR TIMES");
            TMP_Text goalsValue = AddText(CreateRect("GoalsValue", panel, TopLeft, TopLeft, new Vector2(valueX, -64f),
                new Vector2(PanelSize.x - valueX - Padding, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopLeft, "0:45  1:10  1:55");

            CreateStat(panel, font, "Echoes", -76f, "ECHOES USED", valueX, tagWidth, out TMP_Text echoesLabel, out TMP_Text echoesValue, out TMP_Text parTag,
                "1 / PAR 1", "ON PAR");
            CreateStat(panel, font, "Best", -88f, "BEST", valueX, tagWidth, out TMP_Text bestLabel, out TMP_Text bestValue, out TMP_Text bestTag,
                "1", "NEW BEST");
            TMP_Text fragmentLabel = AddText(CreateRect("FragmentLabel", panel, TopLeft, TopLeft, new Vector2(left, -100f),
                new Vector2(valueX - left, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopLeft, "FRAGMENT");
            TMP_Text fragmentValue = AddText(CreateRect("FragmentValue", panel, TopLeft, TopLeft, new Vector2(valueX, -100f),
                new Vector2(PanelSize.x - valueX - Padding, LineHeight)), font, AccentColor, TextAlignmentOptions.TopLeft, "MY SISTER");
            fragmentValue.overflowMode = TextOverflowModes.Ellipsis;

            CreateImage(CreateRect("RowsRule", panel, TopLeft, TopLeft, new Vector2(6f, -114f),
                new Vector2(PanelSize.x - 12f, 1f)), RuleColor);

            const float top = -120f;
            MenuRow next = CreateButtonRow("NextLevel", panel, new Vector2(left, top), innerWidth, font, "NEXT LEVEL", cues, out _);
            MenuRow replay = CreateButtonRow("Replay", panel, new Vector2(left, top - RowStep), innerWidth, font, "REPLAY", cues, out _);
            MenuRow mainMenu = CreateButtonRow("MainMenu", panel, new Vector2(left, top - 2f * RowStep), innerWidth, font, "MAIN MENU", cues, out _);
            LinkVertical(next.AsSelectable(), replay.AsSelectable(), mainMenu.AsSelectable());
            SetFirstRow(main, next);

            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_backdrop").objectReferenceValue = backdropGroup;
            viewObject.FindProperty("_screen").objectReferenceValue = main;
            viewObject.FindProperty("_levelName").objectReferenceValue = levelName;
            viewObject.FindProperty("_areaName").objectReferenceValue = areaName;
            viewObject.FindProperty("_echoesLabel").objectReferenceValue = echoesLabel;
            viewObject.FindProperty("_echoesValue").objectReferenceValue = echoesValue;
            viewObject.FindProperty("_parTag").objectReferenceValue = parTag;
            viewObject.FindProperty("_bestLabel").objectReferenceValue = bestLabel;
            viewObject.FindProperty("_bestValue").objectReferenceValue = bestValue;
            viewObject.FindProperty("_bestTag").objectReferenceValue = bestTag;
            viewObject.FindProperty("_fragmentLabel").objectReferenceValue = fragmentLabel;
            viewObject.FindProperty("_fragmentValue").objectReferenceValue = fragmentValue;
            viewObject.FindProperty("_stars").objectReferenceValue = stars;
            viewObject.FindProperty("_timeValue").objectReferenceValue = timeValue;
            viewObject.FindProperty("_timeTag").objectReferenceValue = timeTag;
            viewObject.FindProperty("_goalsValue").objectReferenceValue = goalsValue;
            viewObject.FindProperty("_nextButton").objectReferenceValue = next.GetComponent<Button>();
            viewObject.FindProperty("_replayButton").objectReferenceValue = replay.GetComponent<Button>();
            viewObject.FindProperty("_mainMenuButton").objectReferenceValue = mainMenu.GetComponent<Button>();
            viewObject.FindProperty("_goodColor").colorValue = AccentColor;
            viewObject.FindProperty("_plainColor").colorValue = SoftTextColor;
            viewObject.ApplyModifiedPropertiesWithoutUndo();

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_view").objectReferenceValue = view;
            presenterObject.FindProperty("_catalog").objectReferenceValue = LoadAsset<LevelCatalogSO>(LevelCatalogPath, BuilderName);
            presenterObject.FindProperty("_fragments").objectReferenceValue =
                LoadAsset<MemoryFragmentCatalogSO>(FragmentCatalogPath, BuilderName);
            presenterObject.FindProperty("_levelCompleted").objectReferenceValue =
                LoadAsset<LevelDataEventChannelSO>(EventsFolder + "EVT_LevelCompleted.asset", BuilderName);
            presenterObject.FindProperty("_dialogueToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_DialogueToggled.asset", BuilderName);
            presenterObject.FindProperty("_dialogueRequested").objectReferenceValue =
                LoadAsset<DialogueEventChannelSO>(EventsFolder + "EVT_DialogueRequested.asset", BuilderName);
            presenterObject.FindProperty("_showCue").objectReferenceValue = cues.Confirm;
            AudioCueSO[] starCues = StarCues.LoadOrCreateStarGet(BuilderName);
            SerializedProperty starCueProperty = presenterObject.FindProperty("_starCues");
            starCueProperty.arraySize = starCues.Length;
            for (int i = 0; i < starCues.Length; i++)
            {
                starCueProperty.GetArrayElementAtIndex(i).objectReferenceValue = starCues[i];
            }

            presenterObject.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        /// <summary>A stat line: soft label, value text, and a right-aligned tag (e.g. "ON PAR").</summary>
        private static void CreateStat(RectTransform panel, TMP_FontAsset font, string name, float y, string label, float valueX,
            float tagWidth, out TMP_Text labelText, out TMP_Text value, out TMP_Text tag, string sampleValue, string sampleTag)
        {
            labelText = AddText(CreateRect(name + "Label", panel, TopLeft, TopLeft, new Vector2(Padding, y), new Vector2(valueX - Padding, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, label);
            value = AddText(CreateRect(name + "Value", panel, TopLeft, TopLeft, new Vector2(valueX, y), new Vector2(50f, LineHeight)),
                font, TextColor, TextAlignmentOptions.TopLeft, sampleValue);
            tag = AddText(CreateRect(name + "Tag", panel, TopRight, TopRight, new Vector2(-Padding, y), new Vector2(tagWidth, LineHeight)),
                font, AccentColor, TextAlignmentOptions.TopRight, sampleTag);
        }

        /// <summary>
        /// Nests the prefab in LevelRig next to the pause menu and points it at LevelRig's LevelManager.
        /// Skips the nesting when LevelRig already has it (a rebuild updates the nested copy by itself).
        /// </summary>
        private static string AddToLevelRig(GameObject prefab)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(LevelRigPath) == null)
            {
                return $"{LevelRigPath} not found: put Results inside your level rig by hand and set its Level Manager.";
            }

            GameObject rig = PrefabUtility.LoadPrefabContents(LevelRigPath);
            try
            {
                ResultsPresenter presenter = rig.GetComponentInChildren<ResultsPresenter>(true);
                bool isNew = presenter == null;
                if (isNew)
                {
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, rig.transform);
                    instance.name = "Results";
                    presenter = instance.GetComponent<ResultsPresenter>();
                }

                LevelManager levelManager = rig.GetComponentInChildren<LevelManager>(true);
                if (levelManager == null)
                {
                    return "LevelRig has no LevelManager: set the Level Manager of Results by hand.";
                }

                var presenterObject = new SerializedObject(presenter);
                presenterObject.FindProperty("_levelManager").objectReferenceValue = levelManager;
                presenterObject.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(rig, LevelRigPath);
                return isNew
                    ? "Added it to LevelRig and linked LevelRig's LevelManager."
                    : "LevelRig already had it; its Level Manager link is checked.";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(rig);
            }
        }
    }
}
