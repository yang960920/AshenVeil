using UnityEditor;
using UnityEngine;
using AshenVeil.Loot;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Applies the unified loot-drop art (owner delivery 2026-08-10, Docs/17) to ItemDrop.prefab:
    /// every ground drop becomes the same neutral loot pouch, and the item's rarity is signalled
    /// only by a soft tinted glow under it (owner decision: option B - the item itself stays a
    /// mystery until pickup). Edits ONLY the prefab asset - drops are runtime-instantiated, no
    /// scene contains an ItemDrop instance, so no scene needs to be open or saved.
    /// Menu: AshenVeil > Setup > Apply Item Drop Art.
    /// Re-runnable: import settings are re-enforced and the existing RarityGlow child is reused.
    /// </summary>
    public static class ItemDropArtBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/Items/ItemDrop.prefab";
        private const string PouchPath = "Assets/_Project/Art/Items/ItemDrop_Pouch.png";
        private const string GlowPath = "Assets/_Project/Art/Items/ItemDrop_RarityGlow.png";
        private const string GlowChildName = "RarityGlow";

        // The pouch's opaque body is 901px tall (measured, Docs/17); PPU 1440 maps it to 0.626
        // import units, which the prefab's 0.4 root scale turns into a ~0.25-unit drop - one
        // third of the first bake's 0.75 units (owner 실측 feedback 2026-08-10: the 0.75 pouch
        // read as character-sized). The 256px radial glow at PPU 306 becomes ~0.33 units wide
        // after the same scale; the child's 0.6 y-scale flattens it into a ground ellipse.
        private const float PouchPpu = 1440f;
        private const float GlowPpu = 306f;

        // Local space of the 0.4-scaled root: 0.25 local = 0.1 world units below the pouch
        // center, which lands the glow ellipse at the shrunken pouch's base.
        private static readonly Vector3 GlowLocalPosition = new Vector3(0f, -0.25f, 0f);
        private static readonly Vector3 GlowLocalScale = new Vector3(1f, 0.6f, 1f);

        [MenuItem("AshenVeil/Setup/Apply Item Drop Art")]
        public static void ApplyItemDropArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Apply Item Drop Art must run in Edit Mode, not Play Mode.");
                return;
            }

            Sprite pouch = EnsureImport(PouchPath, PouchPpu);
            Sprite glow = EnsureImport(GlowPath, GlowPpu);
            if (pouch == null || glow == null)
            {
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError($"Could not load prefab at {PrefabPath}.");
                return;
            }

            try
            {
                var artRenderer = root.GetComponent<SpriteRenderer>();
                var drop = root.GetComponent<ItemDrop>();
                if (artRenderer == null || drop == null)
                {
                    Debug.LogError("ItemDrop.prefab is missing its SpriteRenderer or ItemDrop component; aborting.");
                    return;
                }

                // The pouch shows at its natural color; the runtime rarity tint moves to the glow.
                artRenderer.sprite = pouch;
                artRenderer.color = Color.white;

                Transform glowTransform = root.transform.Find(GlowChildName);
                if (glowTransform == null)
                {
                    glowTransform = new GameObject(GlowChildName).transform;
                    glowTransform.SetParent(root.transform, false);
                }
                glowTransform.localPosition = GlowLocalPosition;
                glowTransform.localScale = GlowLocalScale;

                var glowRenderer = glowTransform.GetComponent<SpriteRenderer>();
                if (glowRenderer == null)
                {
                    glowRenderer = glowTransform.gameObject.AddComponent<SpriteRenderer>();
                }
                glowRenderer.sprite = glow;
                // White until Initialize assigns an item; just below the pouch so the glow
                // never covers the art.
                glowRenderer.color = Color.white;
                glowRenderer.sortingOrder = artRenderer.sortingOrder - 1;

                var serialized = new SerializedObject(drop);
                serialized.FindProperty("spriteRenderer").objectReferenceValue = artRenderer;
                serialized.FindProperty("rarityGlow").objectReferenceValue = glowRenderer;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                Debug.Log("Item drop art applied to ItemDrop.prefab: unified loot pouch at natural "
                    + "color (~0.25 units tall in world) + RarityGlow child (rarity-tinted ground "
                    + "ellipse, order " + (artRenderer.sortingOrder - 1) + "). Runtime drops pick "
                    + "this up automatically; no scene changes.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>
        /// Forces the drop art to its import contract (single FullRect sprite at the given PPU,
        /// real alpha, no mipmaps, Uncompressed - 1254px is not 4px-aligned and the glow gradient
        /// would band under block compression). Returns the sprite, or null when missing.
        /// </summary>
        private static Sprite EnsureImport(string path, float pixelsPerUnit)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Drop art not found or not imported yet: {path}. "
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
                !settings.alphaIsTransparency ||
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
                settings.alphaIsTransparency = true;
                settings.npotScale = TextureImporterNPOTScale.None;
                settings.spritePixelsPerUnit = pixelsPerUnit;
                importer.SetTextureSettings(settings);
            }
            if (importer.maxTextureSize < 2048)
            {
                importer.maxTextureSize = 2048;
                dirty = true;
            }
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
