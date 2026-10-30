using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Common;
using EchoGame.UI.Journal;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Builds Prefabs/UI/Journal.prefab in one click (menu EchoGame → UI → Build Journal Prefab):
    /// an overlay canvas above the dialogue box with Iris's journal (dimmed backdrop, page list, page text,
    /// page count) and the small "fragment found" notice in the top right corner, every reference wired.
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class JournalPrefabBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/Journal.prefab";
        private const string FontFolder = "Assets/_Project/Fonts/Tiny5";
        private const string EventsFolder = "Assets/_Project/Data/Events/";
        private const string AudioFolder = "Assets/_Project/Data/Audio/";
        private const string InputReaderPath = "Assets/_Project/Data/Settings/InputReader.asset";
        private const string CatalogPath = "Assets/_Project/Data/Fragments/FragmentCatalog.asset";

        // Above the dialogue box (20) and the HUD (10), below the Boot fade (1000).
        private const int CanvasSortOrder = 30;
        // 13 fragments in the whole game (02_Story section 9).
        private const int RowCount = 13;

        // Layout in game pixels, on the 384 × 216 reference resolution.
        private static readonly Vector2 FrameSize = new Vector2(384f, 216f);
        private static readonly Vector2 PanelSize = new Vector2(296f, 176f);
        private const float Padding = 8f;
        private const float HeaderTop = 6f;
        private const float LineHeight = 10f;
        private const float HeaderRuleY = 19f;
        private const float ListTop = 24f;
        private const float MarkerX = 8f;
        private const float RowX = 16f;
        private const float RowWidth = 84f;
        private const float ColumnRuleX = 104f;
        private const float PageX = 112f;
        private const float PageWidth = 176f;
        private const float BodyTop = 47f;
        private const float BodyHeight = 108f;
        private const float FooterBottom = 5f;
        private static readonly Vector2 NoticeSize = new Vector2(120f, 26f);
        private const float NoticeMargin = 8f;
        private const float FontSize = 8f;
        // Tiny5 lines are 9 px tall at size 8; 12.5 % of the font size adds 1 px between lines.
        private const float LineSpacing = 12.5f;

        private static readonly Color AccentColor = new Color32(232, 160, 255, 255);
        private static readonly Color RuleColor = new Color32(92, 64, 120, 255);
        private static readonly Color BackColor = new Color32(11, 11, 26, 240);
        private static readonly Color DimColor = new Color32(0, 0, 0, 150);
        private static readonly Color TextColor = new Color32(232, 238, 248, 255);
        private static readonly Color SoftTextColor = new Color32(150, 150, 180, 255);
        private static readonly Color MissingColor = new Color32(90, 90, 120, 255);

        [MenuItem("EchoGame/UI/Build Journal Prefab")]
        private static void Build()
        {
            TMP_FontAsset font = FindFont();
            if (font == null)
            {
                EditorUtility.DisplayDialog("Build Journal Prefab",
                    "Missing file. Needed: a TextMeshPro Font Asset inside " + FontFolder, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog("Build Journal Prefab",
                    "Journal.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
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
            Debug.Log($"Built {PrefabPath}. Put it inside LevelRig (next to DialogueBox).", prefab);
        }

        private static GameObject BuildHierarchy(TMP_FontAsset font)
        {
            int uiLayer = LayerMask.NameToLayer("UI");

            var root = new GameObject("Journal", typeof(RectTransform));
            root.layer = uiLayer;
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;
            canvas.pixelPerfect = true;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            root.AddComponent<PixelCanvasScaler>();
            var view = root.AddComponent<JournalView>();
            var presenter = root.AddComponent<JournalPresenter>();

            var centre = new Vector2(0.5f, 0.5f);
            var topLeft = new Vector2(0f, 1f);
            var topRight = new Vector2(1f, 1f);
            var bottomCentre = new Vector2(0.5f, 0f);

            // Book: dims the whole screen (windowbox bars too), then the panel in the middle of the game frame.
            RectTransform book = CreateStretch("Book", root.transform, 0f, 0f, 0f, 0f);
            CanvasGroup bookGroup = AddGroup(book);
            CreateImage(CreateStretch("Dim", book, 0f, 0f, 0f, 0f), DimColor);
            RectTransform bookFrame = CreateRect("Frame", book, centre, centre, Vector2.zero, FrameSize);
            RectTransform panel = CreateRect("Panel", bookFrame, centre, centre, Vector2.zero, PanelSize);
            CreateImage(panel, AccentColor);
            CreateImage(CreateStretch("Back", panel, 1f, 1f, 1f, 1f), BackColor);

            AddText(CreateRect("Header", panel, topLeft, topLeft, new Vector2(Padding, -HeaderTop),
                new Vector2(200f, LineHeight)), font, AccentColor, TextAlignmentOptions.TopLeft, "IRIS'S JOURNAL");
            TMP_Text count = AddText(CreateRect("Count", panel, topRight, topRight, new Vector2(-Padding, -HeaderTop),
                new Vector2(60f, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopRight, "0/5");

            CreateImage(CreateRect("HeaderRule", panel, topLeft, topLeft, new Vector2(6f, -HeaderRuleY),
                new Vector2(PanelSize.x - 12f, 1f)), RuleColor);
            CreateImage(CreateRect("ColumnRule", panel, topLeft, topLeft, new Vector2(ColumnRuleX, -ListTop),
                new Vector2(1f, PanelSize.y - ListTop - 16f)), RuleColor);

            // Page list, one row per fragment.
            RectTransform list = CreateStretch("List", panel, 0f, 0f, 0f, 0f);
            var rows = new TMP_Text[RowCount];
            for (int i = 0; i < RowCount; i++)
            {
                RectTransform rowRect = CreateRect("Row" + (i + 1).ToString("00"), list, topLeft, topLeft,
                    new Vector2(RowX, -ListTop - i * LineHeight), new Vector2(RowWidth, LineHeight));
                rows[i] = AddText(rowRect, font, MissingColor, TextAlignmentOptions.TopLeft, (i + 1).ToString("00") + " ? ? ?");
            }

            RectTransform marker = CreateRect("Marker", list, topLeft, topLeft, new Vector2(MarkerX, -ListTop),
                new Vector2(6f, LineHeight));
            AddText(marker, font, AccentColor, TextAlignmentOptions.TopLeft, ">");

            // Selected page.
            TMP_Text pageTitle = AddText(CreateRect("PageTitle", panel, topLeft, topLeft, new Vector2(PageX, -ListTop),
                new Vector2(PageWidth, LineHeight)), font, AccentColor, TextAlignmentOptions.TopLeft, "DAY ONE");
            TMP_Text pageMeta = AddText(CreateRect("PageMeta", panel, topLeft, topLeft, new Vector2(PageX, -ListTop - LineHeight),
                new Vector2(PageWidth, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopLeft, "LEVEL 1-1");
            TMP_Text pageBody = AddText(CreateRect("PageBody", panel, topLeft, topLeft, new Vector2(PageX, -BodyTop),
                new Vector2(PageWidth, BodyHeight)), font, TextColor, TextAlignmentOptions.TopLeft,
                "The journal page. Three to six short sentences in Iris's voice.");
            pageBody.textWrappingMode = TextWrappingModes.Normal;
            pageBody.lineSpacing = LineSpacing;

            AddText(CreateRect("Footer", panel, bottomCentre, bottomCentre, new Vector2(0f, FooterBottom),
                new Vector2(PanelSize.x - 2f * Padding, LineHeight)), font, SoftTextColor, TextAlignmentOptions.Top,
                "W/S  CHOOSE      J  CLOSE");

            // "Fragment found" notice, top right of the game frame, clear of the HUD's time bar.
            RectTransform noticeFrame = CreateRect("NoticeFrame", root.transform, centre, centre, Vector2.zero, FrameSize);
            RectTransform notice = CreateRect("Notice", noticeFrame, topRight, topRight,
                new Vector2(-NoticeMargin, -NoticeMargin), NoticeSize);
            CanvasGroup noticeGroup = AddGroup(notice);
            CreateImage(notice, AccentColor);
            CreateImage(CreateStretch("Back", notice, 1f, 1f, 1f, 1f), BackColor);
            AddText(CreateRect("Label", notice, topLeft, topLeft, new Vector2(6f, -4f), new Vector2(80f, LineHeight)),
                font, AccentColor, TextAlignmentOptions.TopLeft, "MEMORY FRAGMENT");
            AddText(CreateRect("Hint", notice, topRight, topRight, new Vector2(-6f, -4f), new Vector2(32f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopRight, "J READ");
            TMP_Text noticeTitle = AddText(CreateRect("Title", notice, topLeft, topLeft, new Vector2(6f, -14f),
                new Vector2(NoticeSize.x - 12f, LineHeight)), font, TextColor, TextAlignmentOptions.TopLeft, "Day One");

            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_book").objectReferenceValue = bookGroup;
            viewObject.FindProperty("_countText").objectReferenceValue = count;
            SerializedProperty rowsProperty = viewObject.FindProperty("_rows");
            rowsProperty.arraySize = RowCount;
            for (int i = 0; i < RowCount; i++)
            {
                rowsProperty.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
            }

            viewObject.FindProperty("_marker").objectReferenceValue = marker;
            viewObject.FindProperty("_foundColor").colorValue = TextColor;
            viewObject.FindProperty("_missingColor").colorValue = MissingColor;
            viewObject.FindProperty("_selectedColor").colorValue = AccentColor;
            viewObject.FindProperty("_pageTitle").objectReferenceValue = pageTitle;
            viewObject.FindProperty("_pageMeta").objectReferenceValue = pageMeta;
            viewObject.FindProperty("_pageBody").objectReferenceValue = pageBody;
            viewObject.FindProperty("_toast").objectReferenceValue = noticeGroup;
            viewObject.FindProperty("_toastTitle").objectReferenceValue = noticeTitle;
            viewObject.ApplyModifiedPropertiesWithoutUndo();

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_view").objectReferenceValue = view;
            presenterObject.FindProperty("_inputReader").objectReferenceValue = LoadAsset<InputReaderSO>(InputReaderPath);
            presenterObject.FindProperty("_catalog").objectReferenceValue = LoadAsset<MemoryFragmentCatalogSO>(CatalogPath);
            presenterObject.FindProperty("_fragmentCollected").objectReferenceValue =
                LoadAsset<FragmentEventChannelSO>(EventsFolder + "EVT_FragmentCollected.asset");
            presenterObject.FindProperty("_journalToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_JournalToggled.asset");
            presenterObject.FindProperty("_openCue").objectReferenceValue = LoadAsset<AudioCueSO>(AudioFolder + "Cue_JournalOpen.asset");
            presenterObject.FindProperty("_closeCue").objectReferenceValue = LoadAsset<AudioCueSO>(AudioFolder + "Cue_JournalClose.asset");
            presenterObject.FindProperty("_selectCue").objectReferenceValue = LoadAsset<AudioCueSO>(AudioFolder + "Cue_JournalSelect.asset");
            presenterObject.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        private static CanvasGroup AddGroup(RectTransform rect)
        {
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            return group;
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        // Fills the parent, inset by whole pixels on each side.
        private static RectTransform CreateStretch(string name, Transform parent, float left, float right, float top, float bottom)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0f, 1f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        private static Image CreateImage(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text AddText(RectTransform rect, TMP_FontAsset font, Color color, TextAlignmentOptions alignment, string sample)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = FontSize;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.richText = false;
            text.raycastTarget = false;
            text.text = sample;
            return text;
        }

        private static TMP_FontAsset FindFont()
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { FontFolder });
            if (guids.Length == 0)
            {
                return null;
            }

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
            // A pixel font must not be smoothed: the atlas has to use Point filtering.
            bool isChanged = false;
            foreach (Texture2D atlas in font.atlasTextures)
            {
                if (atlas != null && atlas.filterMode != FilterMode.Point)
                {
                    atlas.filterMode = FilterMode.Point;
                    EditorUtility.SetDirty(atlas);
                    isChanged = true;
                }
            }

            if (isChanged)
            {
                AssetDatabase.SaveAssets();
            }

            return font;
        }

        private static T LoadAsset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Debug.LogWarning($"Build Journal Prefab: {path} not found, set it on JournalPresenter by hand.");
            }

            return asset;
        }
    }
}
