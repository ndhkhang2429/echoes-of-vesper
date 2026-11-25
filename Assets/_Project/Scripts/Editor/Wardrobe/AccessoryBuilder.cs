using System.Collections.Generic;
using System.IO;
using EchoGame.Core.Save;
using EchoGame.Gameplay.Wardrobe;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Wardrobe
{
    /// <summary>
    /// Builds Wren's accessories (task 4.4d). The menu EchoGame → Wardrobe → Build Accessories:
    /// 1. sets the import settings of every PNG in Art/Sprites/Wardrobe/Accessories (Sprite, 16 PPU, pivot Bottom
    ///    Left, Point, no compression, Full Rect);
    /// 2. creates the 8 accessory assets of 01_GDD in Data/Wardrobe/Accessories if missing (existing ones keep what
    ///    was edited in their Inspector; an empty Sprite is filled in);
    /// 3. finds Wren's head in every frame of ac_Wren (HeadFinder: the head of idle-2 as a template, 4 quarter turns)
    ///    and writes Data/Wardrobe/AccessoryAnchors_Wren, listing each frame with its copies in every colour set.
    ///    Frames marked Locked keep what was set by hand;
    /// 4. puts the accessories in WardrobeCatalog_Wren after the colour sets (HEAD, then NECK, by price), with the
    ///    anchors; accessory assets added by hand to the folder are included too;
    /// 5. adds the rig Visual/Accessories/Socket/Head, Neck to the Wren and Echo prefabs and wires CharacterOutfit.
    /// Running it again keeps every GUID. Build Colour Sets calls step 3 again by itself, so a new colour set's
    /// frames are found too. To add an accessory: draw a PNG in head space (see AccessorySO), put it in the folder,
    /// create an Accessory asset (Create → EchoGame → Wardrobe → Accessory) in Data/Wardrobe/Accessories, run the menu.
    /// </summary>
    internal static class AccessoryBuilder
    {
        private const string BuilderName = "Build Accessories";
        private const string BaseControllerPath = "Assets/_Project/Art/Animations/Wren/ac_Wren.controller";
        private const string SpritesFolder = "Assets/_Project/Art/Sprites/Wardrobe/Accessories";
        private const string DataFolder = "Assets/_Project/Data/Wardrobe";
        private const string AccessoriesFolder = DataFolder + "/Accessories";
        private const string AnchorsPath = DataFolder + "/AccessoryAnchors_Wren.asset";
        private const string WrenPrefabPath = "Assets/_Project/Prefabs/Player/Wren.prefab";
        private const string EchoPrefabPath = "Assets/_Project/Prefabs/Echo/Echo.prefab";
        private const float PixelsPerUnit = 16f;

        // The head template: Wren's upright idle-2 frame, the box around hair and visor (pixels, y up).
        private const string TemplateFramePath = "Assets/ThirdParty/WarpedCity/SPRITES/player/idle/idle-2.png";
        private static readonly RectInt TemplateBox = new RectInt(31, 42, 10, 8);
        private static readonly string[] HeadColours = { "c51aea", "93278f", "323751", "81709a" }; // Hair, hair, visor, visor.
        // Below this share of matching template pixels the frame is reported, to check by eye.
        private const float LowScore = 0.4f;

        private struct Definition
        {
            public string Key;
            public string Name;
            public CosmeticSlot Slot;
            public int Price;
            public string Swatch;
            public Vector2Int Offset;

            public Definition(string key, string name, CosmeticSlot slot, int price, string swatch, int offsetX, int offsetY)
            {
                Key = key;
                Name = name;
                Slot = slot;
                Price = price;
                Swatch = swatch;
                Offset = new Vector2Int(offsetX, offsetY);
            }
        }

        // 01_GDD (task 4.4d): 26 tokens; with the 32 of the colour sets, 58 of the 60 stars buy everything.
        // Offsets: head-space pixel of each PNG's bottom-left (drawn by task-4.4d/tools/items.py).
        private static readonly Definition[] Definitions =
        {
            new Definition("Beanie", "BEANIE", CosmeticSlot.Head, 2, "2ec4b6", -1, 6),
            new Definition("Cap", "CAP", CosmeticSlot.Head, 3, "e8423c", 0, 7),
            new Definition("Antenna", "ANTENNA", CosmeticSlot.Head, 3, "ff2245", 2, 8),
            new Definition("Headphones", "HEADPHONES", CosmeticSlot.Head, 4, "78dcff", 0, 2),
            new Definition("Halo", "HALO", CosmeticSlot.Head, 5, "ffe14f", 1, 10),
            new Definition("Scarf", "SCARF", CosmeticSlot.Neck, 2, "ff4fa3", -3, -6),
            new Definition("Bandana", "BANDANA", CosmeticSlot.Neck, 3, "58a8ff", 2, -6),
            new Definition("Collar", "LED COLLAR", CosmeticSlot.Neck, 4, "5ff4ff", 3, -3),
        };

        [MenuItem("EchoGame/Wardrobe/Build Accessories")]
        private static void Build()
        {
            WardrobeCatalogSO catalog = AssetDatabase.LoadAssetAtPath<WardrobeCatalogSO>(ColourSetBuilder.CatalogPath);
            if (catalog == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Run EchoGame → Wardrobe → Build Colour Sets first. Missing: " + ColourSetBuilder.CatalogPath, "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder(SpritesFolder))
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing folder with the accessory PNGs: " + SpritesFolder, "OK");
                return;
            }

            EnsureFolder(DataFolder, "Accessories");
            int imported = FixImportSettings();

            var accessories = new List<AccessorySO>();
            foreach (Definition definition in Definitions)
            {
                AccessorySO item = LoadOrCreate(definition);
                if (item != null)
                {
                    accessories.Add(item);
                }
            }

            // Accessories added by hand.
            foreach (string guid in AssetDatabase.FindAssets("t:AccessorySO", new[] { AccessoriesFolder }))
            {
                var extra = AssetDatabase.LoadAssetAtPath<AccessorySO>(AssetDatabase.GUIDToAssetPath(guid));
                if (extra != null && !accessories.Contains(extra) && extra.CharacterId == ColourSetBuilder.CharacterId)
                {
                    accessories.Add(extra);
                }
            }

            string anchorReport = BuildAnchors(catalog, out AccessoryAnchorsSO anchors);
            if (anchors == null)
            {
                EditorUtility.DisplayDialog(BuilderName, anchorReport, "OK");
                return;
            }

            UpdateCatalog(catalog, accessories, anchors);
            string wren = AddRig(WrenPrefabPath, catalog);
            string echo = AddRig(EchoPrefabPath, catalog);
            AssetDatabase.SaveAssets();

            string report = $"{accessories.Count} accessories ({imported} PNGs set up).\n{anchorReport}\n{wren}\n{echo}";
            Debug.Log($"{BuilderName}: {report}");
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        /// <summary>
        /// Called by Build Colour Sets after it repaints the frames: finds the head again so new colour sets are
        /// listed. Does nothing before the first Build Accessories (no anchors yet).
        /// </summary>
        public static void RefreshAnchors(WardrobeCatalogSO catalog)
        {
            if (catalog == null || AssetDatabase.LoadAssetAtPath<AccessoryAnchorsSO>(AnchorsPath) == null)
            {
                return;
            }

            Debug.Log($"{BuilderName}: {BuildAnchors(catalog, out _)}");
        }

        private static int FixImportSettings()
        {
            int count = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
                {
                    continue;
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = PixelsPerUnit;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.BottomLeft;
                settings.spritePivot = Vector2.zero;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteExtrude = 0;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
                count++;
            }

            return count;
        }

        private static AccessorySO LoadOrCreate(Definition definition)
        {
            string spritePath = SpritesFolder + "/spr_acc_" + definition.Key.ToLowerInvariant() + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            string path = AccessoriesFolder + "/Accessory_" + definition.Key + ".asset";
            var item = AssetDatabase.LoadAssetAtPath<AccessorySO>(path);
            if (item != null)
            {
                if (item.Sprite == null && sprite != null)
                {
                    item.EditorSetAccessory(item.Slot, sprite, item.Offset, item.SortingOffset);
                    EditorUtility.SetDirty(item);
                }

                return item;
            }

            if (sprite == null)
            {
                Debug.LogWarning($"{BuilderName}: {spritePath} not found, {definition.Name} skipped.");
                return null;
            }

            item = ScriptableObject.CreateInstance<AccessorySO>();
            string slotName = definition.Slot == CosmeticSlot.Neck ? "neck" : "head";
            item.EditorSetup(ColourSetBuilder.CharacterId + "_" + slotName + "_" + definition.Key.ToLowerInvariant(), definition.Name,
                ColourSetBuilder.CharacterId, definition.Price, Hex(definition.Swatch));
            item.EditorSetAccessory(definition.Slot, sprite, definition.Offset, 1);
            AssetDatabase.CreateAsset(item, path);
            return item;
        }

        private static string BuildAnchors(WardrobeCatalogSO catalog, out AccessoryAnchorsSO anchors)
        {
            anchors = null;
            var baseController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(BaseControllerPath);
            if (baseController == null)
            {
                return "Missing file. Needed: " + BaseControllerPath;
            }

            if (!ReadPixels(TemplateFramePath, out Color32[] templatePixels, out int templateWidth, out int templateHeight))
            {
                return "Missing file. Needed: " + TemplateFramePath;
            }

            var colours = new Color32[HeadColours.Length];
            for (int i = 0; i < colours.Length; i++)
            {
                colours[i] = Hex(HeadColours[i]);
            }

            HeadCell[] template = HeadFinder.Cut(templatePixels, templateWidth, templateHeight, TemplateBox, colours);

            // Frames in clip order, each with its copies in every colour set.
            var frames = new List<Sprite>();
            var variants = new Dictionary<Sprite, List<Sprite>>();
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (AnimationClip clip in baseController.animationClips)
            {
                foreach (Sprite sprite in KeySprites(clip))
                {
                    if (sprite != null && !variants.ContainsKey(sprite))
                    {
                        frames.Add(sprite);
                        variants.Add(sprite, new List<Sprite> { sprite });
                    }
                }
            }

            for (int i = 0; i < catalog.Count; i++)
            {
                if (!(catalog.Get(i) is ColourSetSO set) || set.Controller == null)
                {
                    continue;
                }

                set.Controller.GetOverrides(overrides);
                foreach (KeyValuePair<AnimationClip, AnimationClip> pair in overrides)
                {
                    if (pair.Key == null || pair.Value == null)
                    {
                        continue;
                    }

                    List<Sprite> original = KeySprites(pair.Key);
                    List<Sprite> painted = KeySprites(pair.Value);
                    for (int k = 0; k < original.Count && k < painted.Count; k++)
                    {
                        if (original[k] != null && painted[k] != null && variants.TryGetValue(original[k], out List<Sprite> list)
                            && !list.Contains(painted[k]))
                        {
                            list.Add(painted[k]);
                        }
                    }
                }
            }

            anchors = AssetDatabase.LoadAssetAtPath<AccessoryAnchorsSO>(AnchorsPath);
            bool isNew = anchors == null;
            if (isNew)
            {
                anchors = ScriptableObject.CreateInstance<AccessoryAnchorsSO>();
            }

            var result = new AccessoryAnchorsSO.Frame[frames.Count];
            var low = new List<string>();
            int locked = 0;
            for (int i = 0; i < frames.Count; i++)
            {
                Sprite sprite = frames[i];
                Sprite[] sprites = variants[sprite].ToArray();
                if (TryGetLocked(anchors, sprite, out AccessoryAnchorsSO.Frame kept))
                {
                    kept.Sprites = sprites;
                    result[i] = kept;
                    locked++;
                    continue;
                }

                string path = AssetDatabase.GetAssetPath(sprite.texture);
                if (!ReadPixels(path, out Color32[] pixels, out int width, out int height))
                {
                    result[i] = new AccessoryAnchorsSO.Frame { Sprites = sprites, Hidden = true };
                    low.Add(sprite.name + " (unreadable, hidden)");
                    continue;
                }

                HeadPose pose = HeadFinder.Find(pixels, width, height, template);
                // Socket from the sprite's pivot (Sprite.pivot is in pixels from the sprite's bottom-left).
                Vector2 socket = new Vector2(pose.Origin.x - sprite.rect.x, pose.Origin.y - sprite.rect.y) - sprite.pivot;
                result[i] = new AccessoryAnchorsSO.Frame
                {
                    Sprites = sprites,
                    Socket = socket,
                    QuarterTurns = pose.QuarterTurns,
                    Score = pose.Score,
                };

                if (pose.Score < template.Length * LowScore)
                {
                    low.Add($"{sprite.name} ({pose.Score}/{template.Length})");
                }
            }

            anchors.EditorSetFrames(PixelsPerUnit, template.Length, result);
            if (isNew)
            {
                AssetDatabase.CreateAsset(anchors, AnchorsPath);
            }
            else
            {
                EditorUtility.SetDirty(anchors);
            }

            catalog.EditorSetAnchors(anchors);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            string report = $"Head found in {frames.Count - locked} frames ({locked} locked), {template.Length}-pixel template.";
            if (low.Count > 0)
            {
                report += "\nCheck by eye (few pixels matched): " + string.Join(", ", low);
            }

            return report;
        }

        private static bool TryGetLocked(AccessoryAnchorsSO anchors, Sprite sprite, out AccessoryAnchorsSO.Frame frame)
        {
            for (int i = 0; i < anchors.Count; i++)
            {
                AccessoryAnchorsSO.Frame candidate = anchors.Get(i);
                if (candidate.Locked && candidate.Sprites != null && candidate.Sprites.Length > 0 && candidate.Sprites[0] == sprite)
                {
                    frame = candidate;
                    return true;
                }
            }

            frame = default;
            return false;
        }

        // The sprites of a clip's first sprite curve, in time order (one per key).
        private static List<Sprite> KeySprites(AnimationClip clip)
        {
            var sprites = new List<Sprite>();
            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                if (binding.type != typeof(SpriteRenderer))
                {
                    continue;
                }

                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                System.Array.Sort(keys, (a, b) => a.time.CompareTo(b.time));
                foreach (ObjectReferenceKeyframe key in keys)
                {
                    sprites.Add(key.value as Sprite);
                }

                break;
            }

            return sprites;
        }

        // Reads the PNG file itself, so the frame's import settings (not readable) never change.
        private static bool ReadPixels(string path, out Color32[] pixels, out int width, out int height)
        {
            pixels = null;
            width = 0;
            height = 0;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return false;
            }

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            bool loaded = texture.LoadImage(File.ReadAllBytes(path));
            if (loaded)
            {
                pixels = texture.GetPixels32();
                width = texture.width;
                height = texture.height;
            }

            Object.DestroyImmediate(texture);
            return loaded;
        }

        private static void UpdateCatalog(WardrobeCatalogSO catalog, List<AccessorySO> accessories, AccessoryAnchorsSO anchors)
        {
            // Colour sets first, as Build Colour Sets left them; then HEAD and NECK, each by price (stable).
            var items = new List<CosmeticItemSO>();
            for (int i = 0; i < catalog.Count; i++)
            {
                CosmeticItemSO item = catalog.Get(i);
                if (item != null && !(item is AccessorySO) && !items.Contains(item))
                {
                    items.Add(item);
                }
            }

            var sorted = new List<AccessorySO>(accessories);
            var order = new Dictionary<AccessorySO, int>();
            for (int i = 0; i < sorted.Count; i++)
            {
                order[sorted[i]] = i;
            }

            sorted.Sort((a, b) =>
            {
                int bySlot = a.Slot.CompareTo(b.Slot);
                if (bySlot != 0)
                {
                    return bySlot;
                }

                int byPrice = a.Price.CompareTo(b.Price);
                return byPrice != 0 ? byPrice : order[a].CompareTo(order[b]);
            });
            items.AddRange(sorted);
            catalog.EditorSetup(catalog.CharacterId, catalog.DefaultColours, items.ToArray());
            catalog.EditorSetAnchors(anchors);
            EditorUtility.SetDirty(catalog);
        }

        private static string AddRig(string prefabPath, WardrobeCatalogSO catalog)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            {
                return prefabPath + " not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var outfit = root.GetComponent<CharacterOutfit>();
                var animator = root.GetComponentInChildren<Animator>(true);
                SpriteRenderer body = animator != null ? animator.GetComponent<SpriteRenderer>() : null;
                if (outfit == null || body == null)
                {
                    return Path.GetFileName(prefabPath) + ": needs CharacterOutfit (Build Colour Sets) and a SpriteRenderer next to the Animator. Rig not added.";
                }

                Transform flipRoot = FindOrCreate(body.transform, "Accessories");
                Transform socket = FindOrCreate(flipRoot, "Socket");
                SpriteRenderer head = FindOrCreateRenderer(socket, "Head");
                SpriteRenderer neck = FindOrCreateRenderer(socket, "Neck");

                var serialized = new SerializedObject(outfit);
                serialized.FindProperty("_catalog").objectReferenceValue = catalog;
                serialized.FindProperty("_renderer").objectReferenceValue = body;
                serialized.FindProperty("_flipRoot").objectReferenceValue = flipRoot;
                serialized.FindProperty("_socket").objectReferenceValue = socket;
                serialized.FindProperty("_headRenderer").objectReferenceValue = head;
                serialized.FindProperty("_neckRenderer").objectReferenceValue = neck;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return Path.GetFileName(prefabPath) + ": accessory rig ready (Visual/Accessories/Socket/Head, Neck).";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Transform FindOrCreate(Transform parent, string childName)
        {
            Transform child = parent.Find(childName);
            if (child == null)
            {
                child = new GameObject(childName).transform;
                child.SetParent(parent, false);
            }

            child.localPosition = Vector3.zero;
            child.localRotation = Quaternion.identity;
            child.localScale = Vector3.one;
            return child;
        }

        private static SpriteRenderer FindOrCreateRenderer(Transform parent, string childName)
        {
            Transform child = FindOrCreate(parent, childName);
            if (!child.TryGetComponent(out SpriteRenderer renderer))
            {
                renderer = child.gameObject.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = null; // Filled in at runtime from what is worn.
            child.gameObject.SetActive(false);
            return renderer;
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
