using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace AshenVeil.World
{
    /// <summary>
    /// Tile that spreads a fixed grid of sprites across the tilemap by cell position, so a large
    /// seamless texture sliced into cell-sized pieces spans many cells with its seams intact
    /// (cell (x, y) always shows the same piece - deterministic, nothing random). Shuffling the
    /// pieces instead would break edge continuity: slices only match the neighbors they had in
    /// the source image. Used by the dungeon floor: one 1024px seamless master sliced 4x4 gives
    /// a 4-unit visual repeat instead of the 1-unit repeat a single tile would produce.
    /// Sprites are ordered row-major starting at the source image's BOTTOM-LEFT piece, so
    /// tilemap +Y (up) walks up the image.
    /// Asset, not a component: referenced by baked Ground tilemaps (e.g. Tile_DungeonGround).
    /// </summary>
    [CreateAssetMenu(fileName = "PatternTile", menuName = "AshenVeil/World/Pattern Tile")]
    public class PatternTile : TileBase
    {
        [Tooltip("Cell sprites, row-major from the source image's BOTTOM-LEFT piece (index = row * Grid Width + column, rows counted upward).")]
        [SerializeField] private List<Sprite> sprites = new List<Sprite>();

        [Tooltip("Pattern width in cells (columns in the sprite grid).")]
        [SerializeField] private int gridWidth = 4;

        [Tooltip("Pattern height in cells (rows in the sprite grid).")]
        [SerializeField] private int gridHeight = 4;

        [Tooltip("Collider generated per cell. None for visual-only floors; Sprite/Grid for wall tilemaps with a TilemapCollider2D.")]
        [SerializeField] private Tile.ColliderType colliderType = Tile.ColliderType.None;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            // White + LockColor: the art carries its own palette; nothing may tint it (the old
            // placeholder tiles were tinted white squares - that era ends with real art).
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.flags = TileFlags.LockColor | TileFlags.LockTransform;
            tileData.colliderType = colliderType;

            if (sprites == null || sprites.Count == 0)
            {
                tileData.sprite = null;
                return;
            }

            int width = Mathf.Max(1, gridWidth);
            int height = Mathf.Max(1, gridHeight);
            int column = Mod(position.x, width);
            int row = Mod(position.y, height);
            int index = row * width + column;

            // A short sprite list (authoring mistake) degrades to a wrapped pick instead of null.
            tileData.sprite = sprites[index < sprites.Count ? index : index % sprites.Count];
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
            if (gridWidth < 1) gridWidth = 1;
            if (gridHeight < 1) gridHeight = 1;
        }
    }
}
