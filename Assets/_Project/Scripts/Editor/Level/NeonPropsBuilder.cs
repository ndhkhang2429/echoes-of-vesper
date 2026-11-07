using System;
using EchoGame.Gameplay.Environment;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Build Neon Sign And Traffic Light Prefabs (task 2.17). Builds, in
    /// Prefabs/Environment/Signs:
    /// - one NeonSign_* prefab per animated Warped City banner: NeonFlicker on the root, a "Visual" child with the
    ///   banner frames (SpriteFrameAnimator, unlit so it glows at night) and a coloured "Glow" light (a copy of NeonLight);
    /// - TrafficLight: a short street light whose panel cycles green → amber → red (TrafficLightCycle).
    /// Also creates Data/Settings/NeonFlicker_Undercity and TrafficLight_Undercity the first time (never
    /// overwritten). Running it again rebuilds the prefabs in place: copies already placed in scenes update.
    /// Everything uses Order in Layer -9: in front of the background and the ground, behind puzzle objects,
    /// terminals, fragments, Wren and echoes.
    /// </summary>
    internal static class NeonPropsBuilder
    {
        private const string MenuName = "Build Neon Sign And Traffic Light Prefabs";
        private const string PrefabFolder = "Assets/_Project/Prefabs/Environment/Signs";
        private const string NeonLightPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private const string FlickerPath = "Assets/_Project/Data/Settings/NeonFlicker_Undercity.asset";
        private const string TrafficLightPath = "Assets/_Project/Data/Settings/TrafficLight_Undercity.asset";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string PoleSpritePath = "Assets/_Project/Art/Sprites/Environment/spr_traffic_light.png";
        private const string PanelSpritePath = "Assets/_Project/Art/Sprites/Environment/spr_traffic_panel.png";
        private const string Wc1Props = "Assets/ThirdParty/WarpedCity/ENVIRONMENT/props/";
        private const string Wc2Props = "Assets/ThirdParty/WarpedCity2/Environmet/props/";
        private const int SortingOrder = -9;
        private const float PixelsPerUnit = 16f;
        // Height of the panel centre above the floor in spr_traffic_light (pivot at the bottom), in units.
        private const float PanelHeight = 49.5f / PixelsPerUnit;

        private static readonly Color Pink = new Color32(255, 79, 168, 255);
        private static readonly Color Cyan = new Color32(85, 224, 255, 255);
        private static readonly Color Red = new Color32(255, 79, 109, 255);
        private static readonly Color Violet = new Color32(160, 112, 255, 255);
        private static readonly Color Green = new Color32(140, 240, 140, 255);

        private readonly struct Sign
        {
            public readonly string Name;
            public readonly string Folder;
            public readonly Color Glow;

            public Sign(string name, string folder, Color glow)
            {
                Name = name;
                Folder = folder;
                Glow = glow;
            }
        }

        private static readonly Sign[] Signs =
        {
            new Sign("Coke", Wc1Props + "banner-coke", Pink),
            new Sign("Kanji", Wc1Props + "banner-neon", Cyan),
            new Sign("Side", Wc1Props + "banner-side", Pink),
            new Sign("Sushi", Wc1Props + "banner-sushi", Green),
            new Sign("Big", Wc1Props + "banner-big", Green),
            new Sign("Scroll", Wc1Props + "banner-scroll", Cyan),
            new Sign("Screen", Wc2Props + "banner-a", Red),
            new Sign("Life", Wc2Props + "banner-b", Red),
            new Sign("Box", Wc2Props + "banner-c", Cyan),
            new Sign("Bars", Wc2Props + "banner-d", Red),
            new Sign("Mini", Wc2Props + "banner-e", Violet),
        };

        [MenuItem("EchoGame/Level/Build Neon Sign And Traffic Light Prefabs")]
        private static void Build()
        {
            var neonLight = AssetDatabase.LoadAssetAtPath<GameObject>(NeonLightPath);
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            var pole = AssetDatabase.LoadAssetAtPath<Sprite>(PoleSpritePath);
            var panel = AssetDatabase.LoadAssetAtPath<Sprite>(PanelSpritePath);
            if (neonLight == null || unlit == null || pole == null || panel == null)
            {
                EditorUtility.DisplayDialog(MenuName, "Needs:\n- " + NeonLightPath + "\n- " + UnlitMaterialPath + "\n- " + PoleSpritePath
                    + "\n- " + PanelSpritePath + "\n(Texture Type Sprite)", "OK");
                return;
            }

            var report = new System.Text.StringBuilder();
            NeonFlickerSO flicker = LoadOrCreate<NeonFlickerSO>(FlickerPath, report, null);
            TrafficLightSO cycle = LoadOrCreate<TrafficLightSO>(TrafficLightPath, report, so => so.Configure(new[]
            {
                new TrafficLightSO.Phase("Green", new Color32(80, 255, 140, 255), 5f),
                new TrafficLightSO.Phase("Amber", new Color32(255, 180, 60, 255), 1.2f),
                new TrafficLightSO.Phase("Red", new Color32(255, 60, 80, 255), 5f),
            }));

            EnsureFolder(PrefabFolder);
            int built = 0;
            foreach (Sign sign in Signs)
            {
                Sprite[] frames = LoadFrames(sign.Folder);
                if (frames.Length == 0)
                {
                    report.AppendLine("Skipped " + sign.Name + ": no sprites in " + sign.Folder);
                    continue;
                }

                BuildSign(sign, frames, flicker, neonLight, unlit);
                built++;
            }

            report.AppendLine($"Built {built} neon sign prefabs in {PrefabFolder}.");
            BuildTrafficLight(cycle, pole, panel, neonLight, unlit);
            report.AppendLine("Built TrafficLight prefab.");

            AssetDatabase.SaveAssets();
            Debug.Log($"{MenuName}:\n{report}");
            EditorUtility.DisplayDialog(MenuName, report.ToString(), "OK");
        }

        private static void BuildSign(Sign sign, Sprite[] frames, NeonFlickerSO flicker, GameObject neonLight, Material unlit)
        {
            var root = new GameObject("NeonSign_" + sign.Name);
            try
            {
                // The sprite sits on a child so a sign with an odd pixel width or height can be nudged half a
                // pixel: then a root placed on whole or half tiles keeps every pixel on the grid.
                var visual = new GameObject("Visual");
                visual.transform.SetParent(root.transform, false);
                Rect pixels = frames[0].rect;
                visual.transform.localPosition = new Vector3(
                    (int)pixels.width % 2 == 1 ? 0.5f / PixelsPerUnit : 0f,
                    (int)pixels.height % 2 == 1 ? 0.5f / PixelsPerUnit : 0f,
                    0f);

                var spriteRenderer = visual.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = frames[0];
                spriteRenderer.sharedMaterial = unlit;
                spriteRenderer.sortingOrder = SortingOrder;

                var animator = visual.AddComponent<SpriteFrameAnimator>();
                animator.SetFrames(frames, flicker.FramesPerSecond);

                Vector2 size = frames[0].bounds.size;
                Behaviour glow = AddGlow(root.transform, "Glow", neonLight, sign.Glow, Vector2.zero, Mathf.Max(size.x, size.y) * 0.75f + 1f, 1f);

                var neon = root.AddComponent<NeonFlicker>();
                neon.Setup(flicker, new[] { spriteRenderer }, glow != null ? new[] { glow } : new Behaviour[0]);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/NeonSign_" + sign.Name + ".prefab");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static void BuildTrafficLight(TrafficLightSO cycle, Sprite pole, Sprite panel, GameObject neonLight, Material unlit)
        {
            var root = new GameObject("TrafficLight");
            try
            {
                var poleRenderer = root.AddComponent<SpriteRenderer>();
                poleRenderer.sprite = pole;
                poleRenderer.sortingOrder = SortingOrder;

                var panelObject = new GameObject("Panel");
                panelObject.transform.SetParent(root.transform, false);
                var panelRenderer = panelObject.AddComponent<SpriteRenderer>();
                panelRenderer.sprite = panel;
                panelRenderer.sharedMaterial = unlit;
                panelRenderer.sortingOrder = SortingOrder + 1;

                var lights = new Behaviour[cycle.PhaseCount];
                for (int i = 0; i < lights.Length; i++)
                {
                    TrafficLightSO.Phase phase = cycle.GetPhase(i);
                    lights[i] = AddGlow(root.transform, "Glow_" + phase.Name, neonLight, phase.Color, new Vector2(0f, PanelHeight), 2f, 0.9f);
                }

                root.AddComponent<TrafficLightCycle>().Setup(cycle, panelRenderer, lights);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/TrafficLight.prefab");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        // A plain copy of the NeonLight prefab (a point Light 2D), recoloured. Light2D lives in URP, which this
        // assembly does not reference, so its fields are set by name.
        private static Behaviour AddGlow(Transform parent, string name, GameObject neonLight, Color color, Vector2 position, float radius, float intensity)
        {
            var glow = (GameObject)PrefabUtility.InstantiatePrefab(neonLight);
            PrefabUtility.UnpackPrefabInstance(glow, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            glow.name = name;
            glow.transform.SetParent(parent, false);
            glow.transform.localPosition = new Vector3(position.x, position.y, 0f);

            Behaviour light = null;
            foreach (Behaviour behaviour in glow.GetComponents<Behaviour>())
            {
                if (behaviour != null && behaviour.GetType().Name == "Light2D")
                {
                    light = behaviour;
                }
            }

            if (light == null)
            {
                return null;
            }

            var serialized = new SerializedObject(light);
            SetFloat(serialized, "m_Intensity", intensity);
            SetFloat(serialized, "m_PointLightOuterRadius", radius);
            SetFloat(serialized, "m_PointLightInnerRadius", Mathf.Min(0.5f, radius * 0.25f));
            SerializedProperty colorProperty = serialized.FindProperty("m_Color");
            if (colorProperty != null)
            {
                colorProperty.colorValue = color;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return light;
        }

        private static void SetFloat(SerializedObject serialized, string property, float value)
        {
            SerializedProperty found = serialized.FindProperty(property);
            if (found != null)
            {
                found.floatValue = value;
            }
        }

        private static Sprite[] LoadFrames(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return new Sprite[0];
            }

            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folder });
            var paths = new string[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            }

            // banner-a1, banner-a2... in order.
            Array.Sort(paths, StringComparer.Ordinal);
            var frames = new System.Collections.Generic.List<Sprite>(paths.Length);
            foreach (string path in paths)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null)
                {
                    frames.Add(sprite);
                }
            }

            return frames.ToArray();
        }

        private static T LoadOrCreate<T>(string path, System.Text.StringBuilder report, Action<T> configure) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                report.AppendLine("Settings: " + path + " already exists, kept as is.");
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            configure?.Invoke(asset);
            AssetDatabase.CreateAsset(asset, path);
            report.AppendLine("Settings: created " + path + ".");
            return asset;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            int slash = folder.LastIndexOf('/');
            EnsureFolder(folder.Substring(0, slash));
            AssetDatabase.CreateFolder(folder.Substring(0, slash), folder.Substring(slash + 1));
        }
    }
}
