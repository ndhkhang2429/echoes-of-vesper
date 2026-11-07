using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Hazards;
using EchoGame.Gameplay.Puzzle;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Puzzle
{
    /// <summary>
    /// Builds the Khu 2 puzzle prefabs in Prefabs/Puzzle (task 3.1).
    /// Menu EchoGame → Puzzle → Build Moving Platform Prefab: MovingPlatform
    /// - root on the Ground layer, scale 3 × 0.5 (= size in tiles), kinematic Rigidbody2D (interpolated),
    ///   solid BoxCollider2D 1 × 1, MovingPlatform listening through Logic_Or, no sources yet;
    /// - child "Visual": spr_moving_platform drawn Tiled at true pixel size (PixelSpriteFit), same material
    ///   and sorting as the door.
    /// Menu EchoGame → Puzzle → Build Laser Barrier Prefabs: LaserBarrier (vertical, scale 1 × 4) and
    /// LaserBarrier_Horizontal (scale 4 × 1)
    /// - root on the Hazard layer: trigger BoxCollider2D 4 px thick + Hazard + LaserBarrier (Logic_Or);
    /// - "Beam" (unlit, glows at night, hidden while off) behind "Housing" (emitters at both ends), both PixelSpriteFit;
    /// - "Glow": a red copy of the NeonLight prefab (Light 2D), switched with the beam.
    /// Every prefab gets a SignalAudio with the door's sounds. Running a menu again rebuilds its prefabs in place
    /// (same GUID): copies already in scenes keep their position, scale, stops and sources (scene overrides).
    /// </summary>
    internal static class PuzzleMechanismBuilder
    {
        private const string PlatformMenuName = "Build Moving Platform Prefab";
        private const string LaserMenuName = "Build Laser Barrier Prefabs";
        private const string PrefabFolder = "Assets/_Project/Prefabs/Puzzle/";
        private const string SpriteFolder = "Assets/_Project/Art/Sprites/Puzzle/";
        private const string PlatformSpritePath = SpriteFolder + "spr_moving_platform.png";
        private const string LogicOrPath = "Assets/_Project/Data/Settings/Logic_Or.asset";
        private const string DoorPrefabPath = PrefabFolder + "Door.prefab";
        private const string NeonLightPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string GroundLayerName = "Ground";
        private const string HazardLayerName = "Hazard";
        private const float BeamThickness = 0.25f;
        private const float LaserLength = 4f;
        private static readonly Vector3 PlatformScale = new Vector3(3f, 0.5f, 1f);
        private static readonly Color LaserGlow = new Color32(255, 59, 92, 255);

        [MenuItem("EchoGame/Puzzle/" + PlatformMenuName)]
        private static void BuildMovingPlatform()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlatformSpritePath);
            var logic = AssetDatabase.LoadAssetAtPath<ActivationLogicSO>(LogicOrPath);
            SpriteRenderer doorVisual = FindDoorVisual();
            int groundLayer = LayerMask.NameToLayer(GroundLayerName);
            if (sprite == null || logic == null || doorVisual == null || groundLayer < 0)
            {
                EditorUtility.DisplayDialog(PlatformMenuName, "Needs:\n- " + PlatformSpritePath + " (Texture Type Sprite)\n- "
                    + LogicOrPath + "\n- " + DoorPrefabPath + " with a Visual child\n- layer " + GroundLayerName, "OK");
                return;
            }

            var root = new GameObject("MovingPlatform");
            try
            {
                root.layer = groundLayer;
                root.transform.localScale = PlatformScale;

                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                root.AddComponent<BoxCollider2D>();

                SpriteRenderer renderer = AddFittedSprite(root.transform, "Visual", sprite, doorVisual.sharedMaterial, doorVisual, 0);

                var platform = root.AddComponent<MovingPlatform>();
                var serialized = new SerializedObject(platform);
                serialized.FindProperty("_logic").objectReferenceValue = logic;
                serialized.FindProperty("_renderer").objectReferenceValue = renderer;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AddDoorAudio(root);

                string path = PrefabFolder + "MovingPlatform.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + path + ".";
                Debug.Log($"{PlatformMenuName}: {report}");
                EditorUtility.DisplayDialog(PlatformMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [MenuItem("EchoGame/Puzzle/" + LaserMenuName)]
        private static void BuildLaserBarriers()
        {
            var logic = AssetDatabase.LoadAssetAtPath<ActivationLogicSO>(LogicOrPath);
            SpriteRenderer doorVisual = FindDoorVisual();
            var neonLight = AssetDatabase.LoadAssetAtPath<GameObject>(NeonLightPath);
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            Sprite housingV = LoadSprite("spr_laser_housing_v");
            Sprite beamV = LoadSprite("spr_laser_beam_v");
            Sprite housingH = LoadSprite("spr_laser_housing_h");
            Sprite beamH = LoadSprite("spr_laser_beam_h");
            if (logic == null || doorVisual == null || neonLight == null || unlit == null || hazardLayer < 0
                || housingV == null || beamV == null || housingH == null || beamH == null)
            {
                EditorUtility.DisplayDialog(LaserMenuName, "Needs:\n- " + SpriteFolder + "spr_laser_housing_v/_h, spr_laser_beam_v/_h (Sprite)\n- "
                    + LogicOrPath + "\n- " + DoorPrefabPath + " with a Visual child\n- " + NeonLightPath + "\n- " + UnlitMaterialPath
                    + "\n- layer " + HazardLayerName, "OK");
                return;
            }

            BuildLaser("LaserBarrier", new Vector3(1f, LaserLength, 1f), new Vector2(BeamThickness, 1f),
                housingV, beamV, logic, doorVisual, unlit, neonLight, hazardLayer);
            BuildLaser("LaserBarrier_Horizontal", new Vector3(LaserLength, 1f, 1f), new Vector2(1f, BeamThickness),
                housingH, beamH, logic, doorVisual, unlit, neonLight, hazardLayer);
            AssetDatabase.SaveAssets();

            string report = "Built " + PrefabFolder + "LaserBarrier.prefab and LaserBarrier_Horizontal.prefab.";
            Debug.Log($"{LaserMenuName}: {report}");
            EditorUtility.DisplayDialog(LaserMenuName, report, "OK");
        }

        private static void BuildLaser(string name, Vector3 scale, Vector2 colliderSize, Sprite housing, Sprite beam,
            ActivationLogicSO logic, SpriteRenderer doorVisual, Material unlit, GameObject neonLight, int hazardLayer)
        {
            var root = new GameObject(name);
            try
            {
                root.layer = hazardLayer;
                root.transform.localScale = scale;

                var area = root.AddComponent<BoxCollider2D>();
                area.isTrigger = true;
                area.size = colliderSize;
                root.AddComponent<Hazard>();

                // The beam sits behind the housing, so the emitters cover its ends.
                SpriteRenderer beamRenderer = AddFittedSprite(root.transform, "Beam", beam, unlit, doorVisual, 0);
                AddFittedSprite(root.transform, "Housing", housing, doorVisual.sharedMaterial, doorVisual, 1);
                Behaviour glow = AddGlow(root.transform, neonLight, hazardLayer);

                var laser = root.AddComponent<LaserBarrier>();
                var serialized = new SerializedObject(laser);
                serialized.FindProperty("_logic").objectReferenceValue = logic;
                serialized.FindProperty("_beam").objectReferenceValue = beamRenderer;
                serialized.FindProperty("_glow").objectReferenceValue = glow;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AddDoorAudio(root);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + name + ".prefab");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static SpriteRenderer AddFittedSprite(Transform parent, string name, Sprite sprite, Material material,
            SpriteRenderer sortingFrom, int orderOffset)
        {
            var child = new GameObject(name);
            child.layer = parent.gameObject.layer;
            child.transform.SetParent(parent, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingLayerID = sortingFrom.sortingLayerID;
            renderer.sortingOrder = sortingFrom.sortingOrder + orderOffset;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            child.AddComponent<PixelSpriteFit>();
            return renderer;
        }

        // A red copy of the NeonLight prefab (a point Light 2D). Light2D lives in URP, which this assembly does
        // not reference, so its fields are set by name (same as NeonPropsBuilder).
        private static Behaviour AddGlow(Transform parent, GameObject neonLight, int layer)
        {
            var glow = (GameObject)PrefabUtility.InstantiatePrefab(neonLight);
            PrefabUtility.UnpackPrefabInstance(glow, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            glow.name = "Glow";
            glow.layer = layer;
            glow.transform.SetParent(parent, false);
            glow.transform.localPosition = Vector3.zero;
            Vector3 scale = parent.localScale;
            glow.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f);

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
            SetFloat(serialized, "m_Intensity", 0.8f);
            SetFloat(serialized, "m_PointLightOuterRadius", LaserLength * 0.5f + 1.5f);
            SetFloat(serialized, "m_PointLightInnerRadius", 0.5f);
            SerializedProperty color = serialized.FindProperty("m_Color");
            if (color != null)
            {
                color.colorValue = LaserGlow;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return light;
        }

        // Same on / off sounds as the door, so every Khu 2 mechanism is heard switching.
        private static void AddDoorAudio(GameObject root)
        {
            var door = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
            SignalAudio doorAudio = door != null ? door.GetComponent<SignalAudio>() : null;
            var audio = root.AddComponent<SignalAudio>();
            if (doorAudio == null)
            {
                return;
            }

            var from = new SerializedObject(doorAudio);
            var to = new SerializedObject(audio);
            to.FindProperty("_onCue").objectReferenceValue = from.FindProperty("_onCue").objectReferenceValue;
            to.FindProperty("_offCue").objectReferenceValue = from.FindProperty("_offCue").objectReferenceValue;
            to.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(SerializedObject serialized, string property, float value)
        {
            SerializedProperty found = serialized.FindProperty(property);
            if (found != null)
            {
                found.floatValue = value;
            }
        }

        private static Sprite LoadSprite(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + fileName + ".png");
        }

        private static SpriteRenderer FindDoorVisual()
        {
            var door = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
            Transform visual = door != null ? door.transform.Find("Visual") : null;
            return visual != null ? visual.GetComponent<SpriteRenderer>() : null;
        }
    }
}
