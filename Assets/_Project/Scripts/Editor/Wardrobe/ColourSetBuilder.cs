using System.Collections.Generic;
using System.IO;
using EchoGame.Gameplay.Wardrobe;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Wardrobe
{
    /// <summary>
    /// Builds Wren's colour sets (task 4.4c). The menu EchoGame → Wardrobe → Build Colour Sets:
    /// 1. creates the colour set assets in Data/Wardrobe/Colours if missing (the 7 sets of 01_GDD, swaps below);
    ///    existing ones keep the swaps edited in their Inspector;
    /// 2. for every set with swaps, paints each frame used by ac_Wren with the swaps (exact colour match, alpha
    ///    kept) into Art/Sprites/Wardrobe/&lt;Set&gt;/, with the import settings of the original frame (pivot,
    ///    16 PPU, Point, Full Rect), so the recoloured frames line up pixel for pixel;
    /// 3. copies every clip of ac_Wren with the new frames into Art/Animations/Wardrobe/&lt;Set&gt;/ and makes an
    ///    Animator Override Controller, stored in the set with the run frames for the wardrobe preview;
    /// 4. creates or updates Data/Wardrobe/WardrobeCatalog_Wren (default set first, then by price);
    /// 5. adds CharacterOutfit to the Wren and Echo prefabs and wires it;
    /// 6. (task 4.4d) finds the head again in every frame, if Build Accessories has run once.
    /// Running it again repaints everything and keeps every asset's GUID, so references stay. To add a set:
    /// duplicate a colour set asset, give it a new Id / name / swaps, run the menu again.
    /// </summary>
    internal static class ColourSetBuilder
    {
        private const string BuilderName = "Build Colour Sets";
        public const string CharacterId = "wren";
        private const string BaseControllerPath = "Assets/_Project/Art/Animations/Wren/ac_Wren.controller";
        private const string DataFolder = "Assets/_Project/Data/Wardrobe";
        private const string ColoursFolder = DataFolder + "/Colours";
        public const string CatalogPath = DataFolder + "/WardrobeCatalog_Wren.asset";
        private const string SpritesFolder = "Assets/_Project/Art/Sprites/Wardrobe";
        private const string AnimationsFolder = "Assets/_Project/Art/Animations/Wardrobe";
        private const string WrenPrefabPath = "Assets/_Project/Prefabs/Player/Wren.prefab";
        private const string EchoPrefabPath = "Assets/_Project/Prefabs/Echo/Echo.prefab";

        // Wren's colours that a set may change (Warped City player). Skin, outline, white and the visor stay.
        private static readonly string[] SourceColours =
        {
            "ffd800", // jacket
            "ec7809", // jacket shade
            "c51aea", // hair light
            "93278f", // hair
            "442b61", // shorts, socks, hair shade
            "a096d1", // shoe trim
            "ff2245", // visor eye
        };

        private struct SetDefinition
        {
            public string Key;
            public string Name;
            public int Price;
            public string[] Colours; // Same order as SourceColours. Null = the original look.

            public SetDefinition(string key, string name, int price, params string[] colours)
            {
                Key = key;
                Name = name;
                Price = price;
                Colours = colours.Length > 0 ? colours : null;
            }
        }

        // 01_GDD (task 4.4c). Prices add up to 32 of the 60 tokens; the rest is left for the 4.4d accessories.
        private static readonly SetDefinition[] Definitions =
        {
            new SetDefinition("Courier", "COURIER", 0),
            new SetDefinition("Ember", "EMBER", 3, "e8423c", "a3202f", "4a4660", "2b2b3a", "1e1b2a", "ffb000", "ffd800"),
            new SetDefinition("Mint", "MINT", 4, "5fe0b0", "2e9c7c", "ff8ec4", "c84a8a", "2c3e50", "e8eef6", "ff2245"),
            new SetDefinition("Neon", "NEON", 4, "ff4fa3", "c21f74", "5ff4ff", "1fa3c2", "2b2150", "ffe14f", "5ff4ff"),
            new SetDefinition("Sky", "SKY", 5, "58a8ff", "2f5fc2", "ffc04a", "d9701e", "1f2d4a", "fcfcfc", "ff2245"),
            new SetDefinition("Moss", "MOSS", 6, "9cc94a", "5a8226", "b8743f", "7a4526", "3a2e24", "e0d090", "ffd800"),
            new SetDefinition("Shadow", "SHADOW", 10, "4c5274", "2f3350", "e8eef6", "a8b0c8", "15151f", "78dcff", "78dcff"),
        };

        [MenuItem("EchoGame/Wardrobe/Build Colour Sets")]
        private static void Build()
        {
            var baseController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(BaseControllerPath);
            if (baseController == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing file. Needed: " + BaseControllerPath, "OK");
                return;
            }

            EnsureFolder("Assets/_Project/Data", "Wardrobe");
            EnsureFolder(DataFolder, "Colours");
            EnsureFolder("Assets/_Project/Art/Sprites", "Wardrobe");
            EnsureFolder("Assets/_Project/Art/Animations", "Wardrobe");

            AnimationClip[] clips = DistinctClips(baseController);
            AnimationClip runClip = FindClip(clips, "Run");
            var sets = new List<ColourSetSO>();
            int frameCount = 0;
            try
            {
                for (int i = 0; i < Definitions.Length; i++)
                {
                    EditorUtility.DisplayProgressBar(BuilderName, Definitions[i].Name, (float)i / Definitions.Length);
                    ColourSetSO set = LoadOrCreateSet(Definitions[i]);
                    frameCount += BuildSet(set, Definitions[i].Key, baseController, clips, runClip);
                    sets.Add(set);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            // Sets added by hand (duplicated assets) are built too, after the defaults.
            foreach (string guid in AssetDatabase.FindAssets("t:ColourSetSO", new[] { ColoursFolder }))
            {
                var extra = AssetDatabase.LoadAssetAtPath<ColourSetSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (extra != null && !sets.Contains(extra) && extra.CharacterId == CharacterId)
                {
                    frameCount += BuildSet(extra, extra.name.Replace("Colours_", string.Empty), baseController, clips, runClip);
                    sets.Add(extra);
                }
            }

            WardrobeCatalogSO catalog = UpdateCatalog(sets);
            AccessoryBuilder.RefreshAnchors(catalog); // Task 4.4d: list the new frames for the accessories.
            string wren = AddOutfit(WrenPrefabPath, catalog);
            string echo = AddOutfit(EchoPrefabPath, catalog);
            AssetDatabase.SaveAssets();

            string report = $"{sets.Count} colour sets, {frameCount} recoloured frames.\nCatalog: {CatalogPath}\n{wren}\n{echo}";
            Debug.Log($"{BuilderName}: {report}");
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        // Returns how many frames were painted (0 for a set without swaps: it wears the original controller).
        private static int BuildSet(ColourSetSO set, string key, RuntimeAnimatorController baseController, AnimationClip[] clips,
            AnimationClip runClip)
        {
            if (set.Swaps == null || set.Swaps.Length == 0)
            {
                set.EditorSetBuilt(null, RunFrames(runClip, null));
                EditorUtility.SetDirty(set);
                return 0;
            }

            EnsureFolder(SpritesFolder, key);
            EnsureFolder(AnimationsFolder, key);
            string spriteFolder = SpritesFolder + "/" + key;
            string animationFolder = AnimationsFolder + "/" + key;

            // 1. Paint every frame once (a frame used by two clips, like the fall frame, is painted once).
            var painted = new Dictionary<Sprite, Sprite>();
            foreach (AnimationClip clip in clips)
            {
                foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
                {
                    foreach (ObjectReferenceKeyframe frame in AnimationUtility.GetObjectReferenceCurve(clip, binding))
                    {
                        if (frame.value is Sprite sprite && !painted.ContainsKey(sprite))
                        {
                            painted.Add(sprite, null);
                        }
                    }
                }
            }

            var sources = new List<Sprite>(painted.Keys);
            foreach (Sprite source in sources)
            {
                painted[source] = PaintFrame(source, set.Swaps, spriteFolder, key);
            }

            // 2. One copy of each clip with the painted frames, 3. the override controller.
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (AnimationClip clip in clips)
            {
                string clipName = clip.name.Replace("anim_Wren_", "anim_Wren_" + key + "_");
                AnimationClip copy = CopyClip(clip, animationFolder + "/" + clipName + ".anim", painted);
                overrides.Add(new KeyValuePair<AnimationClip, AnimationClip>(clip, copy));
            }

            string controllerPath = animationFolder + "/aoc_Wren_" + key + ".overrideController";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(controllerPath);
            if (controller == null)
            {
                controller = new AnimatorOverrideController(baseController);
                AssetDatabase.CreateAsset(controller, controllerPath);
            }
            else
            {
                controller.runtimeAnimatorController = baseController;
            }

            controller.ApplyOverrides(overrides);
            EditorUtility.SetDirty(controller);
            set.EditorSetBuilt(controller, RunFrames(runClip, painted));
            EditorUtility.SetDirty(set);
            return sources.Count;
        }

        private static Sprite PaintFrame(Sprite source, ColourSetSO.ColourSwap[] swaps, string folder, string key)
        {
            string sourcePath = AssetDatabase.GetAssetPath(source.texture);
            string targetPath = folder + "/spr_wren_" + key.ToLowerInvariant() + "_" + Path.GetFileName(sourcePath);

            // Read the PNG file itself, so the original's import settings (not readable) never change.
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(sourcePath));
            Color32[] pixels = texture.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color32 pixel = pixels[i];
                if (pixel.a == 0)
                {
                    continue;
                }

                for (int s = 0; s < swaps.Length; s++)
                {
                    Color32 from = swaps[s].From;
                    if (pixel.r == from.r && pixel.g == from.g && pixel.b == from.b)
                    {
                        Color32 to = swaps[s].To;
                        pixels[i] = new Color32(to.r, to.g, to.b, pixel.a);
                        break;
                    }
                }
            }

            texture.SetPixels32(pixels);
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);

            bool isNew = !File.Exists(targetPath);
            File.WriteAllBytes(targetPath, png);
            if (isNew)
            {
                // Same import settings as the original frame (pivot, PPU, Point, Full Rect...), with a new GUID.
                string meta = File.ReadAllText(sourcePath + ".meta");
                string sourceGuid = AssetDatabase.AssetPathToGUID(sourcePath);
                meta = meta.Replace(sourceGuid, GUID.Generate().ToString());
                File.WriteAllText(targetPath + ".meta", meta);
            }

            AssetDatabase.ImportAsset(targetPath, ImportAssetOptions.ForceUpdate);
            Sprite painted = AssetDatabase.LoadAssetAtPath<Sprite>(targetPath);
            if (painted == null)
            {
                Debug.LogWarning($"{BuilderName}: {targetPath} did not import as a sprite.");
            }

            return painted;
        }

        private static AnimationClip CopyClip(AnimationClip source, string path, Dictionary<Sprite, Sprite> painted)
        {
            var copy = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool isNew = copy == null;
            if (isNew)
            {
                copy = new AnimationClip();
            }

            EditorUtility.CopySerialized(source, copy);
            copy.name = Path.GetFileNameWithoutExtension(path);
            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(source))
            {
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(source, binding);
                for (int i = 0; i < keys.Length; i++)
                {
                    if (keys[i].value is Sprite sprite && painted.TryGetValue(sprite, out Sprite replacement) && replacement != null)
                    {
                        keys[i].value = replacement;
                    }
                }

                AnimationUtility.SetObjectReferenceCurve(copy, binding, keys);
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(copy, path);
            }
            else
            {
                EditorUtility.SetDirty(copy);
            }

            return copy;
        }

        // The run clip's frames in time order, painted if a map is given.
        private static Sprite[] RunFrames(AnimationClip runClip, Dictionary<Sprite, Sprite> painted)
        {
            var frames = new List<Sprite>();
            if (runClip == null)
            {
                return frames.ToArray();
            }

            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(runClip))
            {
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(runClip, binding);
                System.Array.Sort(keys, (a, b) => a.time.CompareTo(b.time));
                foreach (ObjectReferenceKeyframe key in keys)
                {
                    if (key.value is Sprite sprite)
                    {
                        Sprite frame = painted != null && painted.TryGetValue(sprite, out Sprite replacement) && replacement != null
                            ? replacement
                            : sprite;
                        // A looping clip repeats its first frame at the end: keep each frame once.
                        if (frames.Count == 0 || frames[frames.Count - 1] != frame)
                        {
                            frames.Add(frame);
                        }
                    }
                }

                break;
            }

            if (frames.Count > 1 && frames[0] == frames[frames.Count - 1])
            {
                frames.RemoveAt(frames.Count - 1);
            }

            return frames.ToArray();
        }

        private static ColourSetSO LoadOrCreateSet(SetDefinition definition)
        {
            string path = ColoursFolder + "/Colours_" + definition.Key + ".asset";
            var set = AssetDatabase.LoadAssetAtPath<ColourSetSO>(path);
            if (set != null)
            {
                return set;
            }

            set = ScriptableObject.CreateInstance<ColourSetSO>();
            Color32 swatch = Hex(definition.Colours != null ? definition.Colours[0] : SourceColours[0]);
            set.EditorSetup(CharacterId + "_colours_" + definition.Key.ToLowerInvariant(), definition.Name, CharacterId, definition.Price, swatch);
            var swaps = new ColourSetSO.ColourSwap[definition.Colours != null ? SourceColours.Length : 0];
            for (int i = 0; i < swaps.Length; i++)
            {
                swaps[i] = new ColourSetSO.ColourSwap(Hex(SourceColours[i]), Hex(definition.Colours[i]));
            }

            set.EditorSetSwaps(swaps);
            AssetDatabase.CreateAsset(set, path);
            return set;
        }

        private static WardrobeCatalogSO UpdateCatalog(List<ColourSetSO> sets)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WardrobeCatalogSO>(CatalogPath);
            bool isNew = catalog == null;
            if (isNew)
            {
                catalog = ScriptableObject.CreateInstance<WardrobeCatalogSO>();
            }

            // Keep items already in the catalog that are not colour sets (accessories from 4.4d).
            var items = new List<CosmeticItemSO>();
            ColourSetSO defaultSet = sets.Count > 0 ? sets[0] : null;
            var sorted = new List<ColourSetSO>(sets);
            sorted.Sort((a, b) => a == b ? 0 : a == defaultSet ? -1 : b == defaultSet ? 1 : a.Price.CompareTo(b.Price));
            items.AddRange(sorted);
            for (int i = 0; i < catalog.Count; i++)
            {
                CosmeticItemSO item = catalog.Get(i);
                if (item != null && !(item is ColourSetSO) && !items.Contains(item))
                {
                    items.Add(item);
                }
            }

            catalog.EditorSetup(CharacterId, defaultSet, items.ToArray());
            if (isNew)
            {
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            else
            {
                EditorUtility.SetDirty(catalog);
            }

            return catalog;
        }

        private static string AddOutfit(string prefabPath, WardrobeCatalogSO catalog)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            {
                return prefabPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var animator = root.GetComponentInChildren<Animator>(true);
                if (animator == null)
                {
                    return Path.GetFileName(prefabPath) + ": no Animator, CharacterOutfit not added.";
                }

                var outfit = root.GetComponent<CharacterOutfit>();
                bool isNew = outfit == null;
                if (isNew)
                {
                    outfit = root.AddComponent<CharacterOutfit>();
                }

                var serialized = new SerializedObject(outfit);
                serialized.FindProperty("_catalog").objectReferenceValue = catalog;
                serialized.FindProperty("_animator").objectReferenceValue = animator;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return Path.GetFileName(prefabPath) + (isNew ? ": CharacterOutfit added." : ": CharacterOutfit updated.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static AnimationClip[] DistinctClips(RuntimeAnimatorController controller)
        {
            var list = new List<AnimationClip>();
            foreach (AnimationClip clip in controller.animationClips)
            {
                if (clip != null && !list.Contains(clip))
                {
                    list.Add(clip);
                }
            }

            return list.ToArray();
        }

        private static AnimationClip FindClip(AnimationClip[] clips, string suffix)
        {
            foreach (AnimationClip clip in clips)
            {
                if (clip.name.EndsWith(suffix))
                {
                    return clip;
                }
            }

            return null;
        }

        private static Color32 Hex(string hex)
        {
            return new Color32(System.Convert.ToByte(hex.Substring(0, 2), 16), System.Convert.ToByte(hex.Substring(2, 2), 16),
                System.Convert.ToByte(hex.Substring(4, 2), 16), 255);
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
