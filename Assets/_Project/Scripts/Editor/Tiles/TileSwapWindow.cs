using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Tiles
{
    /// <summary>
    /// Replaces every cell of one tile with another tile on a Tilemap (task 2.2).
    /// Used to turn a graybox level into real art without repainting it, so the
    /// layout (and the colliders the puzzle was tested with) stays exactly the same.
    /// Menu: EchoGame → Tiles → Swap Tile. Supports Undo (Ctrl+Z).
    /// </summary>
    public class TileSwapWindow : EditorWindow
    {
        private Tilemap _tilemap;
        private TileBase _fromTile;
        private TileBase _toTile;

        [MenuItem("EchoGame/Tiles/Swap Tile")]
        private static void Open()
        {
            var window = GetWindow<TileSwapWindow>("Swap Tile");
            window.minSize = new Vector2(300f, 130f);
        }

        private void OnEnable()
        {
            // Pre-fill with the selected Tilemap, if any.
            if (Selection.activeGameObject != null)
            {
                _tilemap = Selection.activeGameObject.GetComponent<Tilemap>();
            }
        }

        private void OnGUI()
        {
            _tilemap = (Tilemap)EditorGUILayout.ObjectField("Tilemap", _tilemap, typeof(Tilemap), true);
            _fromTile = (TileBase)EditorGUILayout.ObjectField("From Tile", _fromTile, typeof(TileBase), false);
            _toTile = (TileBase)EditorGUILayout.ObjectField("To Tile", _toTile, typeof(TileBase), false);

            bool ready = _tilemap != null && _fromTile != null && _toTile != null && _fromTile != _toTile;
            int count = _tilemap != null && _fromTile != null ? CountTiles(_tilemap, _fromTile) : 0;
            EditorGUILayout.HelpBox($"{count} cell(s) will be replaced.", MessageType.Info);

            using (new EditorGUI.DisabledScope(!ready || count == 0))
            {
                if (GUILayout.Button("Swap"))
                {
                    Undo.RegisterCompleteObjectUndo(_tilemap, "Swap Tile");
                    _tilemap.SwapTile(_fromTile, _toTile);
                    // Rule Tiles pick their sprite from neighbours, so refresh every cell.
                    _tilemap.RefreshAllTiles();
                    Debug.Log($"[TileSwap] Replaced {count} cell(s) of '{_fromTile.name}' with '{_toTile.name}' on '{_tilemap.name}'.", _tilemap);
                }
            }
        }

        private static int CountTiles(Tilemap tilemap, TileBase tile)
        {
            int count = 0;
            foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.GetTile(cell) == tile)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
