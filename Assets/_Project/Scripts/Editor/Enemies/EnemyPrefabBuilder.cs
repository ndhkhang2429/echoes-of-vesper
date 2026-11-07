using EchoGame.Core.Audio;
using EchoGame.Gameplay.Enemies;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Hazards;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Enemies
{
    /// <summary>
    /// Builds the enemy prefabs in Prefabs/Enemies (task 3.2), plus the settings and audio cues they use
    /// when those are missing (existing assets are never overwritten, so tuning done in the Inspector stays).
    /// Menu EchoGame → Enemies → Build Drone Prefab: Drone
    /// - root on the Hazard layer: kinematic Rigidbody2D (interpolated), trigger CircleCollider2D (the hitbox),
    ///   Hazard, DroneBrain (Enemy_Drone settings), EnemyAnimator, EnemyAudio; Level Manager left empty
    ///   (drag it in every scene);
    /// - child "Visual": the first Warped City drone frame (the others spin it round), lit like Wren, bobbing 2 px;
    /// - child "Explosion": enemy-explosion frames (OneShotFlipbook), unlit so it glows at night.
    /// Menu EchoGame → Enemies → Build Cop Prefab: EnemyBullet, then Cop
    /// - EnemyBullet: Hazard layer, kinematic Rigidbody2D, trigger CircleCollider2D radius 3 px, EnemyProjectile;
    ///   "Visual" (enemy-shoot frames, unlit) and "Hit" (shot-hit frames, OneShotFlipbook, unlit);
    /// - Cop: root at the feet, Hazard layer, kinematic Rigidbody2D, trigger BoxCollider2D 0.875 × 3.125 above the feet,
    ///   Hazard, CopBrain (Enemy_Cop settings, EnemyBullet), EnemyAnimator (idle: cop/idle 1–2, run: cop/run 1–10,
    ///   aim: cop/idle 3), EnemyAudio; "Visual" 2 units up (the 64 px sprite's centre).
    /// Running a menu again rebuilds the prefab in place (same GUID): copies in scenes keep their position,
    /// route and Level Manager (scene overrides).
    /// </summary>
    internal static class EnemyPrefabBuilder
    {
        private const string DroneMenuName = "Build Drone Prefab";
        private const string PrefabFolder = "Assets/_Project/Prefabs/Enemies/";
        private const string SettingsFolder = "Assets/_Project/Data/Settings/";
        private const string CueFolder = "Assets/_Project/Data/Audio/";
        private const string SfxFolder = "Assets/_Project/Audio/SFX/";
        private const string CopMenuName = "Build Cop Prefab";
        private const string WarpedCityMisc = "Assets/ThirdParty/WarpedCity/SPRITES/misc/";
        private const string WarpedCity2Sprites = "Assets/ThirdParty/WarpedCity2/Sprites/";
        private const string WrenPrefabPath = "Assets/_Project/Prefabs/Player/Wren.prefab";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string HazardLayerName = "Hazard";
        private const int EnemySortingOrder = 1;
        private const float DroneHitRadius = 0.75f;
        private const float DroneBobAmplitude = 0.125f;
        private const float DroneBobPerSecond = 1.2f;
        private const float BulletHitRadius = 0.1875f;
        private static readonly Vector2 CopHitboxSize = new Vector2(0.875f, 3.125f);
        private const float CopVisualHeight = 2f;

        [MenuItem("EchoGame/Enemies/" + DroneMenuName)]
        private static void BuildDrone()
        {
            Sprite[] droneFrames = LoadFrames(WarpedCityMisc + "drone/drone-", 4);
            Sprite[] explosionFrames = LoadFrames(WarpedCityMisc + "enemy-explosion/enemy-explosion-", 6);
            SpriteRenderer wrenVisual = FindWrenVisual();
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            if (droneFrames == null || explosionFrames == null || wrenVisual == null || unlit == null || hazardLayer < 0)
            {
                EditorUtility.DisplayDialog(DroneMenuName, "Needs:\n- " + WarpedCityMisc + "drone/drone-1..4.png and enemy-explosion/enemy-explosion-1..6.png (Sprite)\n- "
                    + WrenPrefabPath + " with a Visual child\n- " + UnlitMaterialPath + "\n- layer " + HazardLayerName, "OK");
                return;
            }

            DroneSettingsSO settings = LoadOrCreateSettings<DroneSettingsSO>("Enemy_Drone");
            AudioCueSO alertCue = LoadOrCreateCue("Cue_EnemyAlert", "sfx_enemy_alert_01", 0.7f, 0f);
            AudioCueSO explodeCue = LoadOrCreateCue("Cue_EnemyExplode", "sfx_enemy_explode_01", 0.85f, 0.06f);

            var root = new GameObject("Drone");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<CircleCollider2D>();
                hitbox.isTrigger = true;
                hitbox.radius = DroneHitRadius;
                root.AddComponent<Hazard>();

                SpriteRenderer visual = AddSprite(root.transform, "Visual", droneFrames[0], wrenVisual.sharedMaterial, wrenVisual, EnemySortingOrder);
                OneShotFlipbook explosion = AddExplosion(root.transform, explosionFrames, unlit, wrenVisual);

                var brain = root.AddComponent<DroneBrain>();
                var serializedBrain = new SerializedObject(brain);
                serializedBrain.FindProperty("_settings").objectReferenceValue = settings;
                serializedBrain.FindProperty("_hitbox").objectReferenceValue = hitbox;
                serializedBrain.ApplyModifiedPropertiesWithoutUndo();

                // One frame only: the source frames spin the drone round; it hovers (bobs) instead.
                AddAnimator(root, brain, visual, explosion, new[] { droneFrames[0] }, null, null, 10f, DroneBobAmplitude);
                AddAudio(root, brain, alertCue, explodeCue, null);

                string path = PrefabFolder + "Drone.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + path + ".";
                Debug.Log($"{DroneMenuName}: {report}");
                EditorUtility.DisplayDialog(DroneMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [MenuItem("EchoGame/Enemies/" + CopMenuName)]
        private static void BuildCop()
        {
            Sprite[] idleFrames = LoadFrames(WarpedCity2Sprites + "cop/idle/cop", 3);
            Sprite[] runFrames = LoadFrames(WarpedCity2Sprites + "cop/run/cop", 10);
            Sprite[] bulletFrames = LoadFrames(WarpedCity2Sprites + "enemy-shoot/enemy-shoot", 3);
            Sprite[] hitFrames = LoadFrames(WarpedCityMisc + "shot-hit/shot-hit-", 3);
            SpriteRenderer wrenVisual = FindWrenVisual();
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            if (idleFrames == null || runFrames == null || bulletFrames == null || hitFrames == null
                || wrenVisual == null || unlit == null || hazardLayer < 0)
            {
                EditorUtility.DisplayDialog(CopMenuName, "Needs:\n- " + WarpedCity2Sprites + "cop/idle/cop1..3, cop/run/cop1..10, enemy-shoot/enemy-shoot1..3 (Sprite)\n- "
                    + WarpedCityMisc + "shot-hit/shot-hit-1..3 (Sprite)\n- " + WrenPrefabPath + " with a Visual child\n- " + UnlitMaterialPath
                    + "\n- layer " + HazardLayerName, "OK");
                return;
            }

            CopSettingsSO settings = LoadOrCreateSettings<CopSettingsSO>("Enemy_Cop");
            AudioCueSO alertCue = LoadOrCreateCue("Cue_EnemyAlert", "sfx_enemy_alert_01", 0.7f, 0f);
            AudioCueSO shootCue = LoadOrCreateCue("Cue_EnemyShoot", "sfx_enemy_shoot_01", 0.6f, 0.05f);

            EnemyProjectile bullet = BuildBullet(bulletFrames, hitFrames, unlit, wrenVisual, hazardLayer);
            if (bullet == null)
            {
                return;
            }

            var root = new GameObject("Cop");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<BoxCollider2D>();
                hitbox.isTrigger = true;
                hitbox.size = CopHitboxSize;
                hitbox.offset = new Vector2(0f, CopHitboxSize.y * 0.5f);
                root.AddComponent<Hazard>();

                SpriteRenderer visual = AddSprite(root.transform, "Visual", idleFrames[0], wrenVisual.sharedMaterial, wrenVisual, EnemySortingOrder);
                visual.transform.localPosition = new Vector3(0f, CopVisualHeight, 0f);

                var brain = root.AddComponent<CopBrain>();
                var serializedBrain = new SerializedObject(brain);
                serializedBrain.FindProperty("_settings").objectReferenceValue = settings;
                serializedBrain.FindProperty("_hitbox").objectReferenceValue = hitbox;
                serializedBrain.FindProperty("_projectilePrefab").objectReferenceValue = bullet;
                serializedBrain.ApplyModifiedPropertiesWithoutUndo();

                AddAnimator(root, brain, visual, null, new[] { idleFrames[0], idleFrames[1] }, runFrames,
                    new[] { idleFrames[2] }, 10f, 0f);
                AddAudio(root, brain, alertCue, null, shootCue);

                string path = PrefabFolder + "Cop.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + PrefabFolder + "EnemyBullet.prefab and " + path + ".";
                Debug.Log($"{CopMenuName}: {report}");
                EditorUtility.DisplayDialog(CopMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static EnemyProjectile BuildBullet(Sprite[] frames, Sprite[] hitFrames, Material unlit, SpriteRenderer sortingFrom, int hazardLayer)
        {
            var root = new GameObject("EnemyBullet");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<CircleCollider2D>();
                hitbox.isTrigger = true;
                hitbox.radius = BulletHitRadius;

                SpriteRenderer visual = AddSprite(root.transform, "Visual", frames[0], unlit, sortingFrom, EnemySortingOrder + 1);
                var spin = visual.gameObject.AddComponent<SpriteFrameAnimator>();
                spin.SetFrames(frames, 12f);

                SpriteRenderer hit = AddSprite(root.transform, "Hit", hitFrames[0], unlit, sortingFrom, EnemySortingOrder + 1);
                hit.enabled = false;
                var hitEffect = hit.gameObject.AddComponent<OneShotFlipbook>();
                var serializedHit = new SerializedObject(hitEffect);
                SetSprites(serializedHit.FindProperty("_frames"), hitFrames);
                serializedHit.FindProperty("_framesPerSecond").floatValue = 16f;
                serializedHit.ApplyModifiedPropertiesWithoutUndo();

                var projectile = root.AddComponent<EnemyProjectile>();
                var serialized = new SerializedObject(projectile);
                serialized.FindProperty("_visual").objectReferenceValue = visual;
                serialized.FindProperty("_hitEffect").objectReferenceValue = hitEffect;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "EnemyBullet.prefab");
                return saved != null ? saved.GetComponent<EnemyProjectile>() : null;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void AddAnimator(GameObject root, EnemyBrain brain, SpriteRenderer visual, OneShotFlipbook explosion,
            Sprite[] idle, Sprite[] move, Sprite[] alert, float framesPerSecond, float bobAmplitude)
        {
            var animator = root.AddComponent<EnemyAnimator>();
            var serialized = new SerializedObject(animator);
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_renderer").objectReferenceValue = visual;
            serialized.FindProperty("_explosion").objectReferenceValue = explosion;
            SetSprites(serialized.FindProperty("_idleFrames"), idle);
            SetSprites(serialized.FindProperty("_moveFrames"), move);
            SetSprites(serialized.FindProperty("_alertFrames"), alert);
            serialized.FindProperty("_framesPerSecond").floatValue = framesPerSecond;
            serialized.FindProperty("_spriteFacesLeft").boolValue = true;
            serialized.FindProperty("_bobAmplitude").floatValue = bobAmplitude;
            serialized.FindProperty("_bobPerSecond").floatValue = DroneBobPerSecond;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddAudio(GameObject root, EnemyBrain brain, AudioCueSO alertCue, AudioCueSO explodeCue, AudioCueSO shootCue)
        {
            var audio = root.AddComponent<EnemyAudio>();
            var serialized = new SerializedObject(audio);
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_alertCue").objectReferenceValue = alertCue;
            serialized.FindProperty("_explodeCue").objectReferenceValue = explodeCue;
            serialized.FindProperty("_shootCue").objectReferenceValue = shootCue;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static OneShotFlipbook AddExplosion(Transform parent, Sprite[] frames, Material unlit, SpriteRenderer sortingFrom)
        {
            SpriteRenderer renderer = AddSprite(parent, "Explosion", frames[0], unlit, sortingFrom, EnemySortingOrder + 1);
            renderer.enabled = false;
            var flipbook = renderer.gameObject.AddComponent<OneShotFlipbook>();
            var serialized = new SerializedObject(flipbook);
            SetSprites(serialized.FindProperty("_frames"), frames);
            serialized.FindProperty("_framesPerSecond").floatValue = 14f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return flipbook;
        }

        private static SpriteRenderer AddSprite(Transform parent, string name, Sprite sprite, Material material,
            SpriteRenderer sortingFrom, int sortingOrder)
        {
            var child = new GameObject(name);
            child.layer = parent.gameObject.layer;
            child.transform.SetParent(parent, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingLayerID = sortingFrom.sortingLayerID;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        // Creates the settings asset with the right layers the first time; later runs keep the tuned asset.
        private static T LoadOrCreateSettings<T>(string assetName) where T : EnemySettingsSO
        {
            string path = SettingsFolder + assetName + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            var settings = ScriptableObject.CreateInstance<T>();
            var serialized = new SerializedObject(settings);
            serialized.FindProperty("_targetLayers").intValue = LayerMask.GetMask("Player", "Echo");
            serialized.FindProperty("_sightBlockers").intValue = LayerMask.GetMask("Ground");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(settings, path);
            return settings;
        }

        // Same layout as the task 2.9 cues (Sfx channel). Kept as is when it already exists.
        private static AudioCueSO LoadOrCreateCue(string cueName, string clipName, float volume, float pitchVariation)
        {
            string path = CueFolder + cueName + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<AudioCueSO>(path);
            if (existing != null)
            {
                return existing;
            }

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxFolder + clipName + ".wav");
            if (clip == null)
            {
                Debug.LogWarning($"{nameof(EnemyPrefabBuilder)}: {SfxFolder}{clipName}.wav not found, {cueName} not created.");
                return null;
            }

            var cue = ScriptableObject.CreateInstance<AudioCueSO>();
            var serialized = new SerializedObject(cue);
            SerializedProperty clips = serialized.FindProperty("_clips");
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = clip;
            serialized.FindProperty("_volume").floatValue = volume;
            serialized.FindProperty("_pitchVariation").floatValue = pitchVariation;
            serialized.FindProperty("_minInterval").floatValue = 0.08f;
            serialized.FindProperty("_maxVoices").intValue = 3;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(cue, path);
            return cue;
        }

        private static void SetSprites(SerializedProperty property, Sprite[] sprites)
        {
            int count = sprites != null ? sprites.Length : 0;
            property.arraySize = count;
            for (int i = 0; i < count; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            }
        }

        // Files named <prefix>1.png … <prefix>N.png. Null if any is missing.
        private static Sprite[] LoadFrames(string pathPrefix, int count)
        {
            var frames = new Sprite[count];
            for (int i = 0; i < count; i++)
            {
                frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(pathPrefix + (i + 1) + ".png");
                if (frames[i] == null)
                {
                    Debug.LogWarning($"{nameof(EnemyPrefabBuilder)}: missing sprite {pathPrefix}{i + 1}.png");
                    return null;
                }
            }

            return frames;
        }

        private static SpriteRenderer FindWrenVisual()
        {
            var wren = AssetDatabase.LoadAssetAtPath<GameObject>(WrenPrefabPath);
            Transform visual = wren != null ? wren.transform.Find("Visual") : null;
            return visual != null ? visual.GetComponent<SpriteRenderer>() : null;
        }
    }
}
