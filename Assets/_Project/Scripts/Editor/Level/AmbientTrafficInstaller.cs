using EchoGame.Editor.UI;
using EchoGame.Gameplay.Environment;
using EchoGame.UI.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Install Flying Traffic (task 2.17). In one click:
    /// 1. creates Data/Settings/AmbientTraffic_Undercity.asset (red car, yellow bike, truck; a far and a near lane)
    ///    if it does not exist yet. An existing asset is never overwritten, so your tuning is kept;
    /// 2. adds a "Traffic" child with AmbientTraffic to Prefabs/Level/Background_Undercity, so all five
    ///    Khu 1 levels get cars (they all use that background prefab);
    /// 3. adds a "Traffic" object with MenuTraffic to the main menu backdrop, between the Far and Mid layers.
    /// Running it again skips whatever is already there.
    /// </summary>
    internal static class AmbientTrafficInstaller
    {
        private const string MenuName = "Install Flying Traffic";
        private const string ConfigPath = "Assets/_Project/Data/Settings/AmbientTraffic_Undercity.asset";
        private const string BackgroundPrefabPath = "Assets/_Project/Prefabs/Level/Background_Undercity.prefab";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string VehicleFolder = "Assets/ThirdParty/WarpedCity/SPRITES/vehicles/";
        private const string TrafficName = "Traffic";

        [MenuItem("EchoGame/Level/Install Flying Traffic")]
        private static void Install()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            string previousScene = SceneManager.GetActiveScene().path;
            var report = new System.Text.StringBuilder();

            AmbientTrafficSO config = LoadOrCreateConfig(report);
            if (config == null)
            {
                EditorUtility.DisplayDialog(MenuName, report.ToString(), "OK");
                return;
            }

            report.AppendLine(InstallInBackground(config));
            report.AppendLine(InstallInMainMenu(config));

            if (!string.IsNullOrEmpty(previousScene) && SceneManager.GetActiveScene().path != previousScene)
            {
                EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
            }

            Debug.Log($"{MenuName}:\n{report}", config);
            EditorUtility.DisplayDialog(MenuName, report.ToString(), "OK");
        }

        /// <summary>Loads the Undercity traffic settings, creating them with default values the first time.</summary>
        internal static AmbientTrafficSO LoadOrCreateConfig(System.Text.StringBuilder report)
        {
            var config = AssetDatabase.LoadAssetAtPath<AmbientTrafficSO>(ConfigPath);
            if (config != null)
            {
                report?.AppendLine("Settings: " + ConfigPath + " already exists, kept as is.");
                return config;
            }

            Sprite red = LoadVehicle("v-red.png", report);
            Sprite yellow = LoadVehicle("v-yellow.png", report);
            Sprite truck = LoadVehicle("v-truck.png", report);
            if (red == null || yellow == null || truck == null)
            {
                return null;
            }

            config = ScriptableObject.CreateInstance<AmbientTrafficSO>();
            config.Configure(
                new[]
                {
                    new AmbientTrafficSO.Vehicle(red, 1f),
                    new AmbientTrafficSO.Vehicle(yellow, 1f),
                    // The truck is 16 tiles long: rarer, so it stays a surprise.
                    new AmbientTrafficSO.Vehicle(truck, 0.5f),
                },
                new[]
                {
                    // Default layer, below Decor (-20): in front of the Background-layer skyline, behind the level. Follow 0.5 and the
                    // 0.7 near scale are the user's tuning after playtesting (07/11/2026).
                    new AmbientTrafficSO.Lane("Far", 1f, 0.375f, new Color(0.42f, 0.42f, 0.58f, 1f), 0.5f, -27, new Vector2(24f, 36f)),
                    new AmbientTrafficSO.Lane("Near", 1f, 0.7f, new Color(0.68f, 0.68f, 0.82f, 1f), 0.5f, -23, new Vector2(40f, 64f)),
                });
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            report?.AppendLine("Settings: created " + ConfigPath + ".");
            return config;
        }

        private static Sprite LoadVehicle(string file, System.Text.StringBuilder report)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(VehicleFolder + file);
            if (sprite == null)
            {
                report?.AppendLine("Missing sprite " + VehicleFolder + file + " (Texture Type must be Sprite).");
            }

            return sprite;
        }

        private static string InstallInBackground(AmbientTrafficSO config)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(BackgroundPrefabPath) == null)
            {
                return "Background: " + BackgroundPrefabPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(BackgroundPrefabPath);
            try
            {
                if (root.GetComponentInChildren<AmbientTraffic>(true) != null)
                {
                    return "Background_Undercity: already has Traffic, skipped.";
                }

                var traffic = new GameObject(TrafficName);
                traffic.transform.SetParent(root.transform, false);
                var component = traffic.AddComponent<AmbientTraffic>();

                var serialized = new SerializedObject(component);
                serialized.FindProperty("_config").objectReferenceValue = config;
                serialized.FindProperty("_material").objectReferenceValue = FindBackgroundMaterial(root);
                serialized.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, BackgroundPrefabPath);
                return "Background_Undercity: added Traffic (all 5 levels).";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // The cars use the same (lit) material as the city layers, so the level lights treat them alike.
        private static Material FindBackgroundMaterial(GameObject root)
        {
            foreach (SpriteRenderer layer in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (layer.sharedMaterial != null)
                {
                    return layer.sharedMaterial;
                }
            }

            return null;
        }

        private static string InstallInMainMenu(AmbientTrafficSO config)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath) == null)
            {
                return "Main menu: " + MainMenuScenePath + " not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            // Opening a scene unloads unused assets, which can leave a just-created settings asset as a dead
            // reference (this left MainMenu's Config empty the first time). Load it again from disk.
            config = AssetDatabase.LoadAssetAtPath<AmbientTrafficSO>(ConfigPath);
            Transform backdrop = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                backdrop = root.transform.Find("Frame/Backdrop");
                if (backdrop != null)
                {
                    break;
                }
            }

            if (backdrop == null)
            {
                return "Main menu: no MainMenu/Frame/Backdrop object found.";
            }

            MenuTraffic existing = backdrop.GetComponentInChildren<MenuTraffic>(true);
            if (existing != null)
            {
                var existingObject = new SerializedObject(existing);
                SerializedProperty configProperty = existingObject.FindProperty("_config");
                if (configProperty.objectReferenceValue != null)
                {
                    return "Main menu: already has Traffic, skipped.";
                }

                configProperty.objectReferenceValue = config;
                existingObject.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                return "Main menu: Traffic had no Config, fixed.";
            }

            AddMenuTraffic(backdrop, config);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "Main menu: added Traffic between Far and Mid.";
        }

        /// <summary>
        /// Adds the menu traffic right above the Far layer of a menu backdrop. Also used by
        /// MainMenuSceneBuilder, so a rebuilt main menu keeps its cars.
        /// </summary>
        internal static void AddMenuTraffic(Transform backdrop, AmbientTrafficSO config)
        {
            RectTransform traffic = MenuBuildKit.CreateStretch(TrafficName, backdrop, 0f, 0f, 0f, 0f);
            Transform far = backdrop.Find("Far");
            traffic.SetSiblingIndex(far != null ? far.GetSiblingIndex() + 1 : Mathf.Min(1, backdrop.childCount - 1));

            var component = traffic.gameObject.AddComponent<MenuTraffic>();
            var serialized = new SerializedObject(component);
            serialized.FindProperty("_config").objectReferenceValue = config;
            serialized.FindProperty("_area").objectReferenceValue = traffic;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
