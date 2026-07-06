using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace AshenVeil.World
{
    /// <summary>
    /// Pseudo-3D wall tile (plan B, owner decision 2026-07-06): a wall cell whose southern
    /// neighbor on the SAME tilemap is empty (i.e. it borders walkable ground) renders a
    /// vertical FRONT FACE sprite, so walls read as raised blocks like a classic ARPG instead
    /// of dark flat floor; all other wall cells render the seamless top pattern (same 4x4
    /// scheme as PatternTile). Purely visual - every cell keeps the full Grid collider, so
    /// collision, the baked layout, and saves are untouched. With an empty face list it
    /// degrades to the plan-A flat-top look.
    /// Asset, not a component: Tile_DungeonWall is this type (converted in place, same GUID).
    /// </summary>
    [CreateAssetMenu(fileName = "WallFaceTile", menuName = "AshenVeil/World/Wall Face Tile")]
    public class WallFaceTile : TileBase
    {
        [Tooltip("Wall TOP sprites, row-major from the source image's BOTTOM-LEFT piece (same ordering rule as PatternTile).")]
        [SerializeField] private List<Sprite> topSprites = new List<Sprite>();

        [Tooltip("Top pattern width in cells (columns in the sprite grid).")]
        [SerializeField] private int topGridWidth = 4;

        [Tooltip("Top pattern height in cells (rows in the sprite grid).")]
        [SerializeField] private int topGridHeight = 4;

        [Tooltip("Wall FRONT FACE sprites - horizontal variants picked by column. Drawn on wall cells with open ground below. Empty = plan-A flat-top fallback.")]
        [SerializeField] private List<Sprite> faceSprites = new List<Sprite>();

        [Tooltip("Collider generated per cell. Grid = full cell, matching the previous square wall collider exactly.")]
        [SerializeField] private Tile.ColliderType colliderType = Tile.ColliderType.Grid;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            // White + locks: the art carries its own palette and orientation.
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.flags = TileFlags.LockColor | TileFlags.LockTransform;
            tileData.colliderType = colliderType;

            // The walls tilemap holds nothing but wall tiles, so "no tile below" means this
            // cell borders walkable ground to the south and shows its front face.
            bool belowOccupied = tilemap.GetTile(position + Vector3Int.down) != null;
            tileData.sprite = PickSprite(position, belowOccupied);
        }

        /// <summary>Placing or removing a wall changes whether the cell ABOVE it shows its top
        /// or its face, so that neighbor must re-evaluate too (edit/bake time only - the baked
        /// scene never mutates wall cells at runtime).</summary>
        public override void RefreshTile(Vector3Int position, ITilemap tilemap)
        {
            tilemap.RefreshTile(position);
            tilemap.RefreshTile(position + Vector3Int.up);
        }

        private Sprite PickSprite(Vector3Int position, bool belowOccupied)
        {
            if (!belowOccupied && faceSprites != null && faceSprites.Count > 0)
            {
                return faceSprites[Mod(position.x, faceSprites.Count)];
            }

            if (topSprites == null || topSprites.Count == 0)
            {
                return null;
            }

            int width = Mathf.Max(1, topGridWidth);
            int height = Mathf.Max(1, topGridHeight);
            int index = Mod(position.y, height) * width + Mod(position.x, width);

            // A short sprite list (authoring mistake) degrades to a wrapped pick instead of null.
            return topSprites[index < topSprites.Count ? index : index % topSprites.Count];
        }

        /// <summary>True modulo: negative cell coordinates keep walking the pattern seamlessly.</summary>
        private static int Mod(int value, int modulus)
        {
            int remainder = value % modulus;
            return remainder < 0 ? remainder + modulus : remainder;
        }

        // Clamps inspector input so invalid values never reach the tilemap.
        private void OnValidate()
        {
            if (topGridWidth < 1) topGridWidth = 1;
            if (topGridHeight < 1) topGridHeight = 1;
        }
    }
}
