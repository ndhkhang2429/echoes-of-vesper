using System.Collections.Generic;
using EchoGame.Gameplay.Environment;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Tiles
{
    /// <summary>
    /// Menu EchoGame → Art → Build Skyline Tiles (task 3.4) creates or updates the Khu 2 tiles:
    /// <list type="bullet">
    /// <item>Art/Tiles/tile_skyline_ground: purple rooftop slab (<see cref="LayeredGroundTile"/>, sheet spr_skyline_ground), '#' in a blueprint.</item>
    /// <item>Art/Tiles/tile_skyline_tower: red brick tower roof (<see cref="LayeredGroundTile"/>, sheet spr_skyline_tower), '=' in a blueprint.</item>
    /// <item>Art/Tiles/SkylineDecor/tile_skyline_*: support pillar and braces for the Decor tilemap (plain Tiles, no
    /// collider, tinted darker so they read as standing behind the play space). The level builder places them.</item>
    /// </list>
    /// Safe to run again: the assets keep their GUIDs, so scenes and palettes that use them stay linked.
    /// </summary>
    internal static class SkylineTileBuilder
    {
        private const string MenuName = "Build Skyline Tiles";
        private const string SpriteFolder = "Assets/_Project/Art/Sprites/Environment/";
        private const string TileFolder = "Assets/_Project/Art/Tiles/";
        private const string DecorFolder = "Assets/_Project/Art/Tiles/SkylineDecor";
        private const string DecorSheet = "spr_skyline_decor";

        /// <summary>Darker than the ground so the pillars sit back behind Wren and the roofs.</summary>
        private static readonly Color DecorTint = new Color32(152, 144, 168, 255);

        /// <summary>Decor tile name of each planner piece (sprite spr_skyline_decor_{name}, tile tile_skyline_{name}).</summary>
        public static string DecorName(SupportPillarPlanner.Piece piece)
        {
            switch (piece)
            {
                case SupportPillarPlanner.Piece.PillarTop: return "pillar_top";
                case SupportPillarPlanner.Piece.PillarMid: return "pillar_mid";
                case SupportPillarPlanner.Piece.PillarBottom: return "pillar_bottom";
                case SupportPillarPlanner.Piece.BraceLeftBottomLeft: return "brace_l_bl";
                case SupportPillarPlanner.Piece.BraceLeftBottomRight: return "brace_l_br";
                case SupportPillarPlanner.Piece.BraceLeftTopLeft: return "brace_l_tl";
                case SupportPillarPlanner.Piece.BraceLeftTopRight: return "brace_l_tr";
                case SupportPillarPlanner.Piece.BraceRightBottomLeft: return "brace_r_bl";
                case SupportPillarPlanner.Piece.BraceRightBottomRight: return "brace_r_br";
                case SupportPillarPlanner.Piece.BraceRightTopLeft: return "brace_r_tl";
                default: return "brace_r_tr";
            }
        }

        public static string DecorTilePath(SupportPillarPlanner.Piece piece)
        {
            return DecorFolder + "/tile_skyline_" + DecorName(piece) + ".asset";
        }

        [MenuItem("EchoGame/Art/Build Skyline Tiles")]
        private static void Build()
        {
            var report = new List<string>();
            if (!BuildGround("spr_skyline_ground", "tile_skyline_ground", report)
                || !BuildGround("spr_skyline_tower", "tile_skyline_tower", report)
                || !BuildDecor(report))
            {
                return;
            }

            AssetDatabase.SaveAssets();
            string message = string.Join("\n", report);
            Debug.Log("[Tiles] " + message);
            EditorUtility.DisplayDialog(MenuName, message, "OK");
        }

        private static Dictionary<string, Sprite> SpritesOf(string sheet)
        {
            var byName = new Dictionary<string, Sprite>();
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(SpriteFolder + sheet + ".png"))
            {
                if (asset is Sprite sprite)
                {
                    byName[sprite.name] = sprite;
                }
            }

            return byName;
        }

        private static bool BuildGround(string sheet, string tileName, List<string> report)
        {
            Dictionary<string, Sprite> byName = SpritesOf(sheet);
            var sprites = new Sprite[LayeredGroundRules.SpriteCount];
            for (int i = 0; i < sprites.Length; i++)
            {
                string name = LayeredGroundRules.SpriteName(sheet + "_", i);
                if (!byName.TryGetValue(name, out sprites[i]))
                {
                    EditorUtility.DisplayDialog(MenuName, $"Sprite {name} missing in {SpriteFolder}{sheet}.png.\n"
                        + "Check that the PNG and its .meta were both copied.", "OK");
                    return false;
                }
            }

            string path = TileFolder + tileName + ".asset";
            var tile = AssetDatabase.LoadAssetAtPath<LayeredGroundTile>(path);
            bool created = tile == null;
            if (created)
            {
                tile = ScriptableObject.CreateInstance<LayeredGroundTile>();
                AssetDatabase.CreateAsset(tile, path);
            }

            var serialized = new SerializedObject(tile);
            SerializedProperty array = serialized.FindProperty("_sprites");
            array.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            }

            serialized.FindProperty("_colliderType").enumValueIndex = (int)Tile.ColliderType.Grid;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tile);
            report.Add((created ? "Created " : "Updated ") + path + $" ({sprites.Length} sprites).");
            return true;
        }

        private static bool BuildDecor(List<string> report)
        {
            Dictionary<string, Sprite> byName = SpritesOf(DecorSheet);
            if (!AssetDatabase.IsValidFolder(DecorFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art/Tiles", "SkylineDecor");
            }

            int count = 0;
            foreach (SupportPillarPlanner.Piece piece in System.Enum.GetValues(typeof(SupportPillarPlanner.Piece)))
            {
                string spriteName = DecorSheet + "_" + DecorName(piece);
                if (!byName.TryGetValue(spriteName, out Sprite sprite))
                {
                    EditorUtility.DisplayDialog(MenuName, $"Sprite {spriteName} missing in {SpriteFolder}{DecorSheet}.png.", "OK");
                    return false;
                }

                string path = DecorTilePath(piece);
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile == null)
                {
                    tile = ScriptableObject.CreateInstance<Tile>();
                    AssetDatabase.CreateAsset(tile, path);
                }

                tile.sprite = sprite;
                tile.color = DecorTint;
                tile.colliderType = Tile.ColliderType.None;
                tile.flags = TileFlags.LockColor | TileFlags.LockTransform;
                EditorUtility.SetDirty(tile);
                count++;
            }

            report.Add($"Built {count} decor tiles in {DecorFolder}.");
            return true;
        }
    }
}
