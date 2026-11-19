using EchoGame.Core.Audio;
using EchoGame.Gameplay.Enemies;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Hazards;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Enemies
{
    /// <summary>
    /// Builds the enemy prefabs in Prefabs/Enemies (tasks 3.2, 3.3), plus the settings and audio cues they use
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
    /// Menu EchoGame → Enemies → Build Turret Prefab (task 3.3): TurretShot, then Turret
    /// - TurretShot: like EnemyBullet, with the Warped City shot frames (they point right) and shot-hit;
    /// - Turret: root at the feet, Hazard layer, kinematic Rigidbody2D, trigger BoxCollider2D 0.875 × 1.375 above the feet,
    ///   Hazard, TurretBrain (Enemy_Turret settings, TurretShot), EnemyAnimator (turret-5: head facing left), EnemyAudio
    ///   (Cue_TurretCharge, Cue_TurretShoot); "Visual" 0.71875 up (the 23 px sprite's centre).
    /// Menu EchoGame → Enemies → Build Egg Turret Prefab (task 3.3): EggTurret (uses EnemyBullet: run Build Cop Prefab first)
    /// - root at the feet, Hazard layer, kinematic Rigidbody2D, trigger BoxCollider2D 1.75 × 3.25 above the feet, Hazard,
    ///   EggTurretBrain (Enemy_EggTurret settings, EnemyBullet), EnemyAnimator (idle: egg turret/Idle 1–2 at 3 fps,
    ///   alert: Shoot 1–4 played once at 10 fps = the shell opens), EnemyAudio (Cue_EnemyAlert, Cue_EnemyShoot);
    ///   "Visual" 1.9375 up (the 62 px sprite's centre).
    /// Menu EchoGame → Enemies → Build Patrol Cruiser Prefab (task 3.3b): CruiserBomb, then PatrolCruiser
    /// - art in Art/Sprites/Enemies: spr_cruiser (v-police redrawn at half size, 82 × 30 px, so the car fits a level),
    ///   spr_cruiser_bomb_1–2 (hand-made bomb, its red band blinks), spr_bomb_blast_1–6 (enemy-explosion at half size);
    /// - CruiserBomb: like EnemyBullet, hitbox radius 5 px, the blast drawn half a unit up so it sits on the floor;
    /// - PatrolCruiser: root at the car's centre, Hazard layer, kinematic Rigidbody2D, trigger BoxCollider2D 3.75 × 1
    ///   (the body, not the sloped nose or the exhaust glow), Hazard, CruiserBrain (Enemy_Cruiser settings, CruiserBomb),
    ///   EnemyAnimator (hovering 1 px), EnemyAudio (Cue_TurretCharge, Cue_EnemyShoot); "Visual" with a "Siren" child on
    ///   the roof: SirenLights and two glow lights (copies of NeonLight, red and blue) switched in turn.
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
        // Explosion shake (task 4.1): seconds, and units from the camera where it fades out.
        private const float DroneShakeDuration = 0.3f;
        private const float DroneShakeDistance = 14f;
        private const float BulletHitRadius = 0.1875f;
        private static readonly Vector2 CopHitboxSize = new Vector2(0.875f, 3.125f);
        private const float CopVisualHeight = 2f;
        private const string TurretMenuName = "Build Turret Prefab";
        private static readonly Vector2 TurretHitboxSize = new Vector2(0.875f, 1.375f);
        private const float TurretVisualHeight = 0.71875f;
        private const string EggTurretMenuName = "Build Egg Turret Prefab";
        private static readonly Vector2 EggTurretHitboxSize = new Vector2(1.75f, 3.25f);
        private const float EggTurretVisualHeight = 1.9375f;
        private const string CruiserMenuName = "Build Patrol Cruiser Prefab";
        private const string EnemyArt = "Assets/_Project/Art/Sprites/Enemies/";
        private const string NeonLightPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private static readonly Vector2 CruiserHitboxSize = new Vector2(3.75f, 1f);
        private static readonly Vector2 CruiserHitboxOffset = new Vector2(0f, -0.25f);
        private static readonly Vector2 CruiserSirenPosition = new Vector2(0.9375f, 0.875f);
        private const float BombHitRadius = 0.3125f;
        private const float BombBlastHeight = 0.5f;
        private const float CruiserBobAmplitude = 0.0625f;
        private static readonly Color SirenRed = new Color(1f, 0.15f, 0.2f, 1f);
        private static readonly Color SirenBlue = new Color(0.2f, 0.45f, 1f, 1f);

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
                AddExplosionShake(root, brain);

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

            EnemyProjectile bullet = BuildBullet("EnemyBullet", bulletFrames, true, hitFrames, unlit, wrenVisual, hazardLayer);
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

        [MenuItem("EchoGame/Enemies/" + TurretMenuName)]
        private static void BuildTurret()
        {
            Sprite[] turretFrames = LoadFrames(WarpedCityMisc + "turret/turret-", 6);
            Sprite[] shotFrames = LoadFrames(WarpedCityMisc + "shot/shot-", 3);
            Sprite[] hitFrames = LoadFrames(WarpedCityMisc + "shot-hit/shot-hit-", 3);
            SpriteRenderer wrenVisual = FindWrenVisual();
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            if (turretFrames == null || shotFrames == null || hitFrames == null || wrenVisual == null || unlit == null || hazardLayer < 0)
            {
                EditorUtility.DisplayDialog(TurretMenuName, "Needs:\n- " + WarpedCityMisc + "turret/turret-1..6, shot/shot-1..3, shot-hit/shot-hit-1..3 (Sprite)\n- "
                    + WrenPrefabPath + " with a Visual child\n- " + UnlitMaterialPath + "\n- layer " + HazardLayerName, "OK");
                return;
            }

            TurretSettingsSO settings = LoadOrCreateSettings<TurretSettingsSO>("Enemy_Turret");
            AudioCueSO chargeCue = LoadOrCreateCue("Cue_TurretCharge", "sfx_turret_charge_01", 0.4f, 0f);
            AudioCueSO shootCue = LoadOrCreateCue("Cue_TurretShoot", "sfx_turret_shoot_01", 0.6f, 0.04f);

            // The Warped City shot streak points right.
            EnemyProjectile shot = BuildBullet("TurretShot", shotFrames, false, hitFrames, unlit, wrenVisual, hazardLayer);
            if (shot == null)
            {
                return;
            }

            var root = new GameObject("Turret");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<BoxCollider2D>();
                hitbox.isTrigger = true;
                hitbox.size = TurretHitboxSize;
                hitbox.offset = new Vector2(0f, TurretHitboxSize.y * 0.5f);
                root.AddComponent<Hazard>();

                // turret-5: the head looks left (turret-1 is the same head looking right; 2–4 turn it round).
                Sprite facingLeft = turretFrames[4];
                SpriteRenderer visual = AddSprite(root.transform, "Visual", facingLeft, wrenVisual.sharedMaterial, wrenVisual, EnemySortingOrder);
                visual.transform.localPosition = new Vector3(0f, TurretVisualHeight, 0f);

                var brain = root.AddComponent<TurretBrain>();
                var serializedBrain = new SerializedObject(brain);
                serializedBrain.FindProperty("_settings").objectReferenceValue = settings;
                serializedBrain.FindProperty("_hitbox").objectReferenceValue = hitbox;
                serializedBrain.FindProperty("_projectilePrefab").objectReferenceValue = shot;
                serializedBrain.ApplyModifiedPropertiesWithoutUndo();

                AddAnimator(root, brain, visual, null, new[] { facingLeft }, null, null, 10f, 0f);
                AddAudio(root, brain, null, null, shootCue, chargeCue);

                string path = PrefabFolder + "Turret.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + PrefabFolder + "TurretShot.prefab and " + path + ".";
                Debug.Log($"{TurretMenuName}: {report}");
                EditorUtility.DisplayDialog(TurretMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [MenuItem("EchoGame/Enemies/" + EggTurretMenuName)]
        private static void BuildEggTurret()
        {
            Sprite[] idleFrames = LoadFrames(WarpedCity2Sprites + "egg turret/Idle/idle", 2);
            Sprite[] shootFrames = LoadFrames(WarpedCity2Sprites + "egg turret/Shoot/shoot", 4);
            var bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "EnemyBullet.prefab");
            EnemyProjectile bullet = bulletPrefab != null ? bulletPrefab.GetComponent<EnemyProjectile>() : null;
            SpriteRenderer wrenVisual = FindWrenVisual();
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            if (idleFrames == null || shootFrames == null || bullet == null || wrenVisual == null || hazardLayer < 0)
            {
                EditorUtility.DisplayDialog(EggTurretMenuName, "Needs:\n- " + WarpedCity2Sprites + "egg turret/Idle/idle1..2, egg turret/Shoot/shoot1..4 (Sprite)\n- "
                    + PrefabFolder + "EnemyBullet.prefab (menu Build Cop Prefab)\n- " + WrenPrefabPath + " with a Visual child\n- layer " + HazardLayerName, "OK");
                return;
            }

            EggTurretSettingsSO settings = LoadOrCreateSettings<EggTurretSettingsSO>("Enemy_EggTurret");
            AudioCueSO alertCue = LoadOrCreateCue("Cue_EnemyAlert", "sfx_enemy_alert_01", 0.7f, 0f);
            AudioCueSO shootCue = LoadOrCreateCue("Cue_EnemyShoot", "sfx_enemy_shoot_01", 0.6f, 0.05f);

            var root = new GameObject("EggTurret");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<BoxCollider2D>();
                hitbox.isTrigger = true;
                hitbox.size = EggTurretHitboxSize;
                hitbox.offset = new Vector2(0f, EggTurretHitboxSize.y * 0.5f);
                root.AddComponent<Hazard>();

                SpriteRenderer visual = AddSprite(root.transform, "Visual", idleFrames[0], wrenVisual.sharedMaterial, wrenVisual, EnemySortingOrder);
                visual.transform.localPosition = new Vector3(0f, EggTurretVisualHeight, 0f);

                var brain = root.AddComponent<EggTurretBrain>();
                var serializedBrain = new SerializedObject(brain);
                serializedBrain.FindProperty("_settings").objectReferenceValue = settings;
                serializedBrain.FindProperty("_hitbox").objectReferenceValue = hitbox;
                serializedBrain.FindProperty("_projectilePrefab").objectReferenceValue = bullet;
                serializedBrain.ApplyModifiedPropertiesWithoutUndo();

                // Slow idle (the eye drifts); the shell opens once while aiming and stays open for the burst.
                EnemyAnimator animator = AddAnimator(root, brain, visual, null, idleFrames, null, shootFrames, 3f, 0f);
                var serializedAnimator = new SerializedObject(animator);
                serializedAnimator.FindProperty("_alertFramesPlayOnce").boolValue = true;
                serializedAnimator.FindProperty("_alertFramesPerSecond").floatValue = 10f;
                serializedAnimator.ApplyModifiedPropertiesWithoutUndo();
                AddAudio(root, brain, alertCue, null, shootCue);

                string path = PrefabFolder + "EggTurret.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + path + ".";
                Debug.Log($"{EggTurretMenuName}: {report}");
                EditorUtility.DisplayDialog(EggTurretMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [MenuItem("EchoGame/Enemies/" + CruiserMenuName)]
        private static void BuildCruiser()
        {
            var carSprite = AssetDatabase.LoadAssetAtPath<Sprite>(EnemyArt + "spr_cruiser.png");
            Sprite[] bombFrames = LoadFrames(EnemyArt + "spr_cruiser_bomb_", 2);
            Sprite[] blastFrames = LoadFrames(EnemyArt + "spr_bomb_blast_", 6);
            var neonLight = AssetDatabase.LoadAssetAtPath<GameObject>(NeonLightPath);
            SpriteRenderer wrenVisual = FindWrenVisual();
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            int hazardLayer = LayerMask.NameToLayer(HazardLayerName);
            if (carSprite == null || bombFrames == null || blastFrames == null || neonLight == null || wrenVisual == null
                || unlit == null || hazardLayer < 0)
            {
                EditorUtility.DisplayDialog(CruiserMenuName, "Needs:\n- " + EnemyArt + "spr_cruiser, spr_cruiser_bomb_1..2, spr_bomb_blast_1..6 (Sprite)\n- "
                    + NeonLightPath + "\n- " + WrenPrefabPath + " with a Visual child\n- " + UnlitMaterialPath + "\n- layer " + HazardLayerName, "OK");
                return;
            }

            CruiserSettingsSO settings = LoadOrCreateSettings<CruiserSettingsSO>("Enemy_Cruiser");
            AudioCueSO chargeCue = LoadOrCreateCue("Cue_TurretCharge", "sfx_turret_charge_01", 0.4f, 0f);
            AudioCueSO shootCue = LoadOrCreateCue("Cue_EnemyShoot", "sfx_enemy_shoot_01", 0.6f, 0.05f);

            // Falls straight down, so the facing flip never applies; the red band blinks slowly.
            EnemyProjectile bomb = BuildBullet("CruiserBomb", bombFrames, true, blastFrames, unlit, wrenVisual, hazardLayer,
                BombHitRadius, BombBlastHeight, 6f);
            if (bomb == null)
            {
                return;
            }

            var root = new GameObject("PatrolCruiser");
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<BoxCollider2D>();
                hitbox.isTrigger = true;
                hitbox.size = CruiserHitboxSize;
                hitbox.offset = CruiserHitboxOffset;
                root.AddComponent<Hazard>();

                SpriteRenderer visual = AddSprite(root.transform, "Visual", carSprite, wrenVisual.sharedMaterial, wrenVisual, EnemySortingOrder);

                var brain = root.AddComponent<CruiserBrain>();
                var serializedBrain = new SerializedObject(brain);
                serializedBrain.FindProperty("_settings").objectReferenceValue = settings;
                serializedBrain.FindProperty("_hitbox").objectReferenceValue = hitbox;
                serializedBrain.FindProperty("_projectilePrefab").objectReferenceValue = bomb;
                serializedBrain.ApplyModifiedPropertiesWithoutUndo();

                AddAnimator(root, brain, visual, null, new[] { carSprite }, null, null, 10f, CruiserBobAmplitude);
                AddAudio(root, brain, null, null, shootCue, chargeCue);

                // Roof siren: under Visual so it hovers with the car.
                var siren = new GameObject("Siren");
                siren.transform.SetParent(visual.transform, false);
                siren.transform.localPosition = new Vector3(CruiserSirenPosition.x, CruiserSirenPosition.y, 0f);
                Behaviour red = AddGlow(siren.transform, "Glow_Red", neonLight, SirenRed, 2.5f, 1.2f);
                Behaviour blue = AddGlow(siren.transform, "Glow_Blue", neonLight, SirenBlue, 2.5f, 1.2f);
                var lights = siren.AddComponent<SirenLights>();
                var serializedLights = new SerializedObject(lights);
                serializedLights.FindProperty("_brain").objectReferenceValue = brain;
                SerializedProperty lightArray = serializedLights.FindProperty("_lights");
                lightArray.arraySize = 2;
                lightArray.GetArrayElementAtIndex(0).objectReferenceValue = red;
                lightArray.GetArrayElementAtIndex(1).objectReferenceValue = blue;
                serializedLights.ApplyModifiedPropertiesWithoutUndo();

                string path = PrefabFolder + "PatrolCruiser.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();

                string report = "Built " + PrefabFolder + "CruiserBomb.prefab and " + path + "." + (red == null || blue == null ? " Warning: NeonLight has no Light 2D, the siren has no glow." : "");
                Debug.Log($"{CruiserMenuName}: {report}");
                EditorUtility.DisplayDialog(CruiserMenuName, report, "OK");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // A plain copy of the NeonLight prefab (a point Light 2D), recoloured, like NeonPropsBuilder. Light2D lives in URP,
        // which this assembly does not reference, so its fields are set by name.
        private static Behaviour AddGlow(Transform parent, string name, GameObject neonLight, Color color, float radius, float intensity)
        {
            var glow = (GameObject)PrefabUtility.InstantiatePrefab(neonLight);
            PrefabUtility.UnpackPrefabInstance(glow, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            glow.name = name;
            glow.transform.SetParent(parent, false);
            glow.transform.localPosition = Vector3.zero;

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
            light.enabled = false;
            return light;
        }

        /// <summary>
        /// Camera shake when the enemy blows up (task 4.1): an Impulse Source that fades with distance
        /// from the camera, and EnemyShake to fire it from the brain's OnExploded.
        /// </summary>
        private static void AddExplosionShake(GameObject root, EnemyBrain brain)
        {
            var source = root.AddComponent<CinemachineImpulseSource>();
            source.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Dissipating;
            source.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion;
            source.ImpulseDefinition.ImpulseDuration = DroneShakeDuration;
            source.ImpulseDefinition.DissipationDistance = DroneShakeDistance;
            source.DefaultVelocity = Vector3.down;

            var shake = root.AddComponent<EnemyShake>();
            var serializedShake = new SerializedObject(shake);
            serializedShake.FindProperty("_brain").objectReferenceValue = brain;
            serializedShake.FindProperty("_impulseSource").objectReferenceValue = source;
            serializedShake.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(SerializedObject serialized, string property, float value)
        {
            SerializedProperty found = serialized.FindProperty(property);
            if (found != null)
            {
                found.floatValue = value;
            }
        }

        private static EnemyProjectile BuildBullet(string prefabName, Sprite[] frames, bool spriteFacesLeft, Sprite[] hitFrames,
            Material unlit, SpriteRenderer sortingFrom, int hazardLayer, float hitRadius = BulletHitRadius, float hitEffectHeight = 0f,
            float framesPerSecond = 12f)
        {
            var root = new GameObject(prefabName);
            try
            {
                root.layer = hazardLayer;
                var body = root.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                var hitbox = root.AddComponent<CircleCollider2D>();
                hitbox.isTrigger = true;
                hitbox.radius = hitRadius;

                SpriteRenderer visual = AddSprite(root.transform, "Visual", frames[0], unlit, sortingFrom, EnemySortingOrder + 1);
                var spin = visual.gameObject.AddComponent<SpriteFrameAnimator>();
                spin.SetFrames(frames, framesPerSecond);

                SpriteRenderer hit = AddSprite(root.transform, "Hit", hitFrames[0], unlit, sortingFrom, EnemySortingOrder + 1);
                hit.enabled = false;
                hit.transform.localPosition = new Vector3(0f, hitEffectHeight, 0f);
                var hitEffect = hit.gameObject.AddComponent<OneShotFlipbook>();
                var serializedHit = new SerializedObject(hitEffect);
                SetSprites(serializedHit.FindProperty("_frames"), hitFrames);
                serializedHit.FindProperty("_framesPerSecond").floatValue = 16f;
                serializedHit.ApplyModifiedPropertiesWithoutUndo();

                var projectile = root.AddComponent<EnemyProjectile>();
                var serialized = new SerializedObject(projectile);
                serialized.FindProperty("_visual").objectReferenceValue = visual;
                serialized.FindProperty("_hitEffect").objectReferenceValue = hitEffect;
                serialized.FindProperty("_spriteFacesLeft").boolValue = spriteFacesLeft;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + prefabName + ".prefab");
                return saved != null ? saved.GetComponent<EnemyProjectile>() : null;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static EnemyAnimator AddAnimator(GameObject root, EnemyBrain brain, SpriteRenderer visual, OneShotFlipbook explosion,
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
            return animator;
        }

        private static void AddAudio(GameObject root, EnemyBrain brain, AudioCueSO alertCue, AudioCueSO explodeCue, AudioCueSO shootCue,
            AudioCueSO chargeCue = null)
        {
            var audio = root.AddComponent<EnemyAudio>();
            var serialized = new SerializedObject(audio);
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_alertCue").objectReferenceValue = alertCue;
            serialized.FindProperty("_explodeCue").objectReferenceValue = explodeCue;
            serialized.FindProperty("_shootCue").objectReferenceValue = shootCue;
            serialized.FindProperty("_chargeCue").objectReferenceValue = chargeCue;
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
