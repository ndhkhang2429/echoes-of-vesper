using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Makes the Ground tilemap of the open level match its blueprint again, cell by cell, and touches nothing else
    /// (task 4.5). For a small layout fix in a level that later tasks have already changed by menu (exit gate, ending,
    /// graffiti...): a full Build ... Levels would copy the template scene again and lose those changes.
    /// Shows how many cells change before doing it; Ctrl+Z undoes. Menu: EchoGame → Level → Sync Ground Tiles With Blueprint.
    /// </summary>
    public static class GroundTileSync
    {
        private const string MenuName = "Sync Ground Tiles With Blueprint";
        private const string UndercityGroundPath = "Assets/_Project/Art/Tiles/tile_undercity_ground.asset";
        private const string SkylineGroundPath = "Assets/_Project/Art/Tiles/tile_skyline_ground.asset";
        private const string SkylineTowerPath = "Assets/_Project/Art/Tiles/tile_skyline_tower.asset";

        [MenuItem("EchoGame/Level/" + MenuName)]
        private static void Sync()
        {
            Scene scene = SceneManager.GetActiveScene();
            LevelBlueprint blueprint = Find(scene.name);
            if (blueprint == null)
            {
                EditorUtility.DisplayDialog(MenuName, $"No blueprint is named {scene.name}. Open a level scene first.", "OK");
                return;
            }

            Tilemap ground = FindGround(scene);
            if (ground == null)
            {
                EditorUtility.DisplayDialog(MenuName, $"{scene.name} has no Grid/Ground tilemap.", "OK");
                return;
            }

            bool isUndercity = blueprint.Zone == LevelZone.Undercity;
            TileBase groundTile = AssetDatabase.LoadAssetAtPath<TileBase>(isUndercity ? UndercityGroundPath : SkylineGroundPath);
            TileBase towerTile = isUndercity ? null : AssetDatabase.LoadAssetAtPath<TileBase>(SkylineTowerPath);

            var cells = new List<Vector3Int>();
            var tiles = new List<TileBase>();
            int height = blueprint.Rows.Length;
            for (int row = 0; row < height; row++)
            {
                // Row 0 is the top of the level; cell y counts up from the bottom row (as LevelGrayboxBuilder).
                int y = height - 1 - row;
                string line = blueprint.Rows[row];
                for (int x = 0; x < line.Length; x++)
                {
                    char c = line[x];
                    TileBase wanted = c == '#' ? groundTile : c == '=' ? towerTile : null;
                    var cell = new Vector3Int(x, y, 0);
                    if (ground.GetTile(cell) != wanted)
                    {
                        cells.Add(cell);
                        tiles.Add(wanted);
                    }
                }
            }

            if (cells.Count == 0)
            {
                EditorUtility.DisplayDialog(MenuName, $"{scene.name} already matches its blueprint.", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog(MenuName, $"{cells.Count} cell(s) of {scene.name} will change. Continue?", "Change", "Cancel"))
            {
                return;
            }

            Undo.RegisterCompleteObjectUndo(ground, MenuName);
            ground.SetTiles(cells.ToArray(), tiles.ToArray());
            ground.CompressBounds();

            // Rebuild the colliders now, or a scene saved in the same frame keeps the old shape.
            if (ground.TryGetComponent(out TilemapCollider2D tilemapCollider))
            {
                tilemapCollider.ProcessTilemapChanges();
            }

            if (ground.TryGetComponent(out CompositeCollider2D composite))
            {
                composite.GenerateGeometry();
            }

            EditorUtility.SetDirty(ground);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log($"[Level] {scene.name}: {cells.Count} ground cell(s) changed to match the blueprint. Save the scene (Ctrl+S).");
        }

        private static LevelBlueprint Find(string sceneName)
        {
            foreach (LevelBlueprint[] set in new[] { UndercityBlueprints.All, SkylineBlueprints.All, TowerBlueprints.All })
            {
                foreach (LevelBlueprint blueprint in set)
                {
                    if (blueprint.SceneName == sceneName)
                    {
                        return blueprint;
                    }
                }
            }

            return null;
        }

        private static Tilemap FindGround(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name != "Grid")
                {
                    continue;
                }

                foreach (Tilemap tilemap in root.GetComponentsInChildren<Tilemap>(true))
                {
                    if (tilemap.gameObject.name == "Ground")
                    {
                        return tilemap;
                    }
                }
            }

            return null;
        }
    }
}
