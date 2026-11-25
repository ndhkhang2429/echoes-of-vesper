using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Editor.Wardrobe;
using EchoGame.Gameplay.Wardrobe;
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
    /// The WARDROBE screen (tasks 4.4c, 4.4d: preview shows the worn accessories). The menu EchoGame → UI → Add Wardrobe Screen adds a WARDROBE row under LEVELS
    /// and the screen to the existing MainMenu scene, without rebuilding it. NEW GAME and LEVELS move up one row so
    /// the list still clears the hint at the bottom. Objects are found through the presenter's references, not by
    /// name. Running it again on a scene that already has the screen rebuilds only the screen (e.g. more rows for
    /// 4.4d) and keeps the row. Needs the catalog from EchoGame → Wardrobe → Build Colour Sets.
    /// </summary>
    internal static class WardrobeScreenBuilder
    {
        private const string BuilderName = "Add Wardrobe Screen";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string BuyCuePath = AudioFolder + "Cue_StarGet3.asset";
        private const string ScreenName = "Wardrobe";
        private const string RowName = "Wardrobe";

        /// <summary>Item rows per group. 4.4d adds up to 8 accessories per group.</summary>
        public const int ItemRows = 10;

        private static readonly Vector2 PanelSize = new Vector2(264f, 192f);
        private const float ListX = 8f;
        private const float ListWidth = 124f;
        private const float GroupTop = -26f;
        private const float ItemsTop = -40f;
        private const float StatusWidth = 46f;
        private const float PreviewX = 140f;
        private static readonly Vector2 PreviewSize = new Vector2(142f, 134f); // The 71 × 67 frame at 2×.
        // The frame's top 21 px are empty, so the image starts above the header and Wren still stands below it.
        private const float PreviewTop = 14f;
        private static readonly Color TokenColor = new Color32(255, 216, 0, 255);

        /// <summary>Builds the screen under <paramref name="frame"/> (the 384 × 216 game frame) with WardrobeMenu wired.</summary>
        public static WardrobeMenu BuildWardrobe(Transform frame, TMP_FontAsset font, Cues cues, bool hasDim, WardrobeCatalogSO catalog)
        {
            MenuScreen screen = CreateScreen(ScreenName, frame, hasDim);
            RectTransform panel = CreatePanel("Panel", screen.transform, PanelSize);
            CreateHeader(panel, font, "WARDROBE");
            TMP_Text tokens = AddText(CreateRect("Tokens", panel, TopRight, TopRight, new Vector2(-Padding, -6f), new Vector2(100f, LineHeight)),
                font, TokenColor, TextAlignmentOptions.TopRight, "TOKENS 0");

            MenuRow group = CreateButtonRow("Group", panel, new Vector2(ListX, GroupTop), ListWidth, font, "COLOURS", cues, out _);
            var rows = new MenuRow[ItemRows];
            var statuses = new TMP_Text[ItemRows];
            var swatches = new Image[ItemRows];
            for (int i = 0; i < ItemRows; i++)
            {
                rows[i] = CreateButtonRow("Item" + (i + 1).ToString("00"), panel, new Vector2(ListX, ItemsTop - i * RowStep), ListWidth, font,
                    "ITEM", cues, out TMP_Text label, ListWidth - 18f - StatusWidth);
                // Swatch between the ">" marker and the name.
                label.rectTransform.anchoredPosition = new Vector2(18f, 0f);
                swatches[i] = CreateImage(CreateRect("Swatch", rows[i].transform, TopLeft, TopLeft, new Vector2(8f, -2f), new Vector2(6f, 6f)),
                    Color.white);
                statuses[i] = AddText(CreateRect("Status", rows[i].transform, TopRight, TopRight, Vector2.zero, new Vector2(StatusWidth, LineHeight)),
                    font, SoftTextColor, TextAlignmentOptions.TopRight, "3 TOKENS");
            }

            MenuRow back = CreateButtonRow("Back", panel, new Vector2(ListX, -(PanelSize.y - 15f)), 60f, font, "BACK", cues, out _);

            // Preview column: Wren running in place, the item's name, price and what Enter does.
            CreateImage(CreateRect("ColumnRule", panel, TopLeft, TopLeft, new Vector2(PreviewX - 4f, GroupTop),
                new Vector2(1f, PanelSize.y + GroupTop - 18f)), RuleColor);
            RectTransform previewRect = CreateRect("Preview", panel, TopLeft, TopLeft, new Vector2(PreviewX - 12f, PreviewTop), PreviewSize);
            Image preview = CreateImage(previewRect, Color.white);
            preview.preserveAspect = true;
            preview.sprite = catalog != null && catalog.DefaultColours != null && catalog.DefaultColours.PreviewFrames.Length > 0
                ? catalog.DefaultColours.PreviewFrames[0]
                : null;
            // Task 4.4d: the worn hat and neck item, moved to the head of each frame by WardrobeMenu.
            RectTransform socket = CreateRect("AccessorySocket", previewRect, BottomLeft, BottomLeft, Vector2.zero, Vector2.zero);
            Image previewNeck = CreateImage(CreateRect("Neck", socket, BottomLeft, BottomLeft, Vector2.zero, new Vector2(2f, 2f)), Color.white);
            Image previewHead = CreateImage(CreateRect("Head", socket, BottomLeft, BottomLeft, Vector2.zero, new Vector2(2f, 2f)), Color.white);
            previewNeck.gameObject.SetActive(false);
            previewHead.gameObject.SetActive(false);
            socket.gameObject.SetActive(false);
            float textWidth = PanelSize.x - PreviewX - Padding;
            TMP_Text itemName = AddText(CreateRect("ItemName", panel, TopLeft, TopLeft, new Vector2(PreviewX, -126f), new Vector2(textWidth, LineHeight)),
                font, AccentColor, TextAlignmentOptions.Top, "COURIER");
            TMP_Text price = AddText(CreateRect("Price", panel, TopLeft, TopLeft, new Vector2(PreviewX, -138f), new Vector2(textWidth, LineHeight)),
                font, TextColor, TextAlignmentOptions.Top, "OWNED");
            TMP_Text hint = AddText(CreateRect("Hint", panel, TopLeft, TopLeft, new Vector2(PreviewX, -152f), new Vector2(textWidth, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.Top, "ENTER  BUY");
            AddText(CreateRect("Footer", panel, BottomRight, BottomRight, new Vector2(-Padding, 5f), new Vector2(textWidth, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopRight, "ESC  BACK");

            var order = new List<Selectable> { group.AsSelectable() };
            foreach (MenuRow row in rows)
            {
                order.Add(row.AsSelectable());
            }

            order.Add(back.AsSelectable());
            LinkVertical(order.ToArray());
            SetFirstRow(screen, rows[0]);

            var menu = screen.gameObject.AddComponent<WardrobeMenu>();
            var menuObject = new SerializedObject(menu);
            menuObject.FindProperty("_screen").objectReferenceValue = screen;
            menuObject.FindProperty("_catalog").objectReferenceValue = catalog;
            menuObject.FindProperty("_groupRow").objectReferenceValue = group;
            SetArray(menuObject.FindProperty("_rows"), rows);
            SetArray(menuObject.FindProperty("_rowStatus"), statuses);
            SetArray(menuObject.FindProperty("_rowSwatches"), swatches);
            menuObject.FindProperty("_backRow").objectReferenceValue = back;
            menuObject.FindProperty("_tokenText").objectReferenceValue = tokens;
            menuObject.FindProperty("_preview").objectReferenceValue = preview;
            menuObject.FindProperty("_nameText").objectReferenceValue = itemName;
            menuObject.FindProperty("_priceText").objectReferenceValue = price;
            menuObject.FindProperty("_hintText").objectReferenceValue = hint;
            menuObject.FindProperty("_previewSocket").objectReferenceValue = socket;
            menuObject.FindProperty("_previewHead").objectReferenceValue = previewHead;
            menuObject.FindProperty("_previewNeck").objectReferenceValue = previewNeck;
            menuObject.FindProperty("_wornColor").colorValue = AccentColor;
            menuObject.FindProperty("_ownedColor").colorValue = SoftTextColor;
            menuObject.FindProperty("_priceColor").colorValue = TokenColor;
            menuObject.FindProperty("_tooExpensiveColor").colorValue = MissingColor;
            menuObject.FindProperty("_buyCue").objectReferenceValue = LoadAsset<AudioCueSO>(BuyCuePath, BuilderName);
            menuObject.FindProperty("_lockedCue").objectReferenceValue = cues.Locked;
            menuObject.ApplyModifiedPropertiesWithoutUndo();
            return menu;
        }

        /// <summary>Wires the row and the screen into a MainMenuPresenter.</summary>
        public static void Wire(MainMenuPresenter presenter, MenuRow row, WardrobeMenu wardrobe)
        {
            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_wardrobeButton").objectReferenceValue = row.GetComponent<Button>();
            presenterObject.FindProperty("_wardrobe").objectReferenceValue = wardrobe;
            presenterObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static WardrobeCatalogSO LoadCatalog()
        {
            return AssetDatabase.LoadAssetAtPath<WardrobeCatalogSO>(ColourSetBuilder.CatalogPath);
        }

        [MenuItem("EchoGame/UI/Add Wardrobe Screen")]
        private static void AddToExisting()
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            if (font == null || LoadCatalog() == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing files. Needed:\n- a TextMeshPro Font Asset inside " + TinyFontFolder
                    + "\n- " + ColourSetBuilder.CatalogPath + " (run EchoGame → Wardrobe → Build Colour Sets first)", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            string report = AddToMainMenu(font, Cues.Load(BuilderName));
            Debug.Log($"{BuilderName}: {report}");
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        private static string AddToMainMenu(TMP_FontAsset font, Cues cues)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath) == null)
            {
                return MainMenuScenePath + " not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            // Opening a scene unloads assets nothing references yet (lesson from 4.4): load the catalog after it.
            WardrobeCatalogSO catalog = LoadCatalog();
            MainMenuPresenter presenter = Object.FindFirstObjectByType<MainMenuPresenter>();
            if (presenter == null)
            {
                return "MainMenu: no MainMenuPresenter in the scene.";
            }

            var presenterObject = new SerializedObject(presenter);
            var title = presenterObject.FindProperty("_titleScreen").objectReferenceValue as MenuScreen;
            var levels = presenterObject.FindProperty("_levelsButton").objectReferenceValue as Button;
            if (title == null || levels == null || levels.transform.parent != title.transform)
            {
                return "MainMenu: title screen or LEVELS row not found, rebuild it with EchoGame → UI → Build Main Menu Scene.";
            }

            Transform frame = title.transform.parent;
            var existingRow = presenterObject.FindProperty("_wardrobeButton").objectReferenceValue as Button;
            var existingMenu = presenterObject.FindProperty("_wardrobe").objectReferenceValue as WardrobeMenu;
            string result;
            if (existingRow != null)
            {
                // Rebuild only the screen; the row stays where it is.
                if (existingMenu != null)
                {
                    Object.DestroyImmediate(existingMenu.gameObject);
                }

                WardrobeMenu rebuilt = BuildWardrobe(frame, font, cues, true, catalog);
                Wire(presenter, existingRow.GetComponent<MenuRow>(), rebuilt);
                result = "MainMenu already had WARDROBE: screen rebuilt.";
            }
            else
            {
                MenuRow row = InsertRow(title, levels, font, cues);
                WardrobeMenu menu = BuildWardrobe(frame, font, cues, true, catalog);
                Wire(presenter, row, menu);
                result = "MainMenu: WARDROBE row (under LEVELS) and screen added.";
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return result;
        }

        // Puts WARDROBE where the row under LEVELS was; LEVELS and every row above it move up one step.
        private static MenuRow InsertRow(MenuScreen title, Button levels, TMP_FontAsset font, Cues cues)
        {
            Selectable[] rows = TitleRows(title);
            int levelsIndex = System.Array.IndexOf(rows, levels);
            var levelsRect = (RectTransform)levels.transform;
            Vector2 position = levelsRect.anchoredPosition;
            for (int i = 0; i <= levelsIndex; i++)
            {
                var rect = (RectTransform)rows[i].transform;
                rect.anchoredPosition += new Vector2(0f, RowStep);
            }

            MenuRow row = CreateButtonRow(RowName, title.transform, position, levelsRect.sizeDelta.x, font, "WARDROBE", cues, out _);
            row.transform.SetSiblingIndex(levels.transform.GetSiblingIndex() + 1);

            var order = new Selectable[rows.Length + 1];
            for (int i = 0, j = 0; i < rows.Length; i++, j++)
            {
                order[j] = rows[i];
                if (i == levelsIndex)
                {
                    order[++j] = row.AsSelectable();
                }
            }

            LinkVertical(order);
            return row;
        }

        // The title's rows (direct children with a Button and a MenuRow), top to bottom.
        private static Selectable[] TitleRows(MenuScreen title)
        {
            var list = new List<Selectable>();
            foreach (Transform child in title.transform)
            {
                var button = child.GetComponent<Button>();
                if (button != null && child.GetComponent<MenuRow>() != null)
                {
                    list.Add(button);
                }
            }

            list.Sort((a, b) => ((RectTransform)b.transform).anchoredPosition.y.CompareTo(((RectTransform)a.transform).anchoredPosition.y));
            return list.ToArray();
        }

        private static void SetArray<T>(SerializedProperty property, T[] values) where T : Object
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }
    }
}
