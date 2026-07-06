using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the WallFaceTile sprite-selection contract: a wall cell with open ground below
    /// picks a front-face sprite by column, any other wall cell picks from the top pattern,
    /// and an empty face list degrades to the plan-A flat-top look. GetTileData needs a live
    /// ITilemap for the neighbor probe, so tests drive the private PickSprite directly.
    /// </summary>
    public class WallFaceTileTests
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

        private WallFaceTile NewWallTile(int topCount, int faceCount, out List<Sprite> tops, out List<Sprite> faces)
        {
            var tile = ScriptableObject.CreateInstance<WallFaceTile>();
            created.Add(tile);

            tops = new List<Sprite>();
            for (int i = 0; i < topCount; i++)
            {
                tops.Add(NewSprite());
            }
            faces = new List<Sprite>();
            for (int i = 0; i < faceCount; i++)
            {
                faces.Add(NewSprite());
            }

            SetField(tile, "topSprites", tops);
            SetField(tile, "faceSprites", faces);
            SetField(tile, "topGridWidth", 4);
            SetField(tile, "topGridHeight", 4);
            return tile;
        }

        private static Sprite Pick(WallFaceTile tile, int x, int y, bool belowOccupied)
        {
            MethodInfo method = typeof(WallFaceTile).GetMethod("PickSprite", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, "WallFaceTile.PickSprite not found.");
            return (Sprite)method.Invoke(tile, new object[] { new Vector3Int(x, y, 0), belowOccupied });
        }

        [Test]
        public void OpenGroundBelow_PicksFaceByColumn()
        {
            WallFaceTile tile = NewWallTile(16, 4, out _, out List<Sprite> faces);

            Assert.AreEqual(faces[0], Pick(tile, 0, 5, false));
            Assert.AreEqual(faces[2], Pick(tile, 6, 5, false), "Column 6 wraps to face variant 2.");
            Assert.AreEqual(faces[3], Pick(tile, -1, 5, false), "Negative columns wrap with true modulo.");
        }

        [Test]
        public void WallBelow_PicksTopPattern()
        {
            WallFaceTile tile = NewWallTile(16, 4, out List<Sprite> tops, out _);

            Assert.AreEqual(tops[0], Pick(tile, 0, 0, true));
            Assert.AreEqual(tops[9], Pick(tile, 5, 6, true), "Cell (5,6) wraps to column 1, row 2 of the top pattern.");
        }

        [Test]
        public void EmptyFaceList_FallsBackToTopEvenWithOpenGroundBelow()
        {
            WallFaceTile tile = NewWallTile(16, 0, out List<Sprite> tops, out _);

            Assert.AreEqual(tops[0], Pick(tile, 0, 0, false), "Plan-A degradation: no face art means flat tops everywhere.");
        }

        [Test]
        public void NoSpritesAtAll_YieldsNullWithoutThrowing()
        {
            WallFaceTile tile = NewWallTile(0, 0, out _, out _);
            Assert.IsNull(Pick(tile, 3, 4, true));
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
