using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Applies the dungeon-entrance safe-zone art (owner deliveries 2026-08-10, Docs/17) over the
    /// TutorialField blockout in 02_Dungeon01_RuinedOutskirts: a bedrock underlay that fills every
    /// out-of-bounds area with dark rock (no more black void, corridor included), a tiled stone
    /// floor overlay, front-face strips on the north/south border walls and the corridor walls,
    /// wall-top strips on the west/east border columns, two-piece pillar props over the five 2x2
    /// blockout pillars (the regenerated crack-free pillar art standing on the floor tile - the
    /// first pillar drop's ember crack read as a repeated red mark, owner 실측 2026-08-10), and
    /// the ancient magic circle decal under the player arrival point (0,0).
    /// Menu: AshenVeil > Setup > Apply Dungeon Entrance Art.
    /// Re-runnable: an existing EntranceArt root is deleted and rebuilt, so import/scale tweaks
    /// re-apply cleanly. Bakes visuals only - the only tilemap change is swapping the five
    /// pillar footprints to Tile_WallHidden, an invisible twin of the wall tile (same sprite and
    /// collision shape, color alpha 0), so the flat blockout squares cannot peek out through the
    /// prop's transparent notches. The transparency lives in the TILE ASSET, so it survives
    /// scene reloads - unlike the per-cell SetColor override it replaces, which Unity reverted
    /// to the tile's LockColor default on the next load (owner-reported residue 2026-08-10).
    /// Collision is unaffected; re-running Build Tutorial Field re-stamps the opaque wall tile
    /// on the pillars, so re-run this menu after a rebuild.
    /// </summary>
    public static class DungeonEntranceArtBuilder
    {
        private const string FieldRootName = "TutorialField";
        private const string ArtRootName = "EntranceArt";

        private const string FloorPath = "Assets/_Project/Art/Environment/DungeonEntrance_Floor.png";
        private const string WallFrontPath = "Assets/_Project/Art/Environment/DungeonEntrance_WallFront.png";
        private const string CirclePath = "Assets/_Project/Art/Environment/DungeonEntrance_MagicCircle.png";
        private const string WallTopPath = "Assets/_Project/Art/Environment/DungeonEntrance_WallTop.png";
        private const string BedrockPath = "Assets/_Project/Art/Environment/DungeonEntrance_Bedrock.png";
        private const string PillarPath = "Assets/_Project/Art/Environment/DungeonEntrance_Pillar.png";

        // Invisible twin of Tile_Wall for the pillar cells: same square sprite (same collider
        // shape), color alpha 0. Lives next to the other tutorial-field tile assets.
        private const string HiddenWallTilePath = "Assets/_Project/Art/Tilesets/Tile_WallHidden.asset";

        // World size the art maps to. Floor/wall-top: 1254px repeats every 6 units so single
        // stones stay in the 0.2-0.6 unit range beside the 2-unit-tall hero. Wall face: 887px
        // tall = 2 units, matching the hero height and the 2x2 pillar scale (one repeat = 4 units
        // wide). Circle: PPU 256 = the hero sheet contract, so the 1024px decal spans exactly
        // 4 units. Bedrock: near-featureless rock, a 10-unit repeat keeps visible tiling rare
        // across the ~233-unit span. Pillar: the regenerated sprite's opaque body is 928px wide
        // (measured, Docs/17), so PPU 464 maps the visible pillar to exactly the 2-unit
        // footprint width.
        private const float FloorPpu = 209f;
        private const float WallFrontPpu = 443.5f;
        private const float CirclePpu = 256f;
        private const float WallTopPpu = 209f;
        private const float BedrockPpu = 125.4f;
        private const float PillarPpu = 464f;

        // Pillar sprite split (texture 1024x1536, opaque body y 116..1420 from the bottom).
        // The visible base sits 116px above the texture bottom; 116 + 2 units * 464 PPU = 1044px
        // is therefore the exact footprint-top line. Base piece (below) sorts under the player,
        // cap piece (above) sorts over the player - correct 3/4 occlusion from every approach
        // without Y-sorting: the cap only ever overlaps a player standing BEHIND the pillar.
        private const int PillarSplitPx = 1044;
        private const int PillarTexWidth = 1024;
        private const int PillarTexHeight = 1536;
        private const float PillarBaseMarginPx = 116f;
        private const string PillarBaseSprite = "Pillar_Base";
        private const string PillarCapSprite = "Pillar_Cap";

        // TutorialField arena bounds in world units (cells MinX..MaxX / MinY..MaxY, 1 unit per
        // cell): x -20..20, y -12..12. Kept in sync with MapSetupBuilder's cell constants.
        private const float ArenaMinX = MapSetupBuilder.MinX;
        private const float ArenaMaxX = MapSetupBuilder.MaxX + 1;
        private const float ArenaMinY = MapSetupBuilder.MinY;
        private const float ArenaMaxY = MapSetupBuilder.MaxY + 1;
        private const float WallFaceHeight = 2f;

        // Corridor to the dungeon grid: floor rows -1..1 (world y -1..2), wall rows at cells
        // y=-2 / y=2, spanning x 20..28 between the two fields (DungeonGridBuilder constants).
        // The corridor overlay deliberately covers the dungeon PatternTile floor through the
        // passage and 1 unit into the grid's entry doorway (to 29), so the transition reads
        // "entrance stone up to the doorway, dungeon stone from the rooms on" (owner-approved
        // 2026-08-10).
        private const float CorridorMinX = ArenaMaxX;
        private const float CorridorMaxX = 28f;
        private const float CorridorFloorMinY = -1f;
        private const float CorridorFloorMaxY = 2f;

        // Bedrock underlay rect: the union of the tutorial field, corridor and dungeon grid
        // (x -20..173, y -12..85) padded by ~20 units - more than the camera can ever see past
        // a border (orthographic half-extent stays well under 20).
        private static readonly Rect BedrockRect = new Rect(-40f, -32f, 233f, 137f);

        // Sorting: bedrock -11 < ground tilemap -10 < floor overlay -9 < walls tilemap -5 <
        // north/corridor-north faces + wall tops + pillar bases -4 < magic circle -3
        // (waypoint-plate tier) < player 0 < south/corridor-south faces + pillar caps +5
        // (south walls and pillar caps occlude the player - 3/4-view depth illusion).
        private const int BedrockOrder = -11;
        private const int FloorOrder = -9;
        private const int NorthFaceOrder = -4;
        private const int WallTopOrder = -4;
        private const int PillarBaseOrder = -4;
        private const int CircleOrder = -3;
        private const int SouthFaceOrder = 5;
        private const int PillarCapOrder = 5;

        [MenuItem("AshenVeil/Setup/Apply Dungeon Entrance Art")]
        public static void ApplyDungeonEntranceArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Apply Dungeon Entrance Art must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject field = GameObject.Find(FieldRootName);
            if (field == null)
            {
                Debug.LogError($"'{FieldRootName}' not found. Open 02_Dungeon01_RuinedOutskirts and retry.");
                return;
            }

            Sprite floor = EnsureImport(FloorPath, FloorPpu, alphaIsTransparency: false);
            Sprite wallFront = EnsureImport(WallFrontPath, WallFrontPpu, alphaIsTransparency: false);
            Sprite circle = EnsureImport(CirclePath, CirclePpu, alphaIsTransparency: true);
            Sprite wallTop = EnsureImport(WallTopPath, WallTopPpu, alphaIsTransparency: false);
            Sprite bedrock = EnsureImport(BedrockPath, BedrockPpu, alphaIsTransparency: false);
            if (floor == null || wallFront == null || circle == null || wallTop == null || bedrock == null)
            {
                return;
            }
            if (!EnsurePillarImport(out Sprite pillarBase, out Sprite pillarCap))
            {
                return;
            }

            Transform existing = field.transform.Find(ArtRootName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
                Debug.Log("Existing EntranceArt was rebuilt.");
            }

            var root = new GameObject(ArtRootName);
            root.transform.SetParent(field.transform, false);

            float arenaWidth = ArenaMaxX - ArenaMinX;
            float arenaCenterX = (ArenaMinX + ArenaMaxX) * 0.5f;

            // Out-of-bounds fill: dark bedrock under everything, so borders and the corridor
            // read as solid rock instead of the black camera background.
            CreateTiled(root.transform, "Bedrock_Underlay", bedrock, BedrockOrder,
                BedrockRect.center, BedrockRect.size);

            // Tiled stone floor across the whole arena, under the wall tiles.
            CreateTiled(root.transform, "Floor_Overlay", floor, FloorOrder,
                new Vector2(arenaCenterX, (ArenaMinY + ArenaMaxY) * 0.5f),
                new Vector2(arenaWidth, ArenaMaxY - ArenaMinY));

            // North border: the face rises from the collider line (the wall row's inner edge), so
            // the player stops exactly at the visible wall base.
            CreateTiled(root.transform, "Wall_NorthFace", wallFront, NorthFaceOrder,
                new Vector2(arenaCenterX, ArenaMaxY - 1 + WallFaceHeight * 0.5f),
                new Vector2(arenaWidth, WallFaceHeight));

            // South border: the face rises from the arena's outer south edge and overlaps one
            // floor row; sorted above the player so the wall occludes the feet (3/4 depth).
            CreateTiled(root.transform, "Wall_SouthFace", wallFront, SouthFaceOrder,
                new Vector2(arenaCenterX, ArenaMinY + WallFaceHeight * 0.5f),
                new Vector2(arenaWidth, WallFaceHeight));

            // West/east border columns seen from above: wall-top stone between the two face
            // strips (y -10..11; the corners belong to the faces). The east column skips the
            // corridor gap rows (world y -1..2).
            CreateTiled(root.transform, "Wall_WestTop", wallTop, WallTopOrder,
                new Vector2(ArenaMinX + 0.5f, 0.5f), new Vector2(1f, 21f));
            CreateTiled(root.transform, "Wall_EastTop_South", wallTop, WallTopOrder,
                new Vector2(ArenaMaxX - 0.5f, -5.5f), new Vector2(1f, 9f));
            CreateTiled(root.transform, "Wall_EastTop_North", wallTop, WallTopOrder,
                new Vector2(ArenaMaxX - 0.5f, 6.5f), new Vector2(1f, 9f));

            // Corridor to the grid: entrance floor through the passage (and 1 unit into the
            // grid's entry doorway), then the same face treatment as the arena borders.
            CreateTiled(root.transform, "Corridor_Floor", floor, FloorOrder,
                new Vector2((CorridorMinX + CorridorMaxX + 1f) * 0.5f, (CorridorFloorMinY + CorridorFloorMaxY) * 0.5f),
                new Vector2(CorridorMaxX + 1f - CorridorMinX, CorridorFloorMaxY - CorridorFloorMinY));
            CreateTiled(root.transform, "Corridor_NorthFace", wallFront, NorthFaceOrder,
                new Vector2((CorridorMinX + CorridorMaxX) * 0.5f, CorridorFloorMaxY + WallFaceHeight * 0.5f),
                new Vector2(CorridorMaxX - CorridorMinX, WallFaceHeight));
            CreateTiled(root.transform, "Corridor_SouthFace", wallFront, SouthFaceOrder,
                new Vector2((CorridorMinX + CorridorMaxX) * 0.5f, CorridorFloorMinY - 1f + WallFaceHeight * 0.5f),
                new Vector2(CorridorMaxX - CorridorMinX, WallFaceHeight));

            // Arrival decal under the portal-entry player spawn (0,0).
            var circleGo = new GameObject("MagicCircle_Arrival");
            circleGo.transform.SetParent(root.transform, false);
            circleGo.transform.position = Vector3.zero;
            var circleRenderer = circleGo.AddComponent<SpriteRenderer>();
            circleRenderer.sprite = circle;
            circleRenderer.sortingOrder = CircleOrder;

            DressPillars(field, root.transform, pillarBase, pillarCap);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Dungeon entrance art applied: bedrock underlay (void fill, corridor covered), "
                + "floor overlay + corridor floor, north/south + corridor wall faces, west/east "
                + "wall tops, 5 two-piece pillar props (crack-free art on the floor tile, blockout "
                + "cells swapped to the reload-proof invisible wall tile, collision unchanged), "
                + "magic circle at (0,0). Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>Places the two-piece pillar prop on each blockout pillar - the pillar stands
        /// directly on the floor-tile overlay (owner-requested form 2026-08-10) - and swaps the
        /// flat wall tiles underneath to the invisible Tile_WallHidden twin (identical collision,
        /// transparent tile-asset color, survives scene reloads). Any leftover per-cell color
        /// override from the earlier SetColor approach is reset by the SetTile call itself.</summary>
        private static void DressPillars(GameObject field, Transform root, Sprite pillarBase, Sprite pillarCap)
        {
            Transform wallsTransform = field.transform.Find("Walls");
            Tilemap walls = wallsTransform != null ? wallsTransform.GetComponent<Tilemap>() : null;
            if (walls == null)
            {
                Debug.LogWarning("TutorialField/Walls not found; pillar blockout tiles stay visible behind the props.");
            }
            Tile hiddenWallTile = walls != null
                ? MapSetupBuilder.LoadOrCreateTile(HiddenWallTilePath, "Tile_WallHidden", new Color(1f, 1f, 1f, 0f))
                : null;

            float baseCenterOffset = (PillarBaseMarginPx * -1f + PillarSplitPx * 0.5f) / PillarPpu;
            float capCenterOffset = (PillarBaseMarginPx * -1f + (PillarSplitPx + PillarTexHeight) * 0.5f) / PillarPpu;

            foreach (Vector2Int corner in MapSetupBuilder.PillarCorners)
            {
                float centerX = corner.x + 1f;

                var baseGo = new GameObject($"Pillar_{corner.x}_{corner.y}_Base");
                baseGo.transform.SetParent(root, false);
                baseGo.transform.position = new Vector3(centerX, corner.y + baseCenterOffset, 0f);
                var baseRenderer = baseGo.AddComponent<SpriteRenderer>();
                baseRenderer.sprite = pillarBase;
                baseRenderer.sortingOrder = PillarBaseOrder;

                var capGo = new GameObject($"Pillar_{corner.x}_{corner.y}_Cap");
                capGo.transform.SetParent(root, false);
                capGo.transform.position = new Vector3(centerX, corner.y + capCenterOffset, 0f);
                var capRenderer = capGo.AddComponent<SpriteRenderer>();
                capRenderer.sprite = pillarCap;
                capRenderer.sortingOrder = PillarCapOrder;

                if (walls == null || hiddenWallTile == null)
                {
                    continue;
                }
                for (int dx = 0; dx < 2; dx++)
                {
                    for (int dy = 0; dy < 2; dy++)
                    {
                        walls.SetTile(new Vector3Int(corner.x + dx, corner.y + dy, 0), hiddenWallTile);
                    }
                }
            }
        }

        private static void CreateTiled(Transform parent, string name, Sprite sprite, int order,
            Vector2 center, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(center.x, center.y, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = size;
            renderer.sortingOrder = order;
        }

        /// <summary>
        /// Forces the entrance art to its import contract (single FullRect sprite at the given
        /// PPU, no mipmaps). Returns the sprite, or null (with an error) when the PNG is missing.
        /// FullRect is required for SpriteDrawMode.Tiled; a Tight mesh breaks the tiling.
        /// </summary>
        private static Sprite EnsureImport(string path, float pixelsPerUnit, bool alphaIsTransparency)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Entrance art not found or not imported yet: {path}. "
                    + "Copy the PNG there, let Unity import it, then re-run.");
                return null;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool dirty =
                settings.textureType != TextureImporterType.Sprite ||
                settings.spriteMode != (int)SpriteImportMode.Single ||
                settings.spriteMeshType != SpriteMeshType.FullRect ||
                settings.mipmapEnabled ||
                settings.wrapMode != TextureWrapMode.Clamp ||
                settings.filterMode != FilterMode.Bilinear ||
                settings.alphaIsTransparency != alphaIsTransparency ||
                settings.npotScale != TextureImporterNPOTScale.None ||
                !Mathf.Approximately(settings.spritePixelsPerUnit, pixelsPerUnit);
            if (dirty)
            {
                settings.textureType = TextureImporterType.Sprite;
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.mipmapEnabled = false;
                settings.wrapMode = TextureWrapMode.Clamp;
                settings.filterMode = FilterMode.Bilinear;
                settings.alphaIsTransparency = alphaIsTransparency;
                settings.npotScale = TextureImporterNPOTScale.None;
                settings.spritePixelsPerUnit = pixelsPerUnit;
                importer.SetTextureSettings(settings);
            }
            if (importer.maxTextureSize < 2048)
            {
                importer.maxTextureSize = 2048;
                dirty = true;
            }
            // The tileable textures are not 4px-aligned (1254px), so block compression (BC7/DXT)
            // cannot apply to them anyway; keeping them Uncompressed avoids block artifacts in
            // the engraved gold linework. A few sprites (~25 MB VRAM total) for the demo's single
            // entrance area is an accepted cost - see the BC7 pass note in Docs/17.
            if (importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                dirty = true;
            }
            if (dirty)
            {
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>
        /// Forces the pillar texture to a two-sprite import (base below the footprint-top line,
        /// cap above it) with the Unity 6 sprite data provider, reusing existing sprite GUIDs on
        /// re-runs so baked scene references never break. 1024x1536 is 4px-aligned, so the
        /// transparent prop compresses safely to BC7 (CompressedHQ, the project's clean-alpha
        /// convention). Returns false (with an error) when the PNG is missing.
        /// </summary>
        private static bool EnsurePillarImport(out Sprite pillarBase, out Sprite pillarCap)
        {
            pillarBase = null;
            pillarCap = null;
            var importer = AssetImporter.GetAtPath(PillarPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Entrance art not found or not imported yet: {PillarPath}. "
                    + "Copy the PNG there, let Unity import it, then re-run.");
                return false;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PillarPpu;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            var existingIds = new Dictionary<string, GUID>();
            var existingNameIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            if (existingNameIdProvider != null)
            {
                foreach (SpriteNameFileIdPair pair in existingNameIdProvider.GetNameFileIdPairs())
                {
                    existingIds[pair.name] = pair.GetFileGUID();
                }
            }

            var rects = new[]
            {
                MakePillarRect(existingIds, PillarBaseSprite, 0, PillarSplitPx),
                MakePillarRect(existingIds, PillarCapSprite, PillarSplitPx, PillarTexHeight - PillarSplitPx),
            };
            provider.SetSpriteRects(rects);

            var nameIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameIdProvider?.SetNameFileIdPairs(new[]
            {
                new SpriteNameFileIdPair(rects[0].name, rects[0].spriteID),
                new SpriteNameFileIdPair(rects[1].name, rects[1].spriteID),
            });

            provider.Apply();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(PillarPath))
            {
                if (asset is Sprite sprite)
                {
                    if (sprite.name == PillarBaseSprite)
                    {
                        pillarBase = sprite;
                    }
                    else if (sprite.name == PillarCapSprite)
                    {
                        pillarCap = sprite;
                    }
                }
            }
            if (pillarBase == null || pillarCap == null)
            {
                Debug.LogError($"Pillar sprites '{PillarBaseSprite}'/'{PillarCapSprite}' missing after import of {PillarPath}.");
                return false;
            }
            return true;
        }

        private static SpriteRect MakePillarRect(Dictionary<string, GUID> existingIds, string name, int minY, int height)
        {
            return new SpriteRect
            {
                name = name,
                spriteID = existingIds.TryGetValue(name, out GUID reused) ? reused : GUID.Generate(),
                rect = new Rect(0, minY, PillarTexWidth, height),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                border = Vector4.zero,
            };
        }
    }
}
