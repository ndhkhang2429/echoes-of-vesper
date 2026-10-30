using EchoGame.Core.Events;
using EchoGame.Gameplay.Narrative;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Narrative
{
    /// <summary>
    /// Builds Prefabs/Narrative/Terminal.prefab in one click (menu EchoGame → Narrative → Build Terminal Prefab):
    /// a Warped City control box with ARC's face floating above it as a hologram, an "E" prompt,
    /// a trigger area on layer Interactable and a wired TerminalTrigger. Each placed terminal only needs its
    /// Dialogue. The prefab's pivot is at its feet, and every sprite edge sits on a whole game pixel.
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class TerminalPrefabBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/Narrative/Terminal.prefab";
        private const string PropsFolder = "Assets/ThirdParty/WarpedCity/ENVIRONMENT/props/";
        private const string BasePath = PropsFolder + "control-box-1.png";
        private const string FaceFolder = PropsFolder + "monitorface/monitor-face-";
        private const int FaceFrameCount = 4;
        private const string PromptPath = "Assets/_Project/Art/Sprites/Narrative/spr_prompt_e.png";
        private const string EventsFolder = "Assets/_Project/Data/Events/";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        private const float PixelsPerUnit = 16f;
        // Sorting Layer Default: behind Wren and echoes (0), in front of ground (-10) and decor (-20).
        private const int BaseOrder = -5;
        private const int ScreenOrder = -4;
        private const int PromptOrder = 20;
        // Gaps in game pixels.
        private const int ScreenGap = 2;
        private const int PromptGap = 3;
        // Trigger area in tiles: as wide as the box, two tiles high.
        private static readonly Vector2 TriggerSize = new Vector2(2f, 2f);

        [MenuItem("EchoGame/Narrative/Build Terminal Prefab")]
        private static void Build()
        {
            var baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BasePath);
            var faces = new Sprite[FaceFrameCount];
            bool hasFaces = true;
            for (int i = 0; i < FaceFrameCount; i++)
            {
                faces[i] = AssetDatabase.LoadAssetAtPath<Sprite>(FaceFolder + (i + 1) + ".png");
                hasFaces &= faces[i] != null;
            }

            Sprite prompt = PreparePromptSprite();
            if (baseSprite == null || !hasFaces || prompt == null)
            {
                EditorUtility.DisplayDialog("Build Terminal Prefab",
                    "Missing files. Needed:\n- " + BasePath + "\n- " + FaceFolder + "1…4.png\n- " + PromptPath, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog("Build Terminal Prefab",
                    "Terminal.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_Project/Prefabs/Narrative"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Narrative");
            }

            GameObject root = BuildHierarchy(baseSprite, faces, prompt);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool isSaved);
            Object.DestroyImmediate(root);

            if (!isSaved)
            {
                Debug.LogError($"Could not save {PrefabPath}.");
                return;
            }

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"Built {PrefabPath}. Place it on the ground and set its Dialogue.", prefab);
        }

        private static GameObject BuildHierarchy(Sprite baseSprite, Sprite[] faces, Sprite prompt)
        {
            var root = new GameObject("Terminal");
            root.layer = LayerMask.NameToLayer("Interactable");
            var trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = TriggerSize;
            trigger.offset = new Vector2(0f, TriggerSize.y * 0.5f);
            var terminal = root.AddComponent<TerminalTrigger>();

            // Stack from the feet up, each piece centred on whole pixels.
            int baseHeight = Mathf.RoundToInt(baseSprite.rect.height);
            int screenBottom = baseHeight + ScreenGap;
            int screenHeight = Mathf.RoundToInt(faces[0].rect.height);
            int promptBottom = screenBottom + screenHeight + PromptGap;

            SpriteRenderer baseRenderer = CreateSprite("Base", root.transform, baseSprite, 0, BaseOrder);
            SpriteRenderer screen = CreateSprite("Screen", root.transform, faces[0], screenBottom, ScreenOrder);
            // The hologram glows: unlit, so it stays bright in dark corners.
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            if (unlit != null)
            {
                screen.sharedMaterial = unlit;
            }

            SpriteRenderer promptRenderer = CreateSprite("Prompt", root.transform, prompt, promptBottom, PromptOrder);
            if (unlit != null)
            {
                promptRenderer.sharedMaterial = unlit;
            }

            promptRenderer.gameObject.SetActive(false);

            var terminalObject = new SerializedObject(terminal);
            terminalObject.FindProperty("_readerLayers").intValue = LayerMask.GetMask("Player");
            terminalObject.FindProperty("_dialogueRequested").objectReferenceValue =
                LoadAsset<DialogueEventChannelSO>(EventsFolder + "EVT_DialogueRequested.asset");
            terminalObject.FindProperty("_dialogueToggled").objectReferenceValue =
                LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_DialogueToggled.asset");
            terminalObject.FindProperty("_screen").objectReferenceValue = screen;
            SerializedProperty framesProperty = terminalObject.FindProperty("_faceFrames");
            framesProperty.arraySize = faces.Length;
            for (int i = 0; i < faces.Length; i++)
            {
                framesProperty.GetArrayElementAtIndex(i).objectReferenceValue = faces[i];
            }

            terminalObject.FindProperty("_prompt").objectReferenceValue = promptRenderer.gameObject;
            terminalObject.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        // Places a sprite centred on x = 0 with its bottom edge bottomPixels above the root,
        // so its edges land on whole game pixels whatever its size and pivot.
        private static SpriteRenderer CreateSprite(string name, Transform parent, Sprite sprite, int bottomPixels, int order)
        {
            var go = new GameObject(name);
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            int width = Mathf.RoundToInt(sprite.rect.width);
            float left = -Mathf.Floor(width * 0.5f);
            go.transform.localPosition = new Vector3(
                (left + sprite.pivot.x) / PixelsPerUnit,
                (bottomPixels + sprite.pivot.y) / PixelsPerUnit,
                0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        // World sprite: 16 pixels per unit like every level sprite, Point filter, no compression.
        private static Sprite PreparePromptSprite()
        {
            if (AssetImporter.GetAtPath(PromptPath) is not TextureImporter importer)
            {
                return null;
            }

            bool isChanged = importer.textureType != TextureImporterType.Sprite
                || importer.spriteImportMode != SpriteImportMode.Single
                || !Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit)
                || importer.filterMode != FilterMode.Point
                || importer.textureCompression != TextureImporterCompression.Uncompressed
                || importer.mipmapEnabled;
            if (isChanged)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = PixelsPerUnit;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(PromptPath);
        }

        private static T LoadAsset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Debug.LogWarning($"Build Terminal Prefab: {path} not found, set it on TerminalTrigger by hand.");
            }

            return asset;
        }
    }
}
