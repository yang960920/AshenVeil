using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Save;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Stage-4 approval point E: all 24 equipment items are production-wired.</summary>
    public class EquipmentExpansionTests
    {
        private const string ItemsRoot = "Assets/_Project/ScriptableObjects/Items";

        private static readonly Dictionary<string, (EquipmentSlot slot, ItemRarity rarity)> ExpectedNew =
            new Dictionary<string, (EquipmentSlot, ItemRarity)>
            {
                { "item.last_cinders_verdict", (EquipmentSlot.Weapon, ItemRarity.Relic) },
                { "item.gravetithe_brigandine", (EquipmentSlot.Armor, ItemRarity.Rare) },
                { "item.furnace_saints_carapace", (EquipmentSlot.Armor, ItemRarity.Relic) },
                { "item.sootbound_handwraps", (EquipmentSlot.Gloves, ItemRarity.Common) },
                { "item.gallowsmith_gauntlets", (EquipmentSlot.Gloves, ItemRarity.Rare) },
                { "item.hands_of_the_dying_forge", (EquipmentSlot.Gloves, ItemRarity.Relic) },
                { "item.houndstep_greaves", (EquipmentSlot.Boots, ItemRarity.Rare) },
                { "item.march_of_the_unburied", (EquipmentSlot.Boots, ItemRarity.Relic) },
                { "item.blackcord_talisman", (EquipmentSlot.Amulet, ItemRarity.Common) },
                { "item.emberglass_pendant", (EquipmentSlot.Amulet, ItemRarity.Magic) },
                { "item.gravenail_band", (EquipmentSlot.Ring, ItemRarity.Common) },
                { "item.wraithglass_loop", (EquipmentSlot.Ring, ItemRarity.Magic) },
            };

        [Test]
        public void Catalog_HasTwentyFourUniqueCompleteItems()
        {
            ItemData[] items = LoadAllItems().Where(item => item.ItemSet == null).ToArray();
            Assert.AreEqual(24, items.Length);
            Assert.AreEqual(24, items.Select(item => item.ItemId).Distinct().Count());
            Assert.AreEqual(24, items.Select(item => item.DisplayNameKey).Distinct().Count());

            foreach (ItemData item in items)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(item.ItemId), item.name);
                Assert.AreEqual(item.ItemId + ".name", item.DisplayNameKey, item.name);
                Assert.AreEqual(item.ItemId + ".desc", item.DescriptionKey, item.name);
                Assert.NotNull(item.Icon, item.name);
                Assert.NotNull(item.Icon.texture, item.name);
                Assert.AreEqual(64, item.Icon.texture.width, item.name);
                Assert.AreEqual(64, item.Icon.texture.height, item.name);
                Assert.Greater(item.StatModifiers.Count, 0, item.name);
                Assert.AreEqual(1, item.RequiredLevel,
                    item.name + " must not advertise an unenforced level gate.");
            }
        }

        [Test]
        public void NewItems_FillTheApprovedSlotAndRarityMatrix()
        {
            SaveRegistry registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(
                "Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            Assert.NotNull(registry);

            foreach (KeyValuePair<string, (EquipmentSlot slot, ItemRarity rarity)> pair in ExpectedNew)
            {
                ItemData item = registry.FindItem(pair.Key);
                Assert.NotNull(item, pair.Key);
                Assert.AreEqual(pair.Value.slot, item.EquipmentSlot, pair.Key);
                Assert.AreEqual(pair.Value.rarity, item.Rarity, pair.Key);
            }
        }

        [Test]
        public void NewIcons_UseTheLockedInventoryImportContract()
        {
            foreach (string id in ExpectedNew.Keys)
            {
                ItemData item = LoadAllItems().Single(candidate => candidate.ItemId == id);
                string path = AssetDatabase.GetAssetPath(item.Icon.texture);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.NotNull(importer, id);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, id);
                Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode, id);
                Assert.IsFalse(importer.mipmapEnabled, id);
                Assert.IsTrue(importer.alphaIsTransparency, id);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, id);
                Assert.LessOrEqual(importer.maxTextureSize, 64, id);
            }
        }

        private static ItemData[] LoadAllItems()
        {
            return AssetDatabase.FindAssets("t:ItemData", new[] { ItemsRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<ItemData>)
                .Where(item => item != null)
                .ToArray();
        }
    }
}
