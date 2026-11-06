using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Move Facade Tiles From Ground To Decor (task 2.16): in every level scene, any tile
    /// on the Ground tilemap that is not the ground Rule Tile is a facade painted on the wrong tilemap. It is
    /// moved to Decor (same cell), so it stops being solid. Ground colliders are rebuilt, the scene is saved.
    /// Running it twice moves nothing the second time.
    /// </summary>
    internal static class DecorTileMover
    {
        private const string MenuName = "Move Facade Tiles From Ground To Decor";
        private const string ScenesFolder = "Assets/_Project/Scenes/Levels";
        private const string GroundTilePath = "Assets/_Project/Art/Tiles/tile_undercity_ground.asset";

        [MenuItem("EchoGame/Level/" + MenuName)]
        private static void MoveAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var groundTile = AssetDatabase.LoadAssetAtPath<TileBase>(GroundTilePath);
            if (groundTile == null)
            {
                Debug.LogError($"[{MenuName}] Ground tile not found at {GroundTilePath}.");
                return;
            }

            string startScene = SceneManager.GetActiveScene().path;
            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { ScenesFolder });
            int total = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                Tilemap ground = FindTilemap("Ground");
                Tilemap decor = FindTilemap("Decor");
                if (ground == null || decor == null)
                {
                    Debug.LogWarning($"[{MenuName}] {Path.GetFileNameWithoutExtension(path)}: Ground or Decor missing, skipped.");
                    continue;
                }

                int moved = 0;
                foreach (Vector3Int cell in ground.cellBounds.allPositionsWithin)
                {
                    TileBase tile = ground.GetTile(cell);
                    if (tile == null || tile == groundTile)
                    {
                        continue;
                    }

                    if (decor.GetTile(cell) == null)
                    {
                        decor.SetTile(cell, tile);
                    }

                    ground.SetTile(cell, null);
                    moved++;
                }

                if (moved == 0)
                {
                    continue;
                }

                ground.CompressBounds();
                if (ground.TryGetComponent(out TilemapCollider2D tilemapCollider))
                {
                    tilemapCollider.ProcessTilemapChanges();
                }

                if (ground.TryGetComponent(out CompositeCollider2D composite))
                {
                    composite.GenerateGeometry();
                }

                EditorUtility.SetDirty(ground);
                EditorUtility.SetDirty(decor);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[{MenuName}] {scene.name}: moved {moved} tile(s) to Decor.");
                total += moved;
            }

            if (!string.IsNullOrEmpty(startScene))
            {
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
            }

            Debug.Log($"[{MenuName}] Done, {total} tile(s) moved.");
        }

        private static Tilemap FindTilemap(string name)
        {
            foreach (Tilemap tilemap in Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (tilemap.gameObject.name == name)
                {
                    return tilemap;
                }
            }

            return null;
        }
    }
}
