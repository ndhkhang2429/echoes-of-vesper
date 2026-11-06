using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Add Undercity Lights And Wall Text (task 2.16): puts the NeonLight prefabs of
    /// 1-1, 1-3, 1-4, 1-5 under each scene's Lights object at the places chosen in 2.15 (step 4 table), and the
    /// "19:47" scratches on the wall of 1-4. A level whose Lights object already has children is skipped, so
    /// running it twice adds nothing. Decor facades are still painted by hand on the Decor tilemap.
    /// Do not run Build Graybox Levels afterwards: it clears Lights.
    /// </summary>
    internal static class UndercityDecorator
    {
        private const string MenuName = "Add Undercity Lights And Wall Text";
        private const string ScenesFolder = "Assets/_Project/Scenes/Levels/";
        private const string NeonPrefabPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private const string FontFolder = "Assets/_Project/Fonts/Silkscreen";

        private static readonly Color Pink = new Color32(255, 79, 168, 255);
        private static readonly Color Cyan = new Color32(85, 224, 255, 255);
        private static readonly Color Red = new Color32(255, 79, 109, 255);
        private static readonly Color Violet = new Color32(160, 112, 255, 255);
        private static readonly Color ScratchColor = new Color32(255, 79, 109, 120);

        private struct Neon
        {
            public Vector2 Position;
            public Color Color;

            public Neon(float x, float y, Color color)
            {
                Position = new Vector2(x, y);
                Color = color;
            }
        }

        private struct Scratch
        {
            public Vector2 Position;
            public float Size;
            public float Angle;

            public Scratch(float x, float y, float size, float angle)
            {
                Position = new Vector2(x, y);
                Size = size;
                Angle = angle;
            }
        }

        [MenuItem("EchoGame/Level/Add Undercity Lights And Wall Text")]
        private static void Decorate()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var neonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(NeonPrefabPath);
            TMP_FontAsset font = FindFont();
            if (neonPrefab == null || font == null)
            {
                EditorUtility.DisplayDialog(MenuName, "Needs " + NeonPrefabPath + " and a TMP font in " + FontFolder + ".", "OK");
                return;
            }

            var report = new System.Text.StringBuilder();
            report.AppendLine(DecorateLevel("Level_1-1", neonPrefab, font, new[]
            {
                new Neon(6f, 7f, Pink), new Neon(22f, 6f, Red), new Neon(34f, 11f, Pink), new Neon(48f, 6f, Cyan),
            }, null));
            report.AppendLine(DecorateLevel("Level_1-3", neonPrefab, font, new[]
            {
                new Neon(7f, 6f, Pink), new Neon(19f, 9f, Pink), new Neon(34f, 11f, Cyan),
            }, null));
            report.AppendLine(DecorateLevel("Level_1-4", neonPrefab, font, new[]
            {
                new Neon(13f, 6f, Pink), new Neon(31f, 7f, Violet), new Neon(28f, 13f, Pink), new Neon(45f, 13f, Cyan),
            }, new[]
            {
                new Scratch(25f, 5f, 6f, 0f), new Scratch(9f, 8f, 4f, 5f), new Scratch(38f, 6f, 3f, -8f),
            }));
            report.AppendLine(DecorateLevel("Level_1-5", neonPrefab, font, new[]
            {
                new Neon(5f, 10f, Pink), new Neon(22f, 6f, Red), new Neon(41f, 6f, Violet), new Neon(53f, 8f, Cyan),
            }, null));

            Debug.Log($"{MenuName}:\n{report}");
            EditorUtility.DisplayDialog(MenuName, report.ToString(), "OK");
        }

        private static string DecorateLevel(string sceneName, GameObject neonPrefab, TMP_FontAsset font, Neon[] neons, Scratch[] scratches)
        {
            string path = ScenesFolder + sceneName + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                return sceneName + ": scene not found.";
            }

            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Transform lights = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name == "Lights")
                {
                    lights = root.transform;
                }
            }

            if (lights == null)
            {
                return sceneName + ": no Lights object at the scene root.";
            }

            if (lights.childCount > 0)
            {
                return sceneName + ": Lights already has children, skipped.";
            }

            for (int i = 0; i < neons.Length; i++)
            {
                var neon = (GameObject)PrefabUtility.InstantiatePrefab(neonPrefab, lights);
                neon.name = i == 0 ? "NeonLight" : $"NeonLight ({i})";
                neon.transform.position = new Vector3(neons[i].Position.x, neons[i].Position.y, 0f);
                SetLightColor(neon, neons[i].Color);
            }

            if (scratches != null)
            {
                for (int i = 0; i < scratches.Length; i++)
                {
                    AddScratch(scene, font, scratches[i], i);
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return $"{sceneName}: {neons.Length} lights" + (scratches != null ? $", {scratches.Length} wall texts" : string.Empty) + ".";
        }

        // Light2D lives in URP, which this assembly does not reference: set its colour by property name.
        private static void SetLightColor(GameObject neon, Color color)
        {
            System.Type lightType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
            Component light = lightType != null ? neon.GetComponentInChildren(lightType, true) : null;
            if (light == null)
            {
                return;
            }

            var lightObject = new SerializedObject(light);
            SerializedProperty colorProperty = lightObject.FindProperty("m_Color");
            if (colorProperty != null)
            {
                colorProperty.colorValue = color;
                lightObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void AddScratch(Scene scene, TMP_FontAsset font, Scratch scratch, int index)
        {
            var go = new GameObject(index == 0 ? "WallText_1947" : $"WallText_1947 ({index})");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = new Vector3(scratch.Position.x, scratch.Position.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, scratch.Angle);
            var text = go.AddComponent<TextMeshPro>();
            text.font = font;
            text.text = "19:47";
            text.fontSize = scratch.Size;
            text.color = ScratchColor;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(6f, 2f);
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = -15;
        }

        private static TMP_FontAsset FindFont()
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { FontFolder });
            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }
    }
}
