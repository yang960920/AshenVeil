using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click importer + uniform grid slicer for the recomposed character sheets.
    /// Menu: AshenVeil > Sprites > Slice Berserker Idle (4x3).
    ///
    /// Configures the texture for 2D sprite use (Sprite type, Multiple mode, PPU 256,
    /// Bilinear, no mipmaps, alpha-as-transparency, Clamp wrap) and slices it into a
    /// uniform grid using the modern Unity 6 ISpriteEditorDataProvider API. The
    /// recomposed Berserker_Idle.png is a clean 4x3 grid of 384x448 cells (12 frames);
    /// each cell holds one figure centred horizontally and anchored on a common feet
    /// baseline 60px above the cell bottom, hence the custom pivot (0.5, 0.134).
    ///
    /// Sprites are named Berserker_Idle_00..11 in reading order (left-to-right,
    /// top-to-bottom), which is the intended idle animation frame order. Re-running the
    /// menu item simply overwrites the sprite rects, so it is safe to slice again after
    /// re-exporting the sheet.
    /// </summary>
    public static class CharacterSheetSlicer
    {
        private const string IdleSheetPath = "Assets/_Project/Art/Characters/Berserker_Idle.png";

        private const string WalkSheetPath = "Assets/_Project/Art/Characters/Berserker_Walk.png";
        private const string AttackSheetPath = "Assets/_Project/Art/Characters/Berserker_Attack.png";
        private const string DeathSheetPath = "Assets/_Project/Art/Characters/Berserker_Death.png";

        [MenuItem("AshenVeil/Sprites/Slice Berserker Idle (4x3)")]
        public static void SliceBerserkerIdle()
        {
            SliceGrid(
                assetPath: IdleSheetPath,
                columns: 4,
                rows: 3,
                frameCount: 12,
                cellWidth: 384,
                cellHeight: 448,
                pixelsPerUnit: 256,
                pivot: new Vector2(0.5f, 0.134f),
                namePrefix: "Berserker_Idle_");
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Walk (4x4)")]
        public static void SliceBerserkerWalk()
        {
            // Same cell size / PPU / feet pivot as Idle so the character stays the same
            // size and the feet stay at the same world point when the Animator swaps states.
            SliceGrid(
                assetPath: WalkSheetPath,
                columns: 4,
                rows: 4,
                frameCount: 16,
                cellWidth: 384,
                cellHeight: 448,
                pixelsPerUnit: 256,
                pivot: new Vector2(0.5f, 0.134f),
                namePrefix: "Berserker_Walk_");
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Attack (4x3)")]
        public static void SliceBerserkerAttack()
        {
            // 12 frames (recompose already dropped the unused 4th row of the source).
            SliceGrid(
                assetPath: AttackSheetPath,
                columns: 4,
                rows: 3,
                frameCount: 12,
                cellWidth: 384,
                cellHeight: 448,
                pixelsPerUnit: 256,
                pivot: new Vector2(0.5f, 0.134f),
                namePrefix: "Berserker_Attack_");
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Death (4x3)")]
        public static void SliceBerserkerDeath()
        {
            SliceGrid(
                assetPath: DeathSheetPath,
                columns: 4,
                rows: 3,
                frameCount: 12,
                cellWidth: 384,
                cellHeight: 448,
                pixelsPerUnit: 256,
                pivot: new Vector2(0.5f, 0.134f),
                namePrefix: "Berserker_Death_");
        }

        /// <summary>
        /// Applies the standard sprite import settings to the texture at <paramref name="assetPath"/>
        /// and slices it into a <paramref name="columns"/> x <paramref name="rows"/> grid of
        /// <paramref name="cellWidth"/> x <paramref name="cellHeight"/> cells, keeping the first
        /// <paramref name="frameCount"/> cells in reading order (left-to-right, top-to-bottom).
        /// Each sprite uses the given custom <paramref name="pivot"/> (normalised, origin bottom-left).
        /// Reusable for future sheets (walk, attack) by adding another menu item that calls this.
        /// </summary>
        public static void SliceGrid(string assetPath, int columns, int rows, int frameCount,
            int cellWidth, int cellHeight, int pixelsPerUnit, Vector2 pivot, string namePrefix)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("CharacterSheetSlicer must run in Edit Mode, not Play Mode.");
                return;
            }

            if (AssetImporter.GetAtPath(assetPath) is not TextureImporter importer)
            {
                Debug.LogError($"CharacterSheetSlicer: no texture found at '{assetPath}'. Import the PNG first.");
                return;
            }

            // Texture import settings: match the project's 2D sprite conventions.
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            // Uncompressed: block compression (BC7/DXT) bleeds light colour across the alpha edge
            // of a dark character, which reads as a white fringe. One character sheet is cheap.
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            // Build the grid rects with the Unity 6 sprite data provider (the classic
            // TextureImporter.spritesheet array is obsolete on Unity 6).
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            // Use the real texture height so rect Y is correct even if params drift.
            var textureProvider = provider.GetDataProvider<ITextureDataProvider>();
            textureProvider.GetTextureActualWidthAndHeight(out int _, out int textureHeight);

            // Reuse existing sprite GUIDs keyed by name, so re-slicing (e.g. after re-exporting the
            // sheet) keeps the same sub-asset IDs and does not break AnimationClip / prefab references.
            var existingIds = new Dictionary<string, GUID>();
            var existingNameIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            if (existingNameIdProvider != null)
            {
                foreach (SpriteNameFileIdPair pair in existingNameIdProvider.GetNameFileIdPairs())
                {
                    existingIds[pair.name] = pair.GetFileGUID();
                }
            }

            var sprites = new List<SpriteRect>();
            var nameIdPairs = new List<SpriteNameFileIdPair>();
            int made = 0;
            for (int r = 0; r < rows && made < frameCount; r++)
            {
                for (int c = 0; c < columns && made < frameCount; c++)
                {
                    string spriteName = $"{namePrefix}{made:00}";
                    GUID spriteId = existingIds.TryGetValue(spriteName, out GUID reused) ? reused : GUID.Generate();
                    var spriteRect = new SpriteRect
                    {
                        name = spriteName,
                        spriteID = spriteId,
                        // Texture space origin is bottom-left; grid row 0 sits at the top.
                        rect = new Rect(c * cellWidth, textureHeight - (r + 1) * cellHeight, cellWidth, cellHeight),
                        alignment = SpriteAlignment.Custom,
                        pivot = pivot,
                        border = Vector4.zero,
                    };
                    sprites.Add(spriteRect);
                    nameIdPairs.Add(new SpriteNameFileIdPair(spriteRect.name, spriteRect.spriteID));
                    made++;
                }
            }

            provider.SetSpriteRects(sprites.ToArray());

            // Keep stable name -> fileID mapping so animations can reference sprites by name.
            var nameIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameIdProvider?.SetNameFileIdPairs(nameIdPairs);

            provider.Apply();

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            Debug.Log($"CharacterSheetSlicer: sliced '{assetPath}' into {made} sprites " +
                      $"({columns}x{rows} grid, {cellWidth}x{cellHeight}px, PPU {pixelsPerUnit}, pivot {pivot}).");
        }
    }
}
