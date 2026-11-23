using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.UI.Common;
using EchoGame.UI.Menu;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Shared pieces for the menu builders (pause menu prefab, main menu scene): pixel canvas, panels, text,
    /// menu rows (Button + MenuRow), volume sliders and the settings screen. Everything is laid out in game
    /// pixels on the 384 × 216 reference resolution, like the other UI builders.
    /// </summary>
    internal static class MenuBuildKit
    {
        public const string TinyFontFolder = "Assets/_Project/Fonts/Tiny5";
        public const string TitleFontFolder = "Assets/_Project/Fonts/Silkscreen";
        public const string EventsFolder = "Assets/_Project/Data/Events/";
        public const string AudioFolder = "Assets/_Project/Data/Audio/";
        public const string InputReaderPath = "Assets/_Project/Data/Settings/InputReader.asset";

        public const float FontSize = 8f;
        public const float LineHeight = 10f;
        public const float RowStep = 12f;
        public const float Padding = 8f;
        public static readonly Vector2 FrameSize = new Vector2(384f, 216f);

        public static readonly Color AccentColor = new Color32(120, 220, 255, 255);
        public static readonly Color RuleColor = new Color32(40, 84, 110, 255);
        public static readonly Color BackColor = new Color32(11, 11, 26, 240);
        public static readonly Color DimColor = new Color32(0, 0, 0, 150);
        public static readonly Color TextColor = new Color32(232, 238, 248, 255);
        public static readonly Color SoftTextColor = new Color32(150, 150, 180, 255);
        public static readonly Color MissingColor = new Color32(90, 90, 120, 255);
        public static readonly Color TrackColor = new Color32(40, 84, 110, 255);
        public static readonly Color TrackBackColor = new Color32(6, 6, 16, 255);
        // Clear but still hit by the mouse, so a whole row reacts to hovering.
        public static readonly Color HitColor = new Color32(0, 0, 0, 0);

        public static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        public static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        public static readonly Vector2 TopRight = new Vector2(1f, 1f);
        public static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
        public static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        public static readonly Vector2 BottomCentre = new Vector2(0.5f, 0f);

        /// <summary>The cues every menu uses, loaded once per build.</summary>
        public struct Cues
        {
            public AudioCueSO Move;
            public AudioCueSO Confirm;
            public AudioCueSO Back;
            public AudioCueSO Locked;

            public static Cues Load(string builderName)
            {
                return new Cues
                {
                    Move = LoadAsset<AudioCueSO>(AudioFolder + "Cue_UiMove.asset", builderName),
                    Confirm = LoadAsset<AudioCueSO>(AudioFolder + "Cue_UiConfirm.asset", builderName),
                    Back = LoadAsset<AudioCueSO>(AudioFolder + "Cue_UiBack.asset", builderName),
                    Locked = LoadAsset<AudioCueSO>(AudioFolder + "Cue_UiLocked.asset", builderName),
                };
            }
        }

        /// <summary>Screen Space Overlay canvas scaled by whole numbers (PixelCanvasScaler), clickable.</summary>
        public static GameObject CreateCanvas(string name, int sortOrder)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.layer = LayerMask.NameToLayer("UI");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            canvas.pixelPerfect = true;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            root.AddComponent<PixelCanvasScaler>();
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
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

        /// <summary>Fills the parent, inset by whole pixels on each side.</summary>
        public static RectTransform CreateStretch(string name, Transform parent, float left, float right, float top, float bottom)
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

        /// <summary>The 384 × 216 game frame in the middle of the canvas.</summary>
        public static RectTransform CreateFrame(string name, Transform parent)
        {
            return CreateRect(name, parent, Centre, Centre, Vector2.zero, FrameSize);
        }

        public static Image CreateImage(RectTransform rect, Color color, bool isRaycastTarget = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = isRaycastTarget;
            return image;
        }

        /// <summary>A panel with a 1 px accent border, centred in <paramref name="parent"/>.</summary>
        public static RectTransform CreatePanel(string name, Transform parent, Vector2 size)
        {
            RectTransform panel = CreateRect(name, parent, Centre, Centre, Vector2.zero, size);
            CreateImage(panel, AccentColor);
            CreateImage(CreateStretch("Back", panel, 1f, 1f, 1f, 1f), BackColor);
            return panel;
        }

        /// <summary>Header text at the top left of a panel and the rule under it.</summary>
        public static TMP_Text CreateHeader(RectTransform panel, TMP_FontAsset font, string title)
        {
            CreateImage(CreateRect("HeaderRule", panel, TopLeft, TopLeft, new Vector2(6f, -19f),
                new Vector2(panel.sizeDelta.x - 12f, 1f)), RuleColor);
            return AddText(CreateRect("Header", panel, TopLeft, TopLeft, new Vector2(Padding, -6f),
                new Vector2(panel.sizeDelta.x - 2f * Padding, LineHeight)), font, AccentColor, TextAlignmentOptions.TopLeft, title);
        }

        public static TMP_Text AddText(RectTransform rect, TMP_FontAsset font, Color color, TextAlignmentOptions alignment, string sample,
            float fontSize = FontSize)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.richText = false;
            text.raycastTarget = false;
            text.text = sample;
            return text;
        }

        /// <summary>CanvasGroup + MenuScreen on a full-frame object; hidden until a presenter shows it.</summary>
        public static MenuScreen CreateScreen(string name, Transform parent, bool hasDim)
        {
            RectTransform rect = CreateStretch(name, parent, 0f, 0f, 0f, 0f);
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            if (hasDim)
            {
                CreateImage(CreateStretch("Dim", rect, 0f, 0f, 0f, 0f), DimColor);
            }

            return rect.gameObject.AddComponent<MenuScreen>();
        }

        public static void SetFirstRow(MenuScreen screen, MenuRow row)
        {
            var screenObject = new SerializedObject(screen);
            screenObject.FindProperty("_firstRow").objectReferenceValue = row;
            screenObject.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// A menu row: a clear hit area the width of the row, the "&gt;" marker and the label, with a Button
        /// and a MenuRow. Returns the MenuRow; the Button is on the same object.
        /// </summary>
        public static MenuRow CreateButtonRow(string name, Transform parent, Vector2 topLeft, float width, TMP_FontAsset font,
            string label, Cues cues, out TMP_Text labelText, float labelWidth = 80f)
        {
            RectTransform row = CreateRect(name, parent, TopLeft, TopLeft, topLeft, new Vector2(width, LineHeight));
            Image hit = CreateImage(row, HitColor, true);
            var button = row.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = hit;
            SetNoNavigation(button);
            return AddMenuRow(row, font, label, cues, true, labelWidth, out labelText);
        }

        /// <summary>
        /// A volume row: marker, label, a 62 × 8 bar (1 px border, 60 px inside so each of the 10 steps is
        /// 6 whole pixels) and the value text. Only the bar takes mouse clicks and drags.
        /// </summary>
        public static MenuRow CreateSliderRow(string name, Transform parent, Vector2 topLeft, float width, TMP_FontAsset font,
            string label, Cues cues, float trackX, out Slider slider, out TMP_Text valueText)
        {
            RectTransform row = CreateRect(name, parent, TopLeft, TopLeft, topLeft, new Vector2(width, LineHeight));
            slider = row.gameObject.AddComponent<Slider>();

            RectTransform track = CreateRect("Track", row, TopLeft, TopLeft, new Vector2(trackX, -1f), new Vector2(62f, 8f));
            Image trackImage = CreateImage(track, TrackColor, true);
            CreateImage(CreateStretch("Inside", track, 1f, 1f, 1f, 1f), TrackBackColor);
            RectTransform fillArea = CreateStretch("Fill Area", track, 1f, 1f, 1f, 1f);
            RectTransform fill = CreateStretch("Fill", fillArea, 0f, 0f, 0f, 0f);
            CreateImage(fill, AccentColor);

            slider.transition = Selectable.Transition.None;
            slider.targetGraphic = trackImage;
            slider.fillRect = fill;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = MenuMath.VolumeSteps;
            slider.wholeNumbers = true;
            slider.value = MenuMath.VolumeSteps;
            SetNoNavigation(slider);

            valueText = AddText(CreateRect("Value", row, TopLeft, TopLeft, new Vector2(trackX + 68f, 0f), new Vector2(28f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, "100%");
            return AddMenuRow(row, font, label, cues, false, 80f, out _);
        }

        /// <summary>Up / down between the rows in order; left / right left free (sliders use them).</summary>
        public static void LinkVertical(params Selectable[] rows)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                Navigation navigation = rows[i].navigation;
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnUp = i > 0 ? rows[i - 1] : null;
                navigation.selectOnDown = i + 1 < rows.Length ? rows[i + 1] : null;
                navigation.selectOnLeft = null;
                navigation.selectOnRight = null;
                rows[i].navigation = navigation;
            }
        }

        /// <summary>Settings toggles (FULLSCREEN, SCREEN SHAKE, VSYNC) and the value column use these.</summary>
        public const float SettingsRowStep = 14f;
        public const float SettingsTrackX = 88f;
        public const string SettingsChangedPath = EventsFolder + "EVT_SettingsChanged.asset";

        /// <summary>
        /// The settings screen: MUSIC and SOUND sliders, FULLSCREEN, SCREEN SHAKE, VSYNC, BACK, in a 200 × 128 panel,
        /// with SettingsMenu wired. <paramref name="frame"/> is the 384 × 216 game frame.
        /// </summary>
        public static SettingsMenu BuildSettings(Transform frame, TMP_FontAsset font, Cues cues, bool hasDim)
        {
            MenuScreen screen = CreateScreen("Settings", frame, hasDim);
            RectTransform panel = CreatePanel("Panel", screen.transform, new Vector2(200f, 128f));
            CreateHeader(panel, font, "SETTINGS");

            const float rowX = 8f;
            const float rowWidth = 184f;
            const float top = -26f;
            const float step = SettingsRowStep;
            MenuRow music = CreateSliderRow("Music", panel, new Vector2(rowX, top), rowWidth, font, "MUSIC", cues, SettingsTrackX,
                out Slider musicSlider, out TMP_Text musicValue);
            MenuRow sound = CreateSliderRow("Sound", panel, new Vector2(rowX, top - step), rowWidth, font, "SOUND", cues, SettingsTrackX,
                out Slider soundSlider, out TMP_Text soundValue);
            MenuRow fullscreen = CreateToggleRow("Fullscreen", panel, new Vector2(rowX, top - 2f * step), rowWidth, font,
                "FULLSCREEN", cues, out TMP_Text fullscreenValue);
            MenuRow shake = CreateToggleRow("ScreenShake", panel, new Vector2(rowX, top - 3f * step), rowWidth, font,
                "SCREEN SHAKE", cues, out TMP_Text shakeValue);
            MenuRow vSync = CreateToggleRow("VSync", panel, new Vector2(rowX, top - 4f * step), rowWidth, font,
                "VSYNC", cues, out TMP_Text vSyncValue);
            MenuRow back = CreateButtonRow("Back", panel, new Vector2(rowX, top - 5f * step - 4f), rowWidth, font, "BACK", cues, out _);
            LinkVertical(music.AsSelectable(), sound.AsSelectable(), fullscreen.AsSelectable(), shake.AsSelectable(),
                vSync.AsSelectable(), back.AsSelectable());

            AddText(CreateRect("Footer", panel, BottomCentre, BottomCentre, new Vector2(0f, 5f), new Vector2(184f, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.Top, "A/D  CHANGE      ESC  BACK");

            SetFirstRow(screen, music);
            var settings = screen.gameObject.AddComponent<SettingsMenu>();
            var settingsObject = new SerializedObject(settings);
            settingsObject.FindProperty("_screen").objectReferenceValue = screen;
            settingsObject.FindProperty("_musicSlider").objectReferenceValue = musicSlider;
            settingsObject.FindProperty("_musicValue").objectReferenceValue = musicValue;
            settingsObject.FindProperty("_sfxSlider").objectReferenceValue = soundSlider;
            settingsObject.FindProperty("_sfxValue").objectReferenceValue = soundValue;
            settingsObject.FindProperty("_fullscreenButton").objectReferenceValue = fullscreen.GetComponent<Button>();
            settingsObject.FindProperty("_fullscreenValue").objectReferenceValue = fullscreenValue;
            settingsObject.FindProperty("_backButton").objectReferenceValue = back.GetComponent<Button>();
            settingsObject.FindProperty("_stepCue").objectReferenceValue = cues.Move;
            settingsObject.ApplyModifiedPropertiesWithoutUndo();
            WireSettingsToggles(settings, shake, shakeValue, vSync, vSyncValue, LoadAsset<VoidEventChannelSO>(SettingsChangedPath, "Settings"));
            return settings;
        }

        /// <summary>A button row with an ON / OFF value at the slider column (settings toggles).</summary>
        public static MenuRow CreateToggleRow(string name, Transform parent, Vector2 topLeft, float width, TMP_FontAsset font,
            string label, Cues cues, out TMP_Text valueText)
        {
            MenuRow row = CreateButtonRow(name, parent, topLeft, width, font, label, cues, out _);
            valueText = AddText(CreateRect("Value", row.transform, TopLeft, TopLeft, new Vector2(SettingsTrackX, 0f),
                new Vector2(40f, LineHeight)), font, SoftTextColor, TextAlignmentOptions.TopLeft, "ON");
            return row;
        }

        /// <summary>Wires the task 4.3 rows and the settings event channel into a SettingsMenu.</summary>
        public static void WireSettingsToggles(SettingsMenu settings, MenuRow shake, TMP_Text shakeValue, MenuRow vSync, TMP_Text vSyncValue,
            VoidEventChannelSO settingsChanged)
        {
            var settingsObject = new SerializedObject(settings);
            settingsObject.FindProperty("_screenShakeButton").objectReferenceValue = shake.GetComponent<Button>();
            settingsObject.FindProperty("_screenShakeValue").objectReferenceValue = shakeValue;
            settingsObject.FindProperty("_vSyncButton").objectReferenceValue = vSync.GetComponent<Button>();
            settingsObject.FindProperty("_vSyncValue").objectReferenceValue = vSyncValue;
            settingsObject.FindProperty("_settingsChanged").objectReferenceValue = settingsChanged;
            settingsObject.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The 7 × 7 px white star (task 4.4b); StarRow tints it lit or dim.</summary>
        public const string StarSpritePath = "Assets/_Project/Art/Sprites/UI/spr_ui_star.png";
        public const float StarSize = 7f;

        /// <summary>
        /// Loads the star sprite, first fixing its import settings (Sprite, 100 PPU like the other UI sprites so one
        /// sprite pixel is one canvas unit, Point, no compression). Call it after opening any scene: a sprite loaded
        /// before EditorSceneManager.OpenScene can come back as a dead reference. Null when the file is missing.
        /// </summary>
        public static Sprite LoadStarSprite(string builderName)
        {
            if (AssetImporter.GetAtPath(StarSpritePath) is not TextureImporter importer)
            {
                Debug.LogWarning($"{builderName}: {StarSpritePath} not found. Copy it from the task 4.4b zip.");
                return null;
            }

            bool isChanged = importer.textureType != TextureImporterType.Sprite
                || importer.spriteImportMode != SpriteImportMode.Single
                || !Mathf.Approximately(importer.spritePixelsPerUnit, 100f)
                || importer.filterMode != FilterMode.Point
                || importer.textureCompression != TextureImporterCompression.Uncompressed
                || importer.mipmapEnabled;
            if (isChanged)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(StarSpritePath);
        }

        /// <summary>
        /// Three stars side by side (StarRow), <paramref name="scale"/> × 7 px each with a 1 px × scale gap,
        /// placed by its corner at <paramref name="anchor"/> (also the pivot), e.g. TopRight in a level row.
        /// </summary>
        public static StarRow CreateStarRow(string name, Transform parent, Vector2 anchor, Vector2 position, int scale, Sprite sprite)
        {
            float size = StarSize * scale;
            float step = size + scale;
            RectTransform rowRect = CreateRect(name, parent, anchor, anchor, position, new Vector2(3f * step - scale, size));
            var row = rowRect.gameObject.AddComponent<StarRow>();
            var images = new Image[3];
            for (int i = 0; i < images.Length; i++)
            {
                // Pivot in the middle, so a star can pop (scale) around its own centre.
                RectTransform star = CreateRect("Star" + (i + 1), rowRect, TopLeft, Centre,
                    new Vector2(i * step + size * 0.5f, -size * 0.5f), new Vector2(size, size));
                images[i] = CreateImage(star, Color.white);
                images[i].sprite = sprite;
            }

            var rowObject = new SerializedObject(row);
            SerializedProperty stars = rowObject.FindProperty("_stars");
            stars.arraySize = images.Length;
            for (int i = 0; i < images.Length; i++)
            {
                stars.GetArrayElementAtIndex(i).objectReferenceValue = images[i];
            }

            rowObject.ApplyModifiedPropertiesWithoutUndo();
            row.Show(0);
            return row;
        }

        public static Selectable AsSelectable(this MenuRow row)
        {
            return row.GetComponent<Selectable>();
        }

        public static TMP_FontAsset FindFont(string folder)
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { folder });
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

        public static T LoadAsset<T>(string path, string builderName) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Debug.LogWarning($"{builderName}: {path} not found, set it by hand.");
            }

            return asset;
        }

        private static MenuRow AddMenuRow(RectTransform row, TMP_FontAsset font, string label, Cues cues, bool isButton,
            float labelWidth, out TMP_Text labelText)
        {
            TMP_Text marker = AddText(CreateRect("Marker", row, TopLeft, TopLeft, Vector2.zero, new Vector2(6f, LineHeight)),
                font, AccentColor, TextAlignmentOptions.TopLeft, ">");
            marker.enabled = false;
            labelText = AddText(CreateRect("Label", row, TopLeft, TopLeft, new Vector2(8f, 0f), new Vector2(labelWidth, LineHeight)),
                font, SoftTextColor, TextAlignmentOptions.TopLeft, label);

            var menuRow = row.gameObject.AddComponent<MenuRow>();
            var rowObject = new SerializedObject(menuRow);
            rowObject.FindProperty("_label").objectReferenceValue = labelText;
            rowObject.FindProperty("_marker").objectReferenceValue = marker;
            rowObject.FindProperty("_normalColor").colorValue = SoftTextColor;
            rowObject.FindProperty("_selectedColor").colorValue = AccentColor;
            rowObject.FindProperty("_dimmedColor").colorValue = MissingColor;
            rowObject.FindProperty("_moveCue").objectReferenceValue = cues.Move;
            rowObject.FindProperty("_confirmCue").objectReferenceValue = isButton ? cues.Confirm : null;
            rowObject.ApplyModifiedPropertiesWithoutUndo();
            return menuRow;
        }

        private static void SetNoNavigation(Selectable selectable)
        {
            Navigation navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.None;
            selectable.navigation = navigation;
        }
    }
}
