using UnityEditor;
using UnityEditor.SceneManagement;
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
    /// wall-top strips on the west/east border columns and the five 2x2 pillar footprints (owner
    /// 실측 feedback 2026-08-10: the dedicated pillar prop's ember crack read as a repeated red
    /// mark, so pillars wear the same wall-top stone as the walls; DungeonEntrance_Pillar.png
    /// stays in the project unused), and the ancient magic circle decal under the player arrival
    /// point (0,0).
    /// Menu: AshenVeil > Setup > Apply Dungeon Entrance Art.
    /// Re-runnable: an existing EntranceArt root is deleted and rebuilt, so import/scale tweaks
    /// re-apply cleanly. Bakes visuals only - colliders and tilemap cells are untouched (the
    /// opaque wall-top patches cover the flat blockout squares, so the earlier per-cell color
    /// hiding is no longer needed and any previously tinted pillar cells are restored to default).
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

        // World size the art maps to. Floor/wall-top: 1254px repeats every 6 units so single
        // stones stay in the 0.2-0.6 unit range beside the 2-unit-tall hero. Wall face: 887px
        // tall = 2 units, matching the hero height and the 2x2 pillar scale (one repeat = 4 units
        // wide). Circle: PPU 256 = the hero sheet contract, so the 1024px decal spans exactly
        // 4 units. Bedrock: near-featureless rock, a 10-unit repeat keeps visible tiling rare
        // across the ~233-unit span.
        private const float FloorPpu = 209f;
        private const float WallFrontPpu = 443.5f;
        private const float CirclePpu = 256f;
        private const float WallTopPpu = 209f;
        private const float BedrockPpu = 125.4f;

        // TutorialField arena bounds in world units (cells MinX..MaxX / MinY..MaxY, 1 unit per
        // cell): x -20..20, y -12..12. Kept in sync with MapSetupBuilder's cell constants.
        private const float ArenaMinX = MapSetupBuilder.MinX;
        private const float ArenaMaxX = MapSetupBuilder.MaxX + 1;
        private const float ArenaMinY = MapSetupBuilder.MinY;
        private const float ArenaMaxY = MapSetupBuilder.MaxY + 1;
        private const float WallFaceHeight = 2f;

        // Corridor to the dungeon grid: floor rows -1..1 (world y -1..2), wall rows at cells
        // y=-2 / y=2, spanning x 20..28 between the two fields (DungeonGridBuilder constants).
        // The floor strip runs 1 unit further east (to 29) so the grid's entry opening doorway
        // shows entrance floor instead of the flat grid tile.
        private const float CorridorMinX = ArenaMaxX;
        private const float CorridorMaxX = 28f;
        private const float CorridorFloorMinY = -1f;
        private const float CorridorFloorMaxY = 2f;

        // Bedrock underlay rect: the union of the tutorial field, corridor and dungeon grid
        // (x -20..173, y -12..85) padded by ~20 units - more than the camera can ever see past
        // a border (orthographic half-extent stays well under 20).
        private static readonly Rect BedrockRect = new Rect(-40f, -32f, 233f, 137f);

        // Sorting: bedrock -11 < ground tilemap -10 < floor overlay -9 < walls tilemap -5 <
        // north/corridor-north faces + wall tops (borders and pillars) -4 < magic circle -3
        // (waypoint-plate tier) < player 0 < south/corridor-south faces +5 (south walls occlude
        // the player - 3/4-view depth illusion).
        private const int BedrockOrder = -11;
        private const int FloorOrder = -9;
        private const int NorthFaceOrder = -4;
        private const int WallTopOrder = -4;
        private const int CircleOrder = -3;
        private const int SouthFaceOrder = 5;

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

            DressPillars(field, root.transform, wallTop);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Dungeon entrance art applied: bedrock underlay (void fill, corridor covered), "
                + "floor overlay + corridor floor, north/south + corridor wall faces, west/east "
                + "wall tops, 5 pillar wall-top patches (same stone as the walls, blockout cell "
                + "colors restored to default, collision unchanged), magic circle at (0,0). "
                + "Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>Covers each 2x2 blockout pillar with the same wall-top stone as the border
        /// walls (owner 실측 feedback 2026-08-10: the dedicated pillar prop's ember crack read as
        /// a repeated red mark). The opaque patch hides the flat wall tiles by itself, so any
        /// per-cell color tint left by the earlier prop approach is restored to the default.</summary>
        private static void DressPillars(GameObject field, Transform root, Sprite wallTop)
        {
            Transform wallsTransform = field.transform.Find("Walls");
            Tilemap walls = wallsTransform != null ? wallsTransform.GetComponent<Tilemap>() : null;

            foreach (Vector2Int corner in MapSetupBuilder.PillarCorners)
            {
                CreateTiled(root, $"Pillar_{corner.x}_{corner.y}_Top", wallTop, WallTopOrder,
                    new Vector2(corner.x + 1f, corner.y + 1f), new Vector2(2f, 2f));

                if (walls == null)
                {
                    continue;
                }
                for (int dx = 0; dx < 2; dx++)
                {
                    for (int dy = 0; dy < 2; dy++)
                    {
                        var cell = new Vector3Int(corner.x + dx, corner.y + dy, 0);
                        walls.SetTileFlags(cell, TileFlags.None);
                        walls.SetColor(cell, Color.white);
                        walls.SetTileFlags(cell, TileFlags.LockColor);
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
    }
}
