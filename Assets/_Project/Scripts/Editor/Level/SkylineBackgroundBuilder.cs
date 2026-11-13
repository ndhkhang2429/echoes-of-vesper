using EchoGame.Gameplay.Environment;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Build Skyline Background Prefab (task 3.4): builds Prefabs/Level/Background_Skyline
    /// from two Warped City 2 backgrounds. The root sits on the camera's start position (the level builder
    /// puts it there), each layer is placed around it and follows the camera by its own fraction:
    /// <code>
    /// BG_Sky   solid sky colour, glued to the camera (follow 1)      order -40
    /// BG_Far   back.png   city glow, + red fill below it   (0.9)     order -30
    /// BG_Mid   middle.png towers, + dark fill below it     (0.7)     order -20
    /// </code>
    /// front.png (the near red brick rooftops) is not a background layer: as in the asset author's demo, its middle
    /// building became walkable ground (tile_skyline_tower, '=' in a blueprint), so a background copy would look
    /// like ground the player cannot reach.
    /// The fills keep the layers from showing an edge when the camera moves up or down in a tall level.
    /// All renderers are on the Background sorting layer and use the same material as Background_Undercity.
    /// A "Traffic" child (task 3.5) flies the Khu 1 cars (AmbientTraffic_Undercity settings, created if missing)
    /// behind the level, like Background_Undercity.
    /// Running it again replaces the prefab (same GUID, so scenes keep their instance).
    /// </summary>
    internal static class SkylineBackgroundBuilder
    {
        private const string MenuName = "Build Skyline Background Prefab";
        private const string BackgroundFolder = "Assets/ThirdParty/WarpedCity2/Environmet/background/";
        private const string FillSpritePath = "Assets/_Project/Art/Sprites/Environment/spr_bg_fill.png";
        private const string UndercityPrefabPath = "Assets/_Project/Prefabs/Level/Background_Undercity.prefab";
        private const string PrefabPath = "Assets/_Project/Prefabs/Level/Background_Skyline.prefab";
        private const string SortingLayer = "Background";

        private static readonly Color SkyColor = new Color32(42, 0, 63, 255);      // top row of back.png
        private static readonly Color GlowColor = new Color32(253, 12, 63, 255);   // bottom row of back.png
        private static readonly Color AbyssColor = new Color32(26, 5, 33, 255);    // bottom row of middle.png
        private static readonly Color MidTint = new Color32(235, 225, 240, 255);

        [MenuItem("EchoGame/Level/Build Skyline Background Prefab")]
        private static void Build()
        {
            Sprite back = LoadBackground("back.png");
            Sprite middle = LoadBackground("middle.png");
            var fill = AssetDatabase.LoadAssetAtPath<Sprite>(FillSpritePath);
            if (back == null || middle == null || fill == null)
            {
                EditorUtility.DisplayDialog(MenuName, "Missing sprites. Needed:\n- back.png, middle.png in "
                    + BackgroundFolder + "\n- " + FillSpritePath, "OK");
                return;
            }

            Material material = UndercityMaterial();
            var root = new GameObject("Background_Skyline");
            try
            {
                Layer(root.transform, "BG_Sky", fill, new Vector2(64f, 40f), 0f, SkyColor, -40, Vector2.one, false, material);

                // Low enough that the middle towers hide the foot of the far city (less empty red band).
                Transform far = Layer(root.transform, "BG_Far", back, new Vector2(66f, 10f), 0.25f, Color.white, -30,
                    new Vector2(0.9f, 0.9f), true, material);
                Fill(far, "Glow", fill, new Vector2(66f, 20f), -15f, GlowColor, -30, material);

                Transform mid = Layer(root.transform, "BG_Mid", middle, new Vector2(63f, 10f), -0.75f, MidTint, -20,
                    new Vector2(0.7f, 0.7f), true, material);
                Fill(mid, "Abyss", fill, new Vector2(63f, 20f), -15f, AbyssColor * MidTint, -20, material);
                AddTraffic(root.transform, material);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool saved);
                string message = saved ? "Built " + PrefabPath + "." : "Could not save " + PrefabPath + ".";
                Debug.Log("[Level] " + message);
                EditorUtility.DisplayDialog(MenuName, message
                    + (saved ? "\nRun EchoGame → Level → Build Skyline Levels to put it in the Skyline scenes." : string.Empty), "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // Same settings as Khu 1 (the user's tuning); the cars use the background material so the level light treats them alike.
        private static void AddTraffic(Transform root, Material material)
        {
            AmbientTrafficSO config = AmbientTrafficInstaller.LoadOrCreateConfig(null);
            if (config == null)
            {
                Debug.LogWarning("[Level] Background_Skyline built without Traffic: the car sprites are missing (see Install Flying Traffic).");
                return;
            }

            var traffic = new GameObject("Traffic");
            traffic.transform.SetParent(root, false);
            var component = traffic.AddComponent<AmbientTraffic>();
            var serialized = new SerializedObject(component);
            serialized.FindProperty("_config").objectReferenceValue = config;
            serialized.FindProperty("_material").objectReferenceValue = material;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Draw Mode Tiled needs Mesh Type Full Rect (2.2 set the Undercity backgrounds the same way by hand).
        private static Sprite LoadBackground(string file)
        {
            string path = BackgroundFolder + file;
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (settings.spriteMeshType != SpriteMeshType.FullRect)
                {
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    importer.SetTextureSettings(settings);
                    importer.SaveAndReimport();
                }
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Material UndercityMaterial()
        {
            var undercity = AssetDatabase.LoadAssetAtPath<GameObject>(UndercityPrefabPath);
            SpriteRenderer renderer = undercity != null ? undercity.GetComponentInChildren<SpriteRenderer>(true) : null;
            return renderer != null ? renderer.sharedMaterial : null;
        }

        private static Transform Layer(Transform parent, string name, Sprite sprite, Vector2 size, float y, Color color,
            int order, Vector2 follow, bool loopX, Material material)
        {
            Transform layer = Fill(parent, name, sprite, size, y, color, order, material);
            var parallax = layer.gameObject.AddComponent<ParallaxLayer>();
            var serialized = new SerializedObject(parallax);
            serialized.FindProperty("_follow").vector2Value = follow;
            serialized.FindProperty("_loopX").boolValue = loopX;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return layer;
        }

        private static Transform Fill(Transform parent, string name, Sprite sprite, Vector2 size, float y, Color color,
            int order, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.color = color;
            renderer.sortingLayerName = SortingLayer;
            renderer.sortingOrder = order;
            if (material != null)
            {
                renderer.sharedMaterial = material;
            }

            return go.transform;
        }
    }
}
