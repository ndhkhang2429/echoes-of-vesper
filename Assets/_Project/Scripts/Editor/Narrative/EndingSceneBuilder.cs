using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Editor.UI;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.Gameplay.Player;
using EchoGame.UI.Ending;
using EchoGame.UI.Hud;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.Narrative
{
    /// <summary>
    /// Builds the ending of 3-F (task 3.8) into a level scene: called by the level builder for a blueprint with
    /// HasEnding, so rebuilding the level keeps it. Everything sits under a root object "Ending":
    /// EndingDirector + DawnLighting, two Cinemachine cameras (core room, sky), Iris (recoloured Wren, 4 idle frames),
    /// the letter, the core (on with a cyan glow / off), the clock texts 19:47 and 19:48, the sun, the dawn Volume
    /// (vol_Dawn, created here when missing) and the ending card canvas. Positions follow the exit gate: the core
    /// room runs west of it, Iris stands 5 tiles west, the core 8.5 tiles west.
    /// </summary>
    internal static class EndingSceneBuilder
    {
        public const string DawnProfilePath = "Assets/_Project/Settings/Volumes/vol_Dawn.asset";
        private const string SpriteFolder = "Assets/_Project/Art/Sprites/Narrative/";
        private const string DialogueFolder = "Assets/_Project/Data/Dialogue/";
        private const string NeonLightPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string GlobalLightName = "Global Light 2D";
        private const string BackgroundLightName = "Background Light 2D";
        private const string BuilderName = "Ending";

        // Above the results (24) and the pause menu (25), below the Boot fade (1000).
        private const int CardSortOrder = 26;
        private const int CameraPriority = 20;
        private const int DawnVolumePriority = 50;
        private const float IrisFramesPerSecond = 8f;
        private const float CameraZ = -10f;
        private const float HalfViewHeight = 6.75f;

        private static readonly Color ClockBeforeColor = new Color32(150, 225, 255, 200);
        private static readonly Color ClockAfterColor = new Color32(255, 210, 120, 255);
        private static readonly Color CoreGlowColor = new Color32(90, 210, 255, 255);
        private static readonly Color EndColor = new Color32(255, 210, 120, 255);

        /// <summary>Adds the Ending object to <paramref name="scene"/>. <paramref name="exit"/> is the gate's centre.</summary>
        public static void Add(Scene scene, Transform rig, LevelManager levelManager, PlayerController player, Vector2 exit, int levelHeight)
        {
            var root = new GameObject("Ending");
            SceneManager.MoveGameObjectToScene(root, scene);
            float floor = exit.y - 1f;
            SpriteRenderer wren = player.GetComponentInChildren<SpriteRenderer>(true);

            // Cameras: copies of the follow camera's lens, standing still.
            CinemachineCamera follow = rig.GetComponentInChildren<CinemachineCamera>(true);
            var roomPoint = new Vector2(exit.x - 4f, floor + 4.5f);
            var skyPoint = new Vector2(roomPoint.x, Mathf.Min(levelHeight - HalfViewHeight, floor + 12.5f));
            GameObject coreCamera = AddCamera(root.transform, "CoreCamera", follow, roomPoint);
            GameObject skyCamera = AddCamera(root.transform, "SkyCamera", follow, skyPoint);

            // Iris, the letter, the core.
            Sprite[] irisFrames = LoadSprites("spr_iris_idle_1", "spr_iris_idle_2", "spr_iris_idle_3", "spr_iris_idle_4");
            SpriteRenderer iris = AddSprite(root.transform, "Iris", irisFrames[0], new Vector2(exit.x - 5f, floor), wren, 0);
            iris.gameObject.AddComponent<SpriteFrameAnimator>().SetFrames(irisFrames, IrisFramesPerSecond);
            SpriteRenderer letter = AddSprite(root.transform, "Letter", LoadSprite("spr_letter"), new Vector2(exit.x - 1f, floor + 1.5f), wren, 2);
            letter.enabled = false;

            var corePoint = new Vector2(exit.x - 8.5f, floor);
            SpriteRenderer coreOn = AddSprite(root.transform, "Core_On", LoadSprite("spr_core_on"), corePoint, wren, -2);
            AddGlow(coreOn.transform, new Vector2(0f, 2.5f));
            SpriteRenderer coreOff = AddSprite(root.transform, "Core_Off", LoadSprite("spr_core_off"), corePoint, wren, -2);
            coreOff.gameObject.SetActive(false);

            // Clock on the back wall.
            var clockPoint = new Vector2(exit.x - 3.5f, floor + 7f);
            GameObject clockBefore = AddClock(root.transform, "Clock_1947", "19:47", ClockBeforeColor, clockPoint);
            GameObject clockAfter = AddClock(root.transform, "Clock_1948", "19:48", ClockAfterColor, clockPoint);
            clockAfter.SetActive(false);

            // Sun behind the city (between BG_Sky -40 and BG_Far -30), unlit so it stays bright.
            SpriteRenderer sun = AddSprite(root.transform, "Sun", LoadSprite("spr_dawn_sun"), new Vector2(roomPoint.x, floor + 9f), wren, 0);
            sun.sortingLayerName = "Background";
            sun.sortingOrder = -35;
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterialPath);
            if (unlit != null)
            {
                sun.sharedMaterial = unlit;
            }

            Volume dawnVolume = AddDawnVolume(root.transform);
            var dawn = root.AddComponent<DawnLighting>();
            var dawnSerialized = new SerializedObject(dawn);
            dawnSerialized.FindProperty("_globalLight").objectReferenceValue = FindLight(rig, GlobalLightName);
            dawnSerialized.FindProperty("_backgroundLight").objectReferenceValue = FindLight(rig, BackgroundLightName);
            dawnSerialized.FindProperty("_dawnVolume").objectReferenceValue = dawnVolume;
            dawnSerialized.FindProperty("_sun").objectReferenceValue = sun;
            dawnSerialized.ApplyModifiedPropertiesWithoutUndo();

            var director = root.AddComponent<EndingDirector>();
            var serialized = new SerializedObject(director);
            Set(serialized, "_levelManager", levelManager);
            Set(serialized, "_coreCamera", coreCamera);
            Set(serialized, "_skyCamera", skyCamera);
            Set(serialized, "_iris", iris.transform);
            Set(serialized, "_letter", letter);
            Set(serialized, "_coreOn", coreOn.gameObject);
            Set(serialized, "_coreOff", coreOff.gameObject);
            Set(serialized, "_clockBefore", clockBefore);
            Set(serialized, "_clockAfter", clockAfter);
            Set(serialized, "_dawn", dawn);
            Set(serialized, "_meeting", LoadAsset<DialogueSO>(DialogueFolder + "DLG_3-F_Meeting.asset", BuilderName));
            Set(serialized, "_reading", LoadAsset<DialogueSO>(DialogueFolder + "DLG_3-F_Letter.asset", BuilderName));
            Set(serialized, "_farewell", LoadAsset<DialogueSO>(DialogueFolder + "DLG_3-F_Farewell.asset", BuilderName));
            Set(serialized, "_levelCompleted", LoadAsset<LevelDataEventChannelSO>(EventsFolder + "EVT_LevelCompleted.asset", BuilderName));
            Set(serialized, "_dialogueToggled", LoadAsset<BoolEventChannelSO>(EventsFolder + "EVT_DialogueToggled.asset", BuilderName));
            Set(serialized, "_dialogueRequested", LoadAsset<DialogueEventChannelSO>(EventsFolder + "EVT_DialogueRequested.asset", BuilderName));
            Set(serialized, "_endingStarted", LoadAsset<VoidEventChannelSO>(EventsFolder + "EVT_EndingStarted.asset", BuilderName));
            Set(serialized, "_endingFinished", LoadAsset<VoidEventChannelSO>(EventsFolder + "EVT_EndingFinished.asset", BuilderName));
            Set(serialized, "_coreOffCue", LoadAsset<AudioCueSO>(AudioFolder + "Cue_CoreOff.asset", BuilderName));
            Set(serialized, "_clockCue", LoadAsset<AudioCueSO>(AudioFolder + "Cue_ClockChime.asset", BuilderName));
            Set(serialized, "_dawnCue", LoadAsset<AudioCueSO>(AudioFolder + "Cue_DawnSwell.asset", BuilderName));
            Set(serialized, "_endingMusic", LoadAsset<AudioCueSO>(AudioFolder + "Cue_Music_Ending.asset", BuilderName));
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AddCard(root.transform, rig);
        }

        private static GameObject AddCamera(Transform parent, string name, CinemachineCamera follow, Vector2 point)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(point.x, point.y, CameraZ);
            var cam = go.AddComponent<CinemachineCamera>();
            if (follow != null)
            {
                cam.Lens = follow.Lens;
            }

            cam.Priority = CameraPriority;
            go.AddComponent<CinemachinePixelPerfect>();
            go.SetActive(false);
            return go;
        }

        private static SpriteRenderer AddSprite(Transform parent, string name, Sprite sprite, Vector2 point, SpriteRenderer likeWren, int orderFromWren)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(point.x, point.y, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            if (likeWren != null)
            {
                renderer.sharedMaterial = likeWren.sharedMaterial;
                renderer.sortingLayerID = likeWren.sortingLayerID;
                renderer.sortingOrder = likeWren.sortingOrder + orderFromWren;
            }

            return renderer;
        }

        private static void AddGlow(Transform parent, Vector2 offset)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(NeonLightPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[Ending] {NeonLightPath} not found; the core has no glow.");
                return;
            }

            var glow = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            PrefabUtility.UnpackPrefabInstance(glow, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            glow.name = "Glow";
            glow.transform.SetParent(parent, false);
            glow.transform.localPosition = new Vector3(offset.x, offset.y, 0f);
            var light = glow.GetComponent<Light2D>();
            if (light != null)
            {
                light.color = CoreGlowColor;
                light.intensity = 1.6f;
                light.pointLightOuterRadius = 5f;
                light.pointLightInnerRadius = 0.5f;
            }
        }

        private static GameObject AddClock(Transform parent, string name, string time, Color color, Vector2 point)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(point.x, point.y, 0f);
            var text = go.AddComponent<TextMeshPro>();
            text.font = FindFont(TitleFontFolder);
            text.text = time;
            text.fontSize = 8f;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(8f, 2f);
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = -9;
            return go;
        }

        private static Volume AddDawnVolume(Transform parent)
        {
            var go = new GameObject("DawnVolume");
            go.transform.SetParent(parent, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = DawnVolumePriority;
            volume.weight = 0f;
            volume.sharedProfile = EnsureDawnProfile();
            return volume;
        }

        /// <summary>
        /// vol_Dawn: warm gold grade blended in over vol_Tower while the dawn comes (weight 0 → 1). Created once;
        /// an existing profile is kept so hand tuning survives a rebuild.
        /// </summary>
        public static VolumeProfile EnsureDawnProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(DawnProfilePath);
            if (profile != null)
            {
                return profile;
            }

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, DawnProfilePath);

            var bloom = AddComponent<Bloom>(profile);
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(2f);
            bloom.scatter.Override(0.7f);
            bloom.tint.Override(new Color32(255, 200, 140, 255));

            var colour = AddComponent<ColorAdjustments>(profile);
            colour.postExposure.Override(0.3f);
            colour.contrast.Override(8f);
            colour.colorFilter.Override(new Color32(255, 236, 214, 255));
            colour.saturation.Override(10f);

            var toning = AddComponent<SplitToning>(profile);
            toning.shadows.Override(new Color32(120, 64, 96, 255));
            toning.highlights.Override(new Color32(255, 214, 150, 255));
            toning.balance.Override(10f);

            var vignette = AddComponent<Vignette>(profile);
            vignette.color.Override(new Color32(40, 18, 8, 255));
            vignette.intensity.Override(0.25f);
            vignette.smoothness.Override(0.5f);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Ending] Created {DawnProfilePath}.");
            return profile;
        }

        private static T AddComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T component = profile.Add<T>();
            component.name = typeof(T).Name;
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        // The ending card: black screen, ARC's last line, THE END, the key hint.
        private static void AddCard(Transform parent, Transform rig)
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            GameObject canvas = CreateCanvas("EndingCard", CardSortOrder);
            canvas.transform.SetParent(parent, false);
            var presenter = canvas.AddComponent<EndingCardPresenter>();
            var view = canvas.AddComponent<EndingCardView>();

            RectTransform black = CreateStretch("Black", canvas.transform, 0f, 0f, 0f, 0f);
            var group = black.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            CreateImage(black, Color.black);

            RectTransform frame = CreateFrame("Frame", black);
            TMP_Text line = AddText(CreateRect("Line", frame, Centre, Centre, new Vector2(0f, 16f), new Vector2(360f, 20f)),
                font, TextColor, TextAlignmentOptions.Center, "ARC: Post Office 9 — Delivered.", 16f);

            RectTransform end = CreateRect("End", frame, Centre, Centre, new Vector2(0f, -20f), new Vector2(200f, 20f));
            var endGroup = end.gameObject.AddComponent<CanvasGroup>();
            endGroup.alpha = 0f;
            AddText(CreateRect("TheEnd", end, Centre, Centre, Vector2.zero, new Vector2(200f, 20f)),
                font, EndColor, TextAlignmentOptions.Center, "THE END", 16f);

            RectTransform hint = CreateRect("Hint", frame, BottomCentre, BottomCentre, new Vector2(0f, 12f), new Vector2(200f, LineHeight));
            AddText(hint, font, SoftTextColor, TextAlignmentOptions.Center, "E  MAIN MENU");
            hint.gameObject.SetActive(false);

            var viewSerialized = new SerializedObject(view);
            Set(viewSerialized, "_group", group);
            Set(viewSerialized, "_line", line);
            Set(viewSerialized, "_endGroup", endGroup);
            Set(viewSerialized, "_hint", hint.gameObject);
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            var hidden = new List<Canvas>();
            HudView hud = rig.GetComponentInChildren<HudView>(true);
            if (hud != null && hud.GetComponentInParent<Canvas>(true) != null)
            {
                hidden.Add(hud.GetComponentInParent<Canvas>(true));
            }

            var serialized = new SerializedObject(presenter);
            Set(serialized, "_view", view);
            Set(serialized, "_inputReader", LoadAsset<InputReaderSO>(InputReaderPath, BuilderName));
            SerializedProperty array = serialized.FindProperty("_hiddenDuringEnding");
            array.arraySize = hidden.Count;
            for (int i = 0; i < hidden.Count; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = hidden[i];
            }

            Set(serialized, "_endingStarted", LoadAsset<VoidEventChannelSO>(EventsFolder + "EVT_EndingStarted.asset", BuilderName));
            Set(serialized, "_endingFinished", LoadAsset<VoidEventChannelSO>(EventsFolder + "EVT_EndingFinished.asset", BuilderName));
            Set(serialized, "_typeCue", LoadAsset<AudioCueSO>(AudioFolder + "Cue_VoiceArc.asset", BuilderName));
            // Task 4.4: the credits roll in the main menu after THE END, also when 3-F is rebuilt.
            Set(serialized, "_creditsRequest", CreditsScreenBuilder.LoadOrCreateRequest());
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Light2D FindLight(Transform rig, string lightName)
        {
            foreach (Light2D light in rig.GetComponentsInChildren<Light2D>(true))
            {
                if (light.gameObject.name == lightName)
                {
                    return light;
                }
            }

            Debug.LogWarning($"[Ending] No '{lightName}' in the LevelRig; the dawn will not change it.");
            return null;
        }

        private static Sprite LoadSprite(string name)
        {
            return LoadAsset<Sprite>(SpriteFolder + name + ".png", BuilderName);
        }

        private static Sprite[] LoadSprites(params string[] names)
        {
            var sprites = new Sprite[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                sprites[i] = LoadSprite(names[i]);
            }

            return sprites;
        }

        private static void Set(SerializedObject serialized, string field, Object value)
        {
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Ending] {serialized.targetObject.GetType().Name} has no field {field}.");
                return;
            }

            property.objectReferenceValue = value;
        }
    }
}
