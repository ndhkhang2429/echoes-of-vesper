using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Common;
using EchoGame.UI.Dialogue;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Builds Prefabs/UI/DialogueBox.prefab in one click (menu EchoGame → UI → Build Dialogue Box Prefab):
    /// an overlay canvas above the HUD with the box at the bottom of the game frame (name, portrait,
    /// three lines of body text, next mark), every reference wired.
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class DialogueBoxPrefabBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/DialogueBox.prefab";
        private const string FontFolder = "Assets/_Project/Fonts/Tiny5";
        private const string EventsFolder = "Assets/_Project/Data/Events/";
        private const string InputReaderPath = "Assets/_Project/Data/Settings/InputReader.asset";
        private const string OpenCuePath = "Assets/_Project/Data/Audio/Cue_DialogueOpen.asset";

        // Above the HUD (10), below the Boot fade (1000).
        private const int CanvasSortOrder = 20;

        // Layout in game pixels, on the 384 × 216 reference resolution.
        private static readonly Vector2 FrameSize = new Vector2(384f, 216f);
        private static readonly Vector2 BoxSize = new Vector2(368f, 50f);
        private const float BoxBottom = 8f;
        private const float Padding = 6f;
        private const float PaddingTop = 5f;
        private const float PaddingBottom = 4f;
        private static readonly Vector2 PortraitFrameSize = new Vector2(25f, 22f);
        private static readonly Vector2 PortraitSize = new Vector2(21f, 18f);
        private const float FontSize = 8f;
        // Tiny5 lines are 9 px tall at size 8; 12.5 % of the font size adds 1 px between lines.
        private const float LineSpacing = 12.5f;
        private const float NameHeight = 10f;

        private static readonly Color BorderColor = new Color32(120, 220, 255, 255);
        private static readonly Color BackColor = new Color32(11, 11, 26, 235);
        private static readonly Color PortraitBorderColor = new Color32(46, 90, 107, 255);
        private static readonly Color PortraitBackColor = new Color32(5, 20, 30, 255);
        private static readonly Color BodyColor = new Color32(232, 238, 248, 255);

        [MenuItem("EchoGame/UI/Build Dialogue Box Prefab")]
        private static void Build()
        {
            TMP_FontAsset font = FindFont();
            if (font == null)
            {
                EditorUtility.DisplayDialog("Build Dialogue Box Prefab",
                    "Missing file. Needed: a TextMeshPro Font Asset inside " + FontFolder, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog("Build Dialogue Box Prefab",
                    "DialogueBox.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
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
            Debug.Log($"Built {PrefabPath}. Put it inside LevelRig (next to Hud).", prefab);
        }

        private static GameObject BuildHierarchy(TMP_FontAsset font)
        {
            int uiLayer = LayerMask.NameToLayer("UI");

            var root = new GameObject("DialogueBox", typeof(RectTransform));
            root.layer = uiLayer;
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;
            canvas.pixelPerfect = true;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            root.AddComponent<PixelCanvasScaler>();
            var view = root.AddComponent<DialogueView>();
            var presenter = root.AddComponent<DialoguePresenter>();

            var centre = new Vector2(0.5f, 0.5f);
            RectTransform frame = CreateRect("Frame", root.transform, centre, centre, Vector2.zero, FrameSize);

            // The box, bottom centre of the game frame: a 1 px border around a dark panel.
            var bottomCentre = new Vector2(0.5f, 0f);
            RectTransform box = CreateRect("Box", frame, bottomCentre, bottomCentre, new Vector2(0f, BoxBottom), BoxSize);
            var group = box.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            CreateImage(box, BorderColor);
            RectTransform back = CreateStretch("Back", box, 1f, 1f, 1f, 1f);
            CreateImage(back, BackColor);

            // Portrait, top left inside the box: 1 px frame, 1 px gap, then the 21 × 18 face.
            var topLeft = new Vector2(0f, 1f);
            RectTransform portraitFrame = CreateRect("PortraitFrame", box, topLeft, topLeft,
                new Vector2(Padding, -PaddingTop), PortraitFrameSize);
            CreateImage(portraitFrame, PortraitBorderColor);
            RectTransform portraitBack = CreateStretch("Back", portraitFrame, 1f, 1f, 1f, 1f);
            CreateImage(portraitBack, PortraitBackColor);
            RectTransform portraitRect = CreateRect("Portrait", portraitFrame, centre, centre, Vector2.zero, PortraitSize);
            Image portrait = CreateImage(portraitRect, Color.white);
            portrait.preserveAspect = false;

            // Content: name on top, body below. Its left edge moves when there is no portrait.
            float contentLeftWithPortrait = Padding + PortraitFrameSize.x + Padding;
            RectTransform content = CreateStretch("Content", box, contentLeftWithPortrait, Padding, PaddingTop, PaddingBottom);
            RectTransform nameRect = CreateRect("Name", content, topLeft, topLeft, Vector2.zero, new Vector2(200f, NameHeight));
            TMP_Text nameText = AddText(nameRect, font, BodyColor, TextAlignmentOptions.TopLeft, "ARC");
            RectTransform bodyRect = CreateStretch("Body", content, 0f, 0f, NameHeight, 0f);
            TMP_Text bodyText = AddText(bodyRect, font, BodyColor, TextAlignmentOptions.TopLeft,
                "Body text, up to three lines. It types out letter by letter.");
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            bodyText.lineSpacing = LineSpacing;

            // Next mark, bottom right inside the box.
            var bottomRight = new Vector2(1f, 0f);
            RectTransform markRect = CreateRect("NextMark", box, bottomRight, bottomRight,
                new Vector2(-Padding + 1f, PaddingBottom), new Vector2(8f, 9f));
            TMP_Text nextMark = AddText(markRect, font, BorderColor, TextAlignmentOptions.TopRight, "▼");

            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_group").objectReferenceValue = group;
            viewObject.FindProperty("_content").objectReferenceValue = content;
            viewObject.FindProperty("_contentLeft").intValue = Mathf.RoundToInt(Padding);
            viewObject.FindProperty("_contentLeftWithPortrait").intValue = Mathf.RoundToInt(contentLeftWithPortrait);
            viewObject.FindProperty("_nameText").objectReferenceValue = nameText;
            viewObject.FindProperty("_portraitFrame").objectReferenceValue = portraitFrame.gameObject;
            viewObject.FindProperty("_portrait").objectReferenceValue = portrait;
            viewObject.FindProperty("_bodyText").objectReferenceValue = bodyText;
            viewObject.FindProperty("_nextMark").objectReferenceValue = nextMark;
            viewObject.ApplyModifiedPropertiesWithoutUndo();

            var presenterObject = new SerializedObject(presenter);
            presenterObject.FindProperty("_view").objectReferenceValue = view;
            presenterObject.FindProperty("_inputReader").objectReferenceValue = LoadAsset<InputReaderSO>(InputReaderPath);
            presenterObject.FindProperty("_dialogueRequested").objectReferenceValue =
                LoadAsset<DialogueEventChannelSO>(EventsFolder + "EVT_DialogueRequested.asset");
            presenterObject.FindProperty("_dialogueToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_DialogueToggled.asset");
            presenterObject.FindProperty("_openCue").objectReferenceValue = LoadAsset<AudioCueSO>(OpenCuePath);
            presenterObject.ApplyModifiedPropertiesWithoutUndo();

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
                Debug.LogWarning($"Build Dialogue Box Prefab: {path} not found, set it on DialoguePresenter by hand.");
            }

            return asset;
        }
    }
}
