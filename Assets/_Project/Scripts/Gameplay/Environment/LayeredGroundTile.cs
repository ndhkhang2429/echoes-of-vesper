using UnityEngine;
using UnityEngine.Tilemaps;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Ground tile that draws rooftop slabs from a layered sprite sheet (task 3.4, Skyline ground).
    /// Paint it like any tile: each cell looks at the cells above, below and beside it and
    /// <see cref="LayeredGroundRules"/> picks the right sprite (roof, facade, girder, stone, open edges).
    /// A Rule Tile cannot do this because the pattern also depends on world x, which keeps the roof joints
    /// lined up. Every cell is a full Grid collider, exactly like the Undercity ground, so the art never
    /// changes the physics and echoes replay the same.
    /// Built by EchoGame → Art → Build Skyline Ground Tile; the sprites come from spr_skyline_ground.
    /// </summary>
    [CreateAssetMenu(fileName = "tile_layered_ground", menuName = "EchoGame/Tiles/Layered Ground Tile")]
    public class LayeredGroundTile : TileBase
    {
        // The deepest neighbour above that still changes a cell's look (fourth row = plain stone).
        private const int DepthChecked = 3;

        [Tooltip("Sprites in LayeredGroundRules sheet order (kind * 16 + column * 4 + edge). Filled by the builder menu.")]
        [SerializeField] private Sprite[] _sprites = new Sprite[LayeredGroundRules.SpriteCount];

        [SerializeField] private Tile.ColliderType _colliderType = Tile.ColliderType.Grid;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            int depth = 0;
            while (depth < DepthChecked && IsGround(tilemap, position.x, position.y + depth + 1, position.z))
            {
                depth++;
            }

            int index = LayeredGroundRules.SpriteIndex(position.x, position.y, depth,
                IsGround(tilemap, position.x, position.y - 1, position.z),
                IsGround(tilemap, position.x - 1, position.y, position.z),
                IsGround(tilemap, position.x + 1, position.y, position.z));

            tileData.sprite = _sprites != null && index < _sprites.Length ? _sprites[index] : null;
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.gameObject = null;
            tileData.flags = TileFlags.LockTransform | TileFlags.LockColor;
            tileData.colliderType = _colliderType;
        }

        public override void RefreshTile(Vector3Int position, ITilemap tilemap)
        {
            // This cell changes the look of the three cells below it (their depth), the one above
            // (its "ground below") and the two beside it (their open edges).
            for (int dy = -DepthChecked; dy <= 1; dy++)
            {
                tilemap.RefreshTile(new Vector3Int(position.x, position.y + dy, position.z));
            }

            tilemap.RefreshTile(new Vector3Int(position.x - 1, position.y, position.z));
            tilemap.RefreshTile(new Vector3Int(position.x + 1, position.y, position.z));
        }

        private bool IsGround(ITilemap tilemap, int x, int y, int z)
        {
            return tilemap.GetTile(new Vector3Int(x, y, z)) == this;
        }
    }
}
