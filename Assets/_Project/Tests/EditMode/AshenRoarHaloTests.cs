#if UNITY_EDITOR
using System.IO;
using System.Linq;
using AshenVeil.Items;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AshenVeil.Tests
{
    public sealed class AshenRoarHaloTests
    {
        private const string Sheet = "Assets/_Project/Art/VFX/AshenRoar/VFX_AshenRoar_Halo_Loop32_8x4_256.png";

        [Test]
        public void ImportedFrames_HaveSharedRegistration_AndTwoSecondRowMajorLoop()
        {
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            Assert.That(set.Members.Count, Is.EqualTo(6));
            Assert.That(set.FullSetHaloFrames.Count, Is.EqualTo(32));
            Assert.That(set.FullSetHaloFrameRate, Is.EqualTo(16));
            Assert.That(set.FullSetHaloFrames.Distinct().Count(), Is.EqualTo(32));
            var importer = (TextureImporter)AssetImporter.GetAtPath(Sheet);
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            Assert.That(new Vector2Int(width, height), Is.EqualTo(new Vector2Int(2048, 1024)));
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Multiple));
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
            Assert.That(importer.isReadable || importer.mipmapEnabled, Is.False);
            Assert.That(importer.alphaIsTransparency, Is.True);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            Assert.That(settings.spriteMeshType, Is.EqualTo(SpriteMeshType.FullRect));
            Assert.That(settings.spriteGenerateFallbackPhysicsShape, Is.False);
            for (int i = 0; i < 32; i++)
            {
                var sprite = set.FullSetHaloFrames[i];
                Assert.That(sprite, Is.Not.Null);
                Assert.That(sprite.name, Is.EqualTo("AshenRoar_Halo_" + i.ToString("00")));
                Assert.That(sprite.rect, Is.EqualTo(new Rect(i % 8 * 256, (3 - i / 8) * 256, 256, 256)));
                Assert.That(sprite.pivot, Is.EqualTo(new Vector2(128, 48)));
                Assert.That(sprite.pixelsPerUnit, Is.EqualTo(128));
            }
        }

        [Test]
        public void DeliveredPixels_HaveTransparentMarginsAndOpenCenter_NoBlankFrames()
        {
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.That(image.LoadImage(File.ReadAllBytes(Sheet)), Is.True);
                var pixels = image.GetPixels32();
                for (int i = 0; i < 32; i++)
                {
                    int x0 = i % 8 * 256, y0 = (3 - i / 8) * 256, visible = 0;
                    for (int y = 0; y < 256; y++)
                    for (int x = 0; x < 256; x++)
                    {
                        byte alpha = pixels[(y0 + y) * 2048 + x0 + x].a;
                        if (x < 16 || x >= 240 || y < 16 || y >= 240)
                            Assert.That(alpha, Is.Zero, "Frame " + i + " margin");
                        if (alpha > 32) visible++;
                    }
                    Assert.That(visible, Is.GreaterThan(5000));
                    Assert.That(pixels[(y0 + 128) * 2048 + x0 + 128].a, Is.Zero);
                }
            }
            finally { Object.DestroyImmediate(image); }
        }
    }
}
#endif
