using EchoGame.Core.Audio;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// The star sounds of task 4.4b as AudioCueSO assets in Data/Audio, created from the clips in Audio/SFX the
    /// first time a builder needs them (UI channel). An existing cue is kept as it is, so volumes tuned by hand stay.
    /// </summary>
    internal static class StarCues
    {
        private const string CueFolder = "Assets/_Project/Data/Audio/";
        private const string ClipFolder = "Assets/_Project/Audio/SFX/";

        /// <summary>Cue_StarGet1..3: rising "ting" as each star lights up on the results screen.</summary>
        public static AudioCueSO[] LoadOrCreateStarGet(string builderName)
        {
            return new[]
            {
                LoadOrCreate("Cue_StarGet1", "sfx_star_get_01.wav", 0.8f, builderName),
                LoadOrCreate("Cue_StarGet2", "sfx_star_get_02.wav", 0.8f, builderName),
                LoadOrCreate("Cue_StarGet3", "sfx_star_get_03.wav", 0.85f, builderName),
            };
        }

        /// <summary>Cue_StarLost: soft falling blip when the HUD star timer passes a star time.</summary>
        public static AudioCueSO LoadOrCreateStarLost(string builderName)
        {
            return LoadOrCreate("Cue_StarLost", "sfx_star_lost_01.wav", 0.6f, builderName);
        }

        private static AudioCueSO LoadOrCreate(string cueName, string clipName, float volume, string builderName)
        {
            string path = CueFolder + cueName + ".asset";
            var cue = AssetDatabase.LoadAssetAtPath<AudioCueSO>(path);
            if (cue != null)
            {
                return cue;
            }

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipFolder + clipName);
            if (clip == null)
            {
                Debug.LogWarning($"{builderName}: {ClipFolder}{clipName} not found. Copy it from the task 4.4b zip; {cueName} not made.");
                return null;
            }

            cue = ScriptableObject.CreateInstance<AudioCueSO>();
            var cueObject = new SerializedObject(cue);
            SerializedProperty clips = cueObject.FindProperty("_clips");
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = clip;
            cueObject.FindProperty("_channel").enumValueIndex = (int)AudioChannel.Ui;
            cueObject.FindProperty("_volume").floatValue = volume;
            cueObject.FindProperty("_minInterval").floatValue = 0.1f;
            cueObject.FindProperty("_maxVoices").intValue = 2;
            cueObject.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(cue, path);
            AssetDatabase.SaveAssets();
            // Load it back by path: the instance made above can be dropped by a later scene or prefab load (lesson from 4.4).
            return AssetDatabase.LoadAssetAtPath<AudioCueSO>(path);
        }
    }
}
