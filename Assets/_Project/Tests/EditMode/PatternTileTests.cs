using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the PatternTile cell-to-sprite mapping contract: row-major bottom-left ordering,
    /// true-modulo wrapping for negative cells (the dungeon grid spans negative Y), locked white
    /// color so real art is never tinted, and graceful degradation on empty/short sprite lists.
    /// GetTileData never dereferences the ITilemap parameter, so tests pass null.
    /// </summary>
    public class PatternTileTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        private Sprite NewSprite()
        {
            var texture = new Texture2D(4, 4);
            created.Add(texture);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), Vector2.zero);
            created.Add(sprite);
            return sprite;
        }

        private PatternTile NewPatternTile(int spriteCount, int width, int height, out List<Sprite> sprites)
        {
            var tile = ScriptableObject.CreateInstance<PatternTile>();
            created.Add(tile);

            sprites = new List<Sprite>();
            for (int i = 0; i < spriteCount; i++)
            {
                sprites.Add(NewSprite());
            }

            SetField(tile, "sprites", sprites);
            SetField(tile, "gridWidth", width);
            SetField(tile, "gridHeight", height);
            return tile;
        }

        private static TileData GetData(PatternTile tile, int x, int y)
        {
            var data = new TileData();
            tile.GetTileData(new Vector3Int(x, y, 0), null, ref data);
            return data;
        }

        [Test]
        public void GetTileData_MapsRowMajorFromBottomLeft()
        {
            PatternTile tile = NewPatternTile(16, 4, 4, out List<Sprite> sprites);

            Assert.AreEqual(sprites[0], GetData(tile, 0, 0).sprite, "Cell (0,0) must show the bottom-left piece.");
            Assert.AreEqual(sprites[1], GetData(tile, 1, 0).sprite, "Cell (1,0) must walk one column right.");
            Assert.AreEqual(sprites[4], GetData(tile, 0, 1).sprite, "Cell (0,1) must walk one row up.");
            Assert.AreEqual(sprites[9], GetData(tile, 5, 6).sprite, "Cell (5,6) wraps to column 1, row 2.");
        }

        [Test]
        public void GetTileData_WrapsNegativeCoordinates()
        {
            PatternTile tile = NewPatternTile(16, 4, 4, out List<Sprite> sprites);

            // True modulo: (-1) mod 4 = 3 on both axes -> top-right piece of the pattern block.
            Assert.AreEqual(sprites[15], GetData(tile, -1, -1).sprite);
            Assert.AreEqual(sprites[0], GetData(tile, -4, -4).sprite, "A full block step back lands on the same piece.");
        }

        [Test]
        public void GetTileData_LocksWhiteColor()
        {
            PatternTile tile = NewPatternTile(1, 1, 1, out _);

            TileData data = GetData(tile, 0, 0);
            Assert.AreEqual(Color.white, data.color, "Real art must never be tinted.");
            Assert.AreEqual(TileFlags.LockColor | TileFlags.LockTransform, data.flags);
        }

        [Test]
        public void GetTileData_EmptySpriteList_YieldsNullSpriteWithoutThrowing()
        {
            PatternTile tile = NewPatternTile(0, 4, 4, out _);
            Assert.IsNull(GetData(tile, 2, 3).sprite);
        }

        [Test]
        public void GetTileData_ShortSpriteList_WrapsInsteadOfThrowing()
        {
            PatternTile tile = NewPatternTile(3, 4, 4, out List<Sprite> sprites);

            // Cell (1,2) -> index 9; 9 mod 3 = 0.
            Assert.AreEqual(sprites[0], GetData(tile, 1, 2).sprite);
        }

        // ---- reflection helper (serialized fields are intentionally private) ----

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }
    }
}
