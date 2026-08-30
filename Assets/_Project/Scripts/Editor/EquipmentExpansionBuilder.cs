using System;
using UnityEditor;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Idempotently imports the owner-approved 64x64 equipment icons and creates the twelve
    /// ItemData assets that complete the stage-4 24-item catalog. Re-running refreshes the
    /// agreed baseline stats and references without replacing stable item ids or asset paths.
    /// </summary>
    public static class EquipmentExpansionBuilder
    {
        private const string ItemsRoot = "Assets/_Project/ScriptableObjects/Items";
        private const string IconsRoot = "Assets/_Project/Art/UI/Icons/Equipment";

        private sealed class ItemSpec
        {
            public readonly string AssetName;
            public readonly string Slug;
            public readonly string IconFile;
            public readonly ItemRarity Rarity;
            public readonly EquipmentSlot Slot;
            public readonly int SellValue;
            public readonly StatModifier[] Stats;

            public ItemSpec(string assetName, string slug, string iconFile, ItemRarity rarity,
                EquipmentSlot slot, int sellValue, params StatModifier[] stats)
            {
                AssetName = assetName;
                Slug = slug;
                IconFile = iconFile;
                Rarity = rarity;
                Slot = slot;
                SellValue = sellValue;
                Stats = stats ?? Array.Empty<StatModifier>();
            }
        }

        private static readonly ItemSpec[] Specs =
        {
            new ItemSpec("LastCindersVerdict", "last_cinders_verdict",
                "UI_EquipmentIcon_Weapon_LastCindersVerdict_01.png",
                ItemRarity.Relic, EquipmentSlot.Weapon, 40,
                Mod(StatType.AttackPower, 16f), Mod(StatType.AttackSpeed, 18f),
                Mod(StatType.CriticalChance, 6f), Mod(StatType.CriticalDamage, 25f)),

            new ItemSpec("GravetitheBrigandine", "gravetithe_brigandine",
                "UI_EquipmentIcon_Armor_GravetitheBrigandine_01.png",
                ItemRarity.Rare, EquipmentSlot.Armor, 15,
                Mod(StatType.Defense, 7f), Mod(StatType.MaxHP, 18f),
                Mod(StatType.SkillCooldownReduction, 3f)),

            new ItemSpec("FurnaceSaintsCarapace", "furnace_saints_carapace",
                "UI_EquipmentIcon_Armor_FurnaceSaintsCarapace_01.png",
                ItemRarity.Relic, EquipmentSlot.Armor, 40,
                Mod(StatType.Defense, 11f), Mod(StatType.MaxHP, 35f),
                Mod(StatType.LifeSteal, 1f), Mod(StatType.SkillCooldownReduction, 4f)),

            new ItemSpec("SootboundHandwraps", "sootbound_handwraps",
                "UI_EquipmentIcon_Gloves_SootboundHandwraps_01.png",
                ItemRarity.Common, EquipmentSlot.Gloves, 1,
                Mod(StatType.AttackPower, 3f), Mod(StatType.AttackSpeed, 5f)),

            new ItemSpec("GallowsmithGauntlets", "gallowsmith_gauntlets",
                "UI_EquipmentIcon_Gloves_GallowsmithGauntlets_01.png",
                ItemRarity.Rare, EquipmentSlot.Gloves, 15,
                Mod(StatType.AttackPower, 8f), Mod(StatType.AttackSpeed, 10f),
                Mod(StatType.CriticalChance, 4f)),

            new ItemSpec("HandsOfTheDyingForge", "hands_of_the_dying_forge",
                "UI_EquipmentIcon_Gloves_HandsOfTheDyingForge_01.png",
                ItemRarity.Relic, EquipmentSlot.Gloves, 40,
                Mod(StatType.AttackPower, 11f), Mod(StatType.AttackSpeed, 14f),
                Mod(StatType.CriticalChance, 6f), Mod(StatType.LifeSteal, 1f)),

            new ItemSpec("HoundstepGreaves", "houndstep_greaves",
                "UI_EquipmentIcon_Boots_HoundstepGreaves_01.png",
                ItemRarity.Rare, EquipmentSlot.Boots, 15,
                Mod(StatType.MoveSpeed, 0.8f), Mod(StatType.Defense, 4f),
                Mod(StatType.AttackSpeed, 6f)),

            new ItemSpec("MarchOfTheUnburied", "march_of_the_unburied",
                "UI_EquipmentIcon_Boots_MarchOfTheUnburied_01.png",
                ItemRarity.Relic, EquipmentSlot.Boots, 40,
                Mod(StatType.MoveSpeed, 1f), Mod(StatType.Defense, 6f),
                Mod(StatType.MaxHP, 20f), Mod(StatType.SkillCooldownReduction, 5f)),

            new ItemSpec("BlackcordTalisman", "blackcord_talisman",
                "UI_EquipmentIcon_Amulet_BlackcordTalisman_01.png",
                ItemRarity.Common, EquipmentSlot.Amulet, 1,
                Mod(StatType.MaxHP, 8f), Mod(StatType.Defense, 1f)),

            new ItemSpec("EmberglassPendant", "emberglass_pendant",
                "UI_EquipmentIcon_Amulet_EmberglassPendant_01.png",
                ItemRarity.Magic, EquipmentSlot.Amulet, 5,
                Mod(StatType.AttackPower, 4f), Mod(StatType.MaxHP, 12f),
                Mod(StatType.SkillCooldownReduction, 2f)),

            new ItemSpec("GravenailBand", "gravenail_band",
                "UI_EquipmentIcon_Ring_GravenailBand_01.png",
                ItemRarity.Common, EquipmentSlot.Ring, 1,
                Mod(StatType.AttackPower, 2f), Mod(StatType.Defense, 1f)),

            new ItemSpec("WraithglassLoop", "wraithglass_loop",
                "UI_EquipmentIcon_Ring_WraithglassLoop_01.png",
                ItemRarity.Magic, EquipmentSlot.Ring, 5,
                Mod(StatType.CriticalChance, 3f), Mod(StatType.CriticalDamage, 12f),
                Mod(StatType.SkillCooldownReduction, 2f)),
        };

        [MenuItem("AshenVeil/Setup/Build New Equipment 12")]
        public static void BuildNewEquipment()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build New Equipment 12 must run in Edit Mode.");
                return;
            }

            AssetDatabase.Refresh();
            int created = 0;
            foreach (ItemSpec spec in Specs)
            {
                string iconPath = $"{IconsRoot}/{spec.IconFile}";
                Sprite icon = EnsureIconImport(iconPath);
                if (icon == null)
                {
                    Debug.LogError($"New-equipment icon is missing or invalid: {iconPath}");
                    continue;
                }

                string itemPath = $"{ItemsRoot}/Item_{spec.AssetName}.asset";
                ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(itemPath);
                if (item == null)
                {
                    item = ScriptableObject.CreateInstance<ItemData>();
                    AssetDatabase.CreateAsset(item, itemPath);
                    created++;
                }

                ConfigureItem(item, spec, icon);
            }

            AssetDatabase.SaveAssets();
            SaveSetupBuilder.RefreshRegistryOnly();
            LocalizationSetupBuilder.BuildLocalizationTables();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"New equipment built: {Specs.Length} configured, {created} created; " +
                "SaveRegistry and EN/KO localization tables refreshed.");
        }

        private static StatModifier Mod(StatType type, float value)
        {
            return new StatModifier(type, value);
        }

        private static Sprite EnsureIconImport(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                return null;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 64;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void ConfigureItem(ItemData item, ItemSpec spec, Sprite icon)
        {
            var serialized = new SerializedObject(item);
            serialized.FindProperty("itemId").stringValue = $"item.{spec.Slug}";
            serialized.FindProperty("displayNameKey").stringValue = $"item.{spec.Slug}.name";
            serialized.FindProperty("descriptionKey").stringValue = $"item.{spec.Slug}.desc";
            serialized.FindProperty("icon").objectReferenceValue = icon;
            serialized.FindProperty("rarity").enumValueIndex = (int)spec.Rarity;
            serialized.FindProperty("equipmentSlot").enumValueIndex = (int)spec.Slot;

            // Item level gating is not implemented by EquipmentService yet. Keep every item at
            // the truthful, currently enforced baseline instead of displaying a fake restriction.
            serialized.FindProperty("requiredLevel").intValue = 1;
            serialized.FindProperty("sellValue").intValue = spec.SellValue;

            SerializedProperty modifiers = serialized.FindProperty("statModifiers");
            modifiers.arraySize = spec.Stats.Length;
            for (int i = 0; i < spec.Stats.Length; i++)
            {
                SerializedProperty entry = modifiers.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("statType").enumValueIndex = (int)spec.Stats[i].StatType;
                entry.FindPropertyRelative("value").floatValue = spec.Stats[i].Value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(item);
        }
    }
}
