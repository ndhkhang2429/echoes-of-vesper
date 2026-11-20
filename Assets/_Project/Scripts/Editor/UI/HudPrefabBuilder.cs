using EchoGame.Core.Events;
using EchoGame.Gameplay.Level;
using EchoGame.UI.Common;
using EchoGame.UI.Hud;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Builds Prefabs/UI/Hud.prefab in one click (menu EchoGame → UI → Build HUD Prefab):
    /// the overlay canvas, the echo slots, the run time bar and the level name banner, with the
    /// HUD sprites' import settings fixed and every reference wired except the LevelManager,
    /// which is set where the prefab is placed (inside LevelRig).
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class HudPrefabBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/Hud.prefab";
        private const string SlotFullPath = "Assets/_Project/Art/Sprites/UI/spr_ui_echo_full.png";
        private const string SlotEmptyPath = "Assets/_Project/Art/Sprites/UI/spr_ui_echo_empty.png";
        private const string FontFolder = "Assets/_Project/Fonts/Silkscreen";
        private const string EventsFolder = "Assets/_Project/Data/Events/";

        // UI sprites use 100 pixels per unit, the canvas default, so one sprite pixel is one canvas unit.
        private const float UiSpritePixelsPerUnit = 100f;
        // Above the level, below the Boot fade (Sort Order 1000), so fades cover the HUD too.
        private const int CanvasSortOrder = 10;

        // Layout in game pixels, on the 384 × 216 reference resolution.
        private static readonly Vector2 FrameSize = new Vector2(384f, 216f);
        private const float EdgeMargin = 8f;
        private const float SlotSize = 11f;
        private const float SlotStep = 12f;
        private static readonly Vector2 TimeBarSize = new Vector2(124f, 5f);
        private const float TimeBarTop = 11f;
        private const float LevelNameY = 48f;
        private const float LevelNameFontSize = 16f;
        private static readonly Vector2 LevelNameSize = new Vector2(384f, 24f);

        private static readonly Color TimeBarBackColor = new Color32(11, 11, 26, 200);
        private static readonly Color TimeFillColor = new Color32(232, 238, 248, 255);
        private static readonly Color LevelNameColor = new Color32(232, 238, 248, 255);
        private static readonly Color ShadowColor = new Color32(11, 11, 26, 255);
        // Key hint, bottom right: dim so it never competes with the level.
        private const string KeyHintName = "KeyHint";
        private const string KeyHintText = "F END RUN   Q UNDO ECHO   R RESTART";
        private const float KeyHintFontSize = 8f;
        private static readonly Vector2 KeyHintSize = new Vector2(240f, 10f);
        private static readonly Color KeyHintColor = new Color32(150, 150, 180, 170);
        // Skip hint of the level preview (task 4.1b): same spot as the key hint, which hides meanwhile; brighter.
        private const string SkipHintName = "SkipHint";
        private const string SkipHintText = "PRESS ANY KEY TO SKIP";
        private static readonly Color SkipHintColor = new Color32(232, 238, 248, 230);

        [MenuItem("EchoGame/UI/Build HUD Prefab")]
        private static void Build()
        {
            TMP_FontAsset font = FindFont();
            Sprite slotFull = PrepareSprite(SlotFullPath);
            Sprite slotEmpty = PrepareSprite(SlotEmptyPath);
            if (font == null || slotFull == null || slotEmpty == null)
            {
                EditorUtility.DisplayDialog("Build HUD Prefab",
                    "Missing files. Needed:\n- a TextMeshPro Font Asset inside " + FontFolder
                    + "\n- " + SlotFullPath + "\n- " + SlotEmptyPath, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog("Build HUD Prefab",
                    "Hud.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
            {
                return;
            }

            GameObject root = BuildHierarchy(font, slotFull, slotEmpty);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool isSaved);
            Object.DestroyImmediate(root);

            if (!isSaved)
            {
                Debug.LogError($"Could not save {PrefabPath}.");
                return;
            }

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"Built {PrefabPath}. Put it inside LevelRig and set Level Manager on its HudPresenter.", prefab);
        }

        /// <summary>
        /// Adds the F / Q / R key hint to the existing Hud.prefab without rebuilding it, so LevelRig's
        /// nested Hud keeps its LevelManager reference. Does nothing if the hint is already there.
        /// </summary>
        [MenuItem("EchoGame/UI/Add Key Hint To HUD")]
        private static void AddKeyHintToExistingPrefab()
        {
            TMP_FontAsset font = FindFont();
            if (font == null || AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                EditorUtility.DisplayDialog("Add Key Hint To HUD", "Needs " + PrefabPath + " and a font in " + FontFolder + ".", "OK");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform frame = root.transform.Find("Frame");
                var view = root.GetComponent<HudView>();
                if (frame == null || view == null)
                {
                    Debug.LogError($"{PrefabPath} has no Frame or HudView. Rebuild it with EchoGame → UI → Build HUD Prefab.");
                    return;
                }

                if (frame.Find(KeyHintName) != null)
                {
                    Debug.Log("HUD already has a key hint.");
                    return;
                }

                AddKeyHint((RectTransform)frame, view, font);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                Debug.Log($"Added the key hint to {PrefabPath}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>
        /// Adds the level preview's skip hint to the existing Hud.prefab without rebuilding it (task 4.1b),
        /// so LevelRig's nested Hud keeps its LevelManager reference. Does nothing if it is already there.
        /// </summary>
        [MenuItem("EchoGame/UI/Add Skip Hint To HUD")]
        private static void AddSkipHintToExistingPrefab()
        {
            TMP_FontAsset font = FindFont();
            if (font == null || AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                EditorUtility.DisplayDialog("Add Skip Hint To HUD", "Needs " + PrefabPath + " and a font in " + FontFolder + ".", "OK");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform frame = root.transform.Find("Frame");
                var view = root.GetComponent<HudView>();
                if (frame == null || view == null)
                {
                    Debug.LogError($"{PrefabPath} has no Frame or HudView. Rebuild it with EchoGame → UI → Build HUD Prefab.");
                    return;
                }

                if (frame.Find(SkipHintName) != null)
                {
                    Debug.Log("HUD already has a skip hint.");
                    return;
                }

                AddSkipHint((RectTransform)frame, view, font);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                Debug.Log($"Added the skip hint to {PrefabPath}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // Bottom right of the game frame, right-aligned, one line.
        private static void AddKeyHint(RectTransform frame, HudView view, TMP_FontAsset font)
        {
            GameObject hint = CreateHintText(KeyHintName, KeyHintText, KeyHintColor, frame, font);
            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_keyHint").objectReferenceValue = hint;
            viewObject.ApplyModifiedPropertiesWithoutUndo();
        }

        // Same place as the key hint; hidden until the preview starts.
        private static void AddSkipHint(RectTransform frame, HudView view, TMP_FontAsset font)
        {
            GameObject hint = CreateHintText(SkipHintName, SkipHintText, SkipHintColor, frame, font);
            hint.SetActive(false);
            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_skipHint").objectReferenceValue = hint;
            viewObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateHintText(string name, string content, Color color, RectTransform frame, TMP_FontAsset font)
        {
            var bottomRight = new Vector2(1f, 0f);
            RectTransform rect = CreateRect(name, frame, bottomRight, bottomRight, new Vector2(-EdgeMargin, EdgeMargin - 2f), KeyHintSize);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = KeyHintFontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.BottomRight;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.text = content;
            return rect.gameObject;
        }

        private static GameObject BuildHierarchy(TMP_FontAsset font, Sprite slotFull, Sprite slotEmpty)
        {
            int uiLayer = LayerMask.NameToLayer("UI");

            var root = new GameObject("Hud", typeof(RectTransform));
            root.layer = uiLayer;
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;
            canvas.pixelPerfect = true;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            root.AddComponent<PixelCanvasScaler>();
            var view = root.AddComponent<HudView>();
            var presenter = root.AddComponent<HudPresenter>();

            RectTransform frame = CreateRect("Frame", root.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, FrameSize);

            // Echo slots, top left. Slot 0 (left) is the oldest echo.
            var topLeft = new Vector2(0f, 1f);
            RectTransform slotsRect = CreateRect("EchoSlots", frame, topLeft, topLeft,
                new Vector2(EdgeMargin, -EdgeMargin),
                new Vector2(SlotStep * (LevelDataSO.MaxEchoesLimit - 1) + SlotSize, SlotSize));
            var slots = new Image[LevelDataSO.MaxEchoesLimit];
            for (int i = 0; i < slots.Length; i++)
            {
                RectTransform slotRect = CreateRect("Slot" + i, slotsRect, topLeft, topLeft,
                    new Vector2(SlotStep * i, 0f), new Vector2(SlotSize, SlotSize));
                slots[i] = CreateImage(slotRect, Color.white);
                slots[i].sprite = slotEmpty;
            }

            // Run time bar, top centre, vertically centred on the slots.
            var topCentre = new Vector2(0.5f, 1f);
            RectTransform barRect = CreateRect("TimeBar", frame, topCentre, topCentre, new Vector2(0f, -TimeBarTop), TimeBarSize);
            CreateImage(barRect, TimeBarBackColor);
            var leftMiddle = new Vector2(0f, 0.5f);
            RectTransform fillRect = CreateRect("Fill", barRect, leftMiddle, leftMiddle, new Vector2(1f, 0f),
                new Vector2(TimeBarSize.x - 2f, TimeBarSize.y - 2f));
            Image fill = CreateImage(fillRect, TimeFillColor);

            // Level name banner, upper middle.
            var centre = new Vector2(0.5f, 0.5f);
            RectTransform nameRect = CreateRect("LevelName", frame, centre, centre, new Vector2(0f, LevelNameY), LevelNameSize);
            var nameGroup = nameRect.gameObject.AddComponent<CanvasGroup>();
            nameGroup.alpha = 0f;
            nameGroup.interactable = false;
            nameGroup.blocksRaycasts = false;
            TMP_Text shadow = CreateText("Shadow", nameRect, new Vector2(1f, -1f), font, ShadowColor);
            TMP_Text nameText = CreateText("Text", nameRect, Vector2.zero, font, LevelNameColor);

            var viewObject = new SerializedObject(view);
            SerializedProperty slotsProperty = viewObject.FindProperty("_echoSlots");
            slotsProperty.arraySize = slots.Length;
            for (int i = 0; i < slots.Length; i++)
            {
                slotsProperty.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
            }

            viewObject.FindProperty("_slotFullSprite").objectReferenceValue = slotFull;
            viewObject.FindProperty("_slotEmptySprite").objectReferenceValue = slotEmpty;
            viewObject.FindProperty("_timeFill").objectReferenceValue = fillRect;
            viewObject.FindProperty("_timeFillImage").objectReferenceValue = fill;
            viewObject.FindProperty("_timeFillWidth").intValue = Mathf.RoundToInt(fillRect.sizeDelta.x);
            viewObject.FindProperty("_levelNameGroup").objectReferenceValue = nameGroup;
            viewObject.FindProperty("_levelNameText").objectReferenceValue = nameText;
            viewObject.FindProperty("_levelNameShadow").objectReferenceValue = shadow;
            viewObject.ApplyModifiedPropertiesWithoutUndo();

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_view").objectReferenceValue = view;
            presenterObject.FindProperty("_runStarted").objectReferenceValue = LoadEvent<VoidEventChannelSO>("EVT_RunStarted");
            presenterObject.FindProperty("_runEnded").objectReferenceValue = LoadEvent<VoidEventChannelSO>("EVT_RunEnded");
            presenterObject.FindProperty("_echoCountChanged").objectReferenceValue = LoadEvent<IntEventChannelSO>("EVT_EchoCountChanged");
            presenterObject.FindProperty("_levelCompleted").objectReferenceValue = LoadEvent<LevelDataEventChannelSO>("EVT_LevelCompleted");
            presenterObject.ApplyModifiedPropertiesWithoutUndo();

            AddKeyHint(frame, view, font);
            AddSkipHint(frame, view, font);
            return root;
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

        private static Image CreateImage(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text CreateText(string name, RectTransform parent, Vector2 offset, TMP_FontAsset font, Color color)
        {
            var centre = new Vector2(0.5f, 0.5f);
            RectTransform rect = CreateRect(name, parent, centre, centre, offset, parent.sizeDelta);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = LevelNameFontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.text = "Level Name";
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

        // Pixel-crisp UI sprite: Point filter, no compression, no mipmaps.
        private static Sprite PrepareSprite(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                return null;
            }

            bool isChanged = importer.textureType != TextureImporterType.Sprite
                || importer.spriteImportMode != SpriteImportMode.Single
                || !Mathf.Approximately(importer.spritePixelsPerUnit, UiSpritePixelsPerUnit)
                || importer.filterMode != FilterMode.Point
                || importer.textureCompression != TextureImporterCompression.Uncompressed
                || importer.mipmapEnabled;
            if (isChanged)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = UiSpritePixelsPerUnit;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static T LoadEvent<T>(string assetName) where T : Object
        {
            var channel = AssetDatabase.LoadAssetAtPath<T>(EventsFolder + assetName + ".asset");
            if (channel == null)
            {
                Debug.LogWarning($"Build HUD Prefab: {EventsFolder}{assetName}.asset not found, set it on HudPresenter by hand.");
            }

            return channel;
        }
    }
}
