using System;
using System.IO;
using System.Linq;
using AshenVeil.Items;
using UnityEditor;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    public static class AshenRoarHaloBuilder
    {
        public const string SheetPath = "Assets/_Project/Art/VFX/AshenRoar/VFX_AshenRoar_Halo_Loop32_8x4_256.png";

        /// <summary>Deterministic grid padding of the owner-approved delivery; no redraw or per-frame rescale.</summary>
        public static void ImportApprovedSheet(string sourcePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Import the halo in Edit Mode.");
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            var output = new Texture2D(2048, 1024, TextureFormat.RGBA32, false);
            try
            {
                if (!source.LoadImage(File.ReadAllBytes(sourcePath)) || source.width != 1774 || source.height != 887)
                    throw new InvalidOperationException("Expected the approved 1774x887 RGBA halo delivery.");
                var input = source.GetPixels32();
                var pixels = new Color32[2048 * 1024];
                for (int row = 0; row < 4; row++)
                for (int col = 0; col < 8; col++)
                {
                    int x0 = Mathf.RoundToInt(col * source.width / 8f);
                    int x1 = Mathf.RoundToInt((col + 1) * source.width / 8f);
                    int y0 = Mathf.RoundToInt(row * source.height / 4f);
                    int y1 = Mathf.RoundToInt((row + 1) * source.height / 4f);
                    // Round only grid boundaries. Keep a common top-left registration at (17,17).
                    for (int y = 0; y < y1 - y0; y++)
                    for (int x = 0; x < x1 - x0; x++)
                    {
                        Color32 pixel = input[(source.height - 1 - y0 - y) * source.width + x0 + x];
                        if (pixel.a <= 8) continue; // remove the delivery's near-transparent edge residue
                        pixels[(1023 - (row * 256 + 17 + y)) * 2048 + col * 256 + 17 + x] = pixel;
                    }
                }
                output.SetPixels32(pixels);
                output.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(SheetPath));
                File.WriteAllBytes(SheetPath, output.EncodeToPNG());
            }
            finally { UnityEngine.Object.DestroyImmediate(source); UnityEngine.Object.DestroyImmediate(output); }
            AssetDatabase.ImportAsset(SheetPath, ImportAssetOptions.ForceSynchronousImport);
            Build();
        }

        [MenuItem("AshenVeil/Sprites/Build Ashen Roar Halo")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build the halo in Edit Mode.");
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            if (set == null || set.Members.Count != 6) throw new InvalidOperationException("Ashen Roar set missing.");
            var importer = AssetImporter.GetAtPath(SheetPath) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Prepared halo sheet missing.");
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            if (width != 2048 || height != 1024) throw new InvalidOperationException("Prepare the sheet as 2048x1024 first.");
            CharacterSheetSlicer.SliceGrid(SheetPath, 8, 4, 32, 256, 256, 128,
                new Vector2(.5f, .1875f), "AshenRoar_Halo_", 2048, TextureImporterCompression.Uncompressed);
            importer = (TextureImporter)AssetImporter.GetAtPath(SheetPath);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);
            importer.isReadable = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
            var frames = AssetDatabase.LoadAllAssetsAtPath(SheetPath).OfType<Sprite>()
                .OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
            if (frames.Length != 32) throw new InvalidOperationException("Halo must contain 32 frames.");
            var so = new SerializedObject(set);
            var field = so.FindProperty("fullSetHaloFrames");
            field.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++) field.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            so.FindProperty("fullSetHaloFrameRate").floatValue = 16;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(set);
            Debug.Log("Ashen Roar halo ready: 32 x 256px, 16fps / 2s, fixed foot pivot; equipment and stats unchanged.");
        }
    }
}
