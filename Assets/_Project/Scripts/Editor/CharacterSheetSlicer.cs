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

        private const string Walk8Folder = "Assets/_Project/Art/Characters/Walk8";
        private const string Idle8Folder = "Assets/_Project/Art/Characters/Idle8";
        private const string Attack8Folder = "Assets/_Project/Art/Characters/Attack8";
        private const string Death8Folder = "Assets/_Project/Art/Characters/Death8";
        private const string Q8Folder = "Assets/_Project/Art/Characters/Q8";
        private const string Buff8Folder = "Assets/_Project/Art/Characters/Buff8";
        public const string RSkill360Low8Folder = "Assets/_Project/Art/Characters/RSkill360Low8";

        /// <summary>
        /// 8-direction walk sheet suffixes, index-aligned with
        /// BerserkerAnimationBuilder.Walk8Positions so sheet names, clip names and blend
        /// positions stay in sync. NOTE: this is the project's canonical compass order, NOT
        /// the delivery order — the 2026-07-11 24- and 32-frame deliveries rotate the other
        /// way (dir00..dir07 = SE, E, NE, N, NW, W, SW, S; verified frame by frame), and the
        /// mapping is applied when the delivered frames are composed into the named sheets.
        /// </summary>
        public static readonly string[] Walk8Suffixes = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        /// <summary>
        /// R-skill delivery folders and dXX indices, remapped into the project's canonical
        /// compass order above. The package metadata order is dir00=SE, dir01=E, dir02=NE,
        /// dir03=N, dir04=NW, dir05=W, dir06=SW, dir07=S and must never be inferred from the
        /// clockwise project suffix order.
        /// </summary>
        public static readonly string[] RSkill360Low8DirectionFolders =
        {
            "direction_00_000deg", // SE
            "direction_07_315deg", // S
            "direction_06_270deg", // SW
            "direction_05_225deg", // W
            "direction_04_180deg", // NW
            "direction_03_135deg", // N
            "direction_02_090deg", // NE
            "direction_01_045deg", // E
        };

        public static readonly int[] RSkill360Low8DirectionIndices = { 0, 7, 6, 5, 4, 3, 2, 1 };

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

        [MenuItem("AshenVeil/Sprites/Slice Berserker Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceBerserkerWalk8()
        {
            // 8 direction sheets composed from the 2026-07-11 32-frame re-render
            // (Unity_Walk_8Dir_32Frames): 4096x2048 each, a clean 8x4 grid of 512x512
            // cells, 32 frames per direction. The camera was pulled in per the section 6.1
            // re-render spec (median body height ~325px), so the shared PPU 256 keeps the
            // character the same world size as Idle/Attack/Death when states swap.
            // Feet pivot 0.224609375 = the delivery's stated ground line (115px above the
            // cell bottom, row 397 of 512); the baseline wobbles per frame with the stride,
            // so fine-tune after a Play Mode look if the switch to Idle visibly pops.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Walk8Folder}/Berserker_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.224609375f),
                    namePrefix: $"Berserker_Walk8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceBerserkerIdle8()
        {
            // Same grid and framing as the 32-frame walk sheets: the idle re-render shares
            // the walk delivery's camera and ground line (metadata says
            // matches_walk_32frame_delivery), so PPU 256 and the feet pivot carry over.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Idle8Folder}/Berserker_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.224609375f),
                    namePrefix: $"Berserker_Idle8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Attack 8-Dir (8 sheets, 8x4, 768px)")]
        public static void SliceBerserkerAttack8()
        {
            // Attack cells are 768px (NOT 512): the horizontal axe sweep spans ~725px at the
            // SAME pixel density as the 512px walk/idle cells — the canvas is padded, the
            // character is not scaled, so PPU 256 keeps the body the same world size. The
            // ground line stays 115px above the cell bottom like walk/idle, hence the pivot
            // 115/768 = 0.1497... 6144-wide sheets need max texture size 8192.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Attack8Folder}/Berserker_Attack8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 768,
                    cellHeight: 768,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.14973958f),
                    namePrefix: $"Berserker_Attack8_{suffix}_",
                    maxTextureSize: 8192,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Death 8-Dir (8 sheets, 8x4, 768px)")]
        public static void SliceBerserkerDeath8()
        {
            // Death cells are 768px like the attack, but with a HIGHER ground pivot: the
            // fallen body and axe project below the ground line on screen, so the delivery
            // places the baseline 290px above the cell bottom (290/768 = 0.3776...). Same
            // pixel density and PPU 256 as walk/idle/attack, so the world position of the
            // character does not shift when the death starts.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Death8Folder}/Berserker_Death8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 768,
                    cellHeight: 768,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.37760416f),
                    namePrefix: $"Berserker_Death8_{suffix}_",
                    maxTextureSize: 8192,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker QSkill 8-Dir (8 sheets, 8x6, 1024px)")]
        public static void SliceBerserkerQ8()
        {
            // Q leap cells are 1024px: the run-jump-attack needs jump height plus the axe-slam
            // reach at the SAME pixel density as the other sets (canvas padding, not scaling).
            // Ground line 219px above the cell bottom -> pivot 219/1024 = 0.2138671875; PPU 256
            // keeps the world size and feet point consistent with walk/idle/attack/death.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Q8Folder}/Berserker_Q8_{suffix}.png",
                    columns: 8,
                    rows: 6,
                    frameCount: 48,
                    cellWidth: 1024,
                    cellHeight: 1024,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.2138672f),
                    namePrefix: $"Berserker_Q8_{suffix}_",
                    maxTextureSize: 8192,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Berserker Buff 8-Dir (8 sheets, 8x4, 768px)")]
        public static void SliceBerserkerBuff8()
        {
            // Battlecry (E-slot SelfBuff cast) cells are 768px like the attack; the delivery's
            // ground line sits 203px above the cell bottom -> pivot 203/768 = 0.26432292.
            // Same pixel density and PPU 256, so the world feet point matches the other sets.
            foreach (string suffix in Walk8Suffixes)
            {
                SliceGrid(
                    assetPath: $"{Buff8Folder}/Berserker_Buff8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 768,
                    cellHeight: 768,
                    pixelsPerUnit: 256,
                    pivot: new Vector2(0.5f, 0.26432292f),
                    namePrefix: $"Berserker_Buff8_{suffix}_",
                    maxTextureSize: 8192,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Import Berserker RSkill 360 Low 8-Dir (256 individual, 768px)")]
        public static void ImportBerserkerRSkill360Low8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("CharacterSheetSlicer must run in Edit Mode, not Play Mode.");
                return;
            }

            const int frameCount = 32;
            const int pixelsPerUnit = 256;
            var pivot = new Vector2(0.5f, 172f / 768f);
            int imported = 0;

            for (int direction = 0; direction < RSkill360Low8DirectionFolders.Length; direction++)
            {
                string folder = RSkill360Low8DirectionFolders[direction];
                int deliveryIndex = RSkill360Low8DirectionIndices[direction];
                for (int frame = 0; frame < frameCount; frame++)
                {
                    string assetPath = $"{RSkill360Low8Folder}/{folder}/" +
                        $"rskill_360low_d{deliveryIndex:00}_f{frame:00}.png";
                    if (AssetImporter.GetAtPath(assetPath) is not TextureImporter importer)
                    {
                        Debug.LogError($"CharacterSheetSlicer: missing R-skill frame '{assetPath}'.");
                        return;
                    }

                    // Keep the delivered 768x768 PNG as one full-rect Sprite. NPOT scaling must
                    // stay disabled or Unity could resize 768px to a power-of-two texture.
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = pixelsPerUnit;
                    importer.npotScale = TextureImporterNPOTScale.None;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.maxTextureSize = 1024;
                    importer.textureCompression = TextureImporterCompression.CompressedHQ;

                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.spriteAlignment = (int)SpriteAlignment.Custom;
                    settings.spritePivot = pivot;
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    importer.SetTextureSettings(settings);

                    importer.SaveAndReimport();
                    imported++;
                }
            }

            Debug.Log($"CharacterSheetSlicer: imported {imported} Berserker R-skill sprites " +
                $"(8x32 individual 768px PNGs, PPU {pixelsPerUnit}, pivot {pivot}, BC7/CompressedHQ).");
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
            int cellWidth, int cellHeight, int pixelsPerUnit, Vector2 pivot, string namePrefix,
            int maxTextureSize = 2048,
            TextureImporterCompression compression = TextureImporterCompression.Uncompressed)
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
            importer.maxTextureSize = maxTextureSize;
            // Compression is per caller: the legacy GPT sheets keep Uncompressed (their matte
            // residue makes block compression bleed a white fringe), while the Blender-rendered
            // 8-dir sets use CompressedHQ (BC7, 4:1) - clean straight alpha compresses safely,
            // and uncompressed they cost ~3.35GB across the five sets (2026-07-11 BC7 pass).
            importer.textureCompression = compression;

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
