using System;
using EchoGame.Core.Audio;
using EchoGame.Gameplay.Narrative;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EchoGame.Editor.Narrative
{
    /// <summary>
    /// Builds Prefabs/Narrative/MemoryFragment.prefab in one click (menu EchoGame → Narrative → Build Memory
    /// Fragment Prefab): a small glowing shard that bobs and shimmers (unlit sprite + Light 2D), slow motes
    /// rising around it, a burst of sparks when collected, a trigger on layer Pickup and a wired
    /// MemoryFragment. Each placed copy only needs its Fragment. The pivot is the centre of the shard.
    /// Running it again rebuilds the prefab from scratch, so hand edits to it are lost.
    /// </summary>
    public static class MemoryFragmentPrefabBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/Narrative/MemoryFragment.prefab";
        private const string SpriteFolder = "Assets/_Project/Art/Sprites/Narrative/";
        private const string FramePrefix = SpriteFolder + "spr_fragment_";
        private const int FrameCount = 4;
        // Shimmer loop: the shard rests, then a glint sweeps across it (frames 1–3).
        private static readonly int[] FrameSequence = { 0, 0, 0, 0, 0, 1, 2, 3 };
        private const string SparkPath = SpriteFolder + "spr_fragment_spark.png";
        private const string EventPath = "Assets/_Project/Data/Events/EVT_FragmentCollected.asset";
        private const string CuePath = "Assets/_Project/Data/Audio/Cue_FragmentCollect.asset";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string Light2DTypeName = "UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime";
        private const string LayerName = "Pickup";

        private const float PixelsPerUnit = 16f;
        // Sorting Layer Default: in front of terminals (-5, -4), behind Wren and echoes (0).
        private const int SpriteOrder = -2;
        private const int MotesOrder = -3;
        private const int BurstOrder = 21;
        private const float TriggerRadius = 0.6f;

        private static readonly Color AccentColor = new Color32(232, 160, 255, 255);
        private static readonly Color SparkColor = new Color32(255, 240, 255, 255);

        [MenuItem("EchoGame/Narrative/Build Memory Fragment Prefab")]
        private static void Build()
        {
            int layer = LayerMask.NameToLayer(LayerName);
            if (layer < 0)
            {
                EditorUtility.DisplayDialog("Build Memory Fragment Prefab",
                    "Layer \"" + LayerName + "\" does not exist. Add it in Project Settings → Tags and Layers first.", "OK");
                return;
            }

            var frames = new Sprite[FrameCount];
            bool hasFrames = true;
            for (int i = 0; i < FrameCount; i++)
            {
                frames[i] = PrepareSprite(FramePrefix + i + ".png");
                hasFrames &= frames[i] != null;
            }

            Sprite spark = PrepareSprite(SparkPath);
            if (!hasFrames || spark == null)
            {
                EditorUtility.DisplayDialog("Build Memory Fragment Prefab",
                    "Missing files. Needed:\n- " + FramePrefix + "0…3.png\n- " + SparkPath, "OK");
                return;
            }

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (exists && !EditorUtility.DisplayDialog("Build Memory Fragment Prefab",
                    "MemoryFragment.prefab already exists. Rebuild it? Changes made to it by hand will be lost.", "Rebuild", "Cancel"))
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_Project/Prefabs/Narrative"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Narrative");
            }

            GameObject root = BuildHierarchy(layer, frames, spark);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool isSaved);
            Object.DestroyImmediate(root);

            if (!isSaved)
            {
                Debug.LogError($"Could not save {PrefabPath}.");
                return;
            }

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"Built {PrefabPath}. Place it in a level and set its Fragment.", prefab);
        }

        private static GameObject BuildHierarchy(int layer, Sprite[] frames, Sprite spark)
        {
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);

            var root = new GameObject("MemoryFragment");
            root.layer = layer;
            var trigger = root.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = TriggerRadius;
            var fragment = root.AddComponent<MemoryFragment>();

            // Shard: centred on the root; a 16 × 16 sprite with a centre pivot keeps its edges on whole pixels.
            var visual = new GameObject("Visual");
            visual.layer = layer;
            visual.transform.SetParent(root.transform, false);
            var sprite = visual.AddComponent<SpriteRenderer>();
            sprite.sprite = frames[0];
            sprite.sortingOrder = SpriteOrder;
            if (unlit != null)
            {
                sprite.sharedMaterial = unlit;
            }

            Behaviour glow = AddGlow(visual.transform, layer);
            ParticleSystem motes = CreateMotes(root.transform, layer, spark, unlit);
            ParticleSystem burst = CreateBurst(root.transform, layer, spark, unlit);

            var fragmentObject = new SerializedObject(fragment);
            fragmentObject.FindProperty("_collectedBy").intValue = LayerMask.GetMask("Player");
            fragmentObject.FindProperty("_fragmentCollected").objectReferenceValue = LoadAsset<FragmentEventChannelSO>(EventPath);
            fragmentObject.FindProperty("_visual").objectReferenceValue = visual.transform;
            fragmentObject.FindProperty("_sprite").objectReferenceValue = sprite;
            SerializedProperty framesProperty = fragmentObject.FindProperty("_frames");
            framesProperty.arraySize = FrameSequence.Length;
            for (int i = 0; i < FrameSequence.Length; i++)
            {
                framesProperty.GetArrayElementAtIndex(i).objectReferenceValue = frames[FrameSequence[i]];
            }

            fragmentObject.FindProperty("_glow").objectReferenceValue = glow;
            fragmentObject.FindProperty("_motes").objectReferenceValue = motes;
            fragmentObject.FindProperty("_burst").objectReferenceValue = burst;
            fragmentObject.FindProperty("_collectCue").objectReferenceValue = LoadAsset<AudioCueSO>(CuePath);
            fragmentObject.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        // Point Light 2D on the Default sorting layer. Added by type name: the Editor assembly
        // does not reference URP, and only this builder needs it.
        private static Behaviour AddGlow(Transform parent, int layer)
        {
            Type lightType = Type.GetType(Light2DTypeName);
            if (lightType == null)
            {
                Debug.LogWarning("Build Memory Fragment Prefab: Light 2D not found, the fragment has no glow.");
                return null;
            }

            var go = new GameObject("Glow");
            go.layer = layer;
            go.transform.SetParent(parent, false);
            var light = (Behaviour)go.AddComponent(lightType);
            var lightObject = new SerializedObject(light);
            SetInt(lightObject, "m_LightType", 3); // Point
            SetColor(lightObject, "m_Color", AccentColor);
            SetFloat(lightObject, "m_Intensity", 0.9f);
            SetFloat(lightObject, "m_PointLightInnerRadius", 0.2f);
            SetFloat(lightObject, "m_PointLightOuterRadius", 2f);
            SetFloat(lightObject, "m_FalloffIntensity", 0.75f);
            SerializedProperty shadows = lightObject.FindProperty("m_ShadowsEnabled");
            if (shadows != null)
            {
                shadows.boolValue = false;
            }

            SerializedProperty layers = lightObject.FindProperty("m_ApplyToSortingLayers");
            if (layers != null && layers.isArray)
            {
                layers.arraySize = 1;
                layers.GetArrayElementAtIndex(0).intValue = SortingLayer.NameToID("Default");
            }

            lightObject.ApplyModifiedPropertiesWithoutUndo();
            return light;
        }

        // A few 1 px motes drifting up around the shard, always on until collected.
        private static ParticleSystem CreateMotes(Transform parent, int layer, Sprite spark, Material material)
        {
            ParticleSystem system = CreateParticles("Motes", parent, layer, spark, material, MotesOrder);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.duration = 2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.6f);
            main.startSpeed = 0f;
            main.startSize = 1f / PixelsPerUnit;
            main.startColor = AccentColor;
            main.maxParticles = 12;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 4f;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.4f;

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            SetFadeOut(system);
            return system;
        }

        // Sparks flying out once when Wren collects it.
        private static ParticleSystem CreateBurst(Transform parent, int layer, Sprite spark, Material material)
        {
            ParticleSystem system = CreateParticles("Burst", parent, layer, spark, material, BurstOrder);
            ParticleSystem.MainModule main = system.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
            main.startSize = 2f / PixelsPerUnit;
            main.startColor = new ParticleSystem.MinMaxGradient(AccentColor, SparkColor);
            main.maxParticles = 24;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)16) });

            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.1f;

            ParticleSystem.LimitVelocityOverLifetimeModule limit = system.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.limit = 0.5f;
            limit.dampen = 0.15f;

            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.5f));

            SetFadeOut(system);
            return system;
        }

        private static ParticleSystem CreateParticles(string name, Transform parent, int layer, Sprite spark, Material material, int order)
        {
            var go = new GameObject(name);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            var system = go.AddComponent<ParticleSystem>();
            // Settings can only change while it is stopped.
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;
            main.startRotation = 0f;

            // Square pixel sprite as the particle, through the sprite material like every level sprite.
            ParticleSystem.TextureSheetAnimationModule sheet = system.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.AddSprite(spark);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = order;
            if (material != null)
            {
                renderer.sharedMaterial = material;
            }

            return system;
        }

        private static void SetFadeOut(ParticleSystem system)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = gradient;
        }

        // World sprite: 16 pixels per unit like every level sprite, Point filter, no compression.
        private static Sprite PrepareSprite(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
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

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void SetInt(SerializedObject target, string property, int value)
        {
            SerializedProperty found = target.FindProperty(property);
            if (found != null)
            {
                found.intValue = value;
            }
        }

        private static void SetFloat(SerializedObject target, string property, float value)
        {
            SerializedProperty found = target.FindProperty(property);
            if (found != null)
            {
                found.floatValue = value;
            }
        }

        private static void SetColor(SerializedObject target, string property, Color value)
        {
            SerializedProperty found = target.FindProperty(property);
            if (found != null)
            {
                found.colorValue = value;
            }
        }

        private static T LoadAsset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Debug.LogWarning($"Build Memory Fragment Prefab: {path} not found, set it on MemoryFragment by hand.");
            }

            return asset;
        }
    }
}
