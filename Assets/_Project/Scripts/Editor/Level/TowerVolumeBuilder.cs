using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Art → Build Tower Volume (task 3.6) creates the Khu 3 post-processing profile
    /// _Project/Settings/Volumes/vol_Tower. The level builder points a Tower level's Global Volume at it.
    /// <list type="bullet">
    /// <item>Bloom: a little stronger than vol_Undercity and tinted cyan, so neon and windows glow with the tower's cold light.</item>
    /// <item>Color Adjustments: slightly brighter, more contrast, less saturation (the frozen tower drains colour).</item>
    /// <item>Split Toning: indigo shadows, pale cyan highlights.</item>
    /// <item>Vignette: deep indigo, slightly stronger than Khu 1–2.</item>
    /// </list>
    /// No Chromatic Aberration here: it stays the run-end signal (vol_RunEnd). Running the menu again on an existing
    /// profile asks before resetting its values (keeps the GUID, so scenes stay linked).
    /// </summary>
    internal static class TowerVolumeBuilder
    {
        public const string ProfilePath = "Assets/_Project/Settings/Volumes/vol_Tower.asset";
        private const string MenuName = "Build Tower Volume";

        [MenuItem("EchoGame/Art/Build Tower Volume")]
        private static void Build()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile != null && !EditorUtility.DisplayDialog(MenuName,
                    "vol_Tower already exists. Reset it to the task 3.6 values? Changes made to it by hand will be lost.",
                    "Reset", "Cancel"))
            {
                return;
            }

            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            var bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(0.9f);
            bloom.intensity.Override(1.5f);
            bloom.scatter.Override(0.6f);
            bloom.tint.Override(new Color32(200, 240, 255, 255));

            var colour = GetOrAdd<ColorAdjustments>(profile);
            colour.postExposure.Override(0.15f);
            colour.contrast.Override(12f);
            colour.colorFilter.Override(new Color32(244, 246, 255, 255));
            colour.saturation.Override(-15f);

            var toning = GetOrAdd<SplitToning>(profile);
            toning.shadows.Override(new Color32(64, 80, 160, 255));
            toning.highlights.Override(new Color32(192, 244, 255, 255));
            toning.balance.Override(-20f);

            var vignette = GetOrAdd<Vignette>(profile);
            vignette.color.Override(new Color32(10, 12, 36, 255));
            vignette.intensity.Override(0.35f);
            vignette.smoothness.Override(0.45f);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            Selection.activeObject = profile;
            Debug.Log($"[Level] {ProfilePath} ready: Bloom, Color Adjustments, Split Toning, Vignette.");
        }

        // A component added to a profile asset must also be saved inside the asset, hidden like the ones the
        // Volume inspector adds, or it is lost when Unity reloads.
        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component))
            {
                component.active = true;
                return component;
            }

            component = profile.Add<T>();
            component.name = typeof(T).Name;
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }
    }
}
