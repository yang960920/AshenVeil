using System;
using System.Linq;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.UI;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace AshenVeil.Editor
{
    public static class AshenRoarSetupBuilder
    {
        private static readonly string[] ArtSlugs = { "blade", "armor", "gauntlets", "boots", "amulet", "ring" };
        private static readonly string[] ArtNames = {
            "Weapon_AshenRoarBlade", "Armor_AshenRoarArmor", "Gloves_AshenRoarGauntlets",
            "Boots_AshenRoarBoots", "Amulet_AshenRoarAmulet", "Ring_AshenRoarRing"
        };

        [MenuItem("AshenVeil/Setup/Apply Ashen Roar Icons")]
        public static void ApplyApprovedIcons()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            const string iconRoot = "Assets/_Project/Art/UI/Icons/Equipment/";
            const string itemRoot = "Assets/_Project/ScriptableObjects/Items/Item_AshenRoar_";
            // Validate the entire delivery before changing any existing item reference.
            for (int i = 0; i < ArtSlugs.Length; i++)
            {
                string path = iconRoot + "UI_EquipmentIcon_" + ArtNames[i] + "_01.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null || AssetDatabase.LoadAssetAtPath<ItemData>(itemRoot + ArtSlugs[i] + ".asset") == null)
                    throw new InvalidOperationException("Missing Ashen Roar icon or item: " + path);
                importer.GetSourceTextureWidthAndHeight(out int width, out int height);
                if (width != 64 || height != 64)
                    throw new InvalidOperationException("Ashen Roar icons must be actual 64x64 files: " + path);
            }
            for (int i = 0; i < ArtSlugs.Length; i++)
            {
                string path = iconRoot + "UI_EquipmentIcon_" + ArtNames[i] + "_01.png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.mipmapEnabled = false;
                importer.isReadable = false;
                importer.alphaIsTransparency = true;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.maxTextureSize = 64;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteGenerateFallbackPhysicsShape = false;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null) throw new InvalidOperationException("Sprite import failed: " + path);
                var item = AssetDatabase.LoadAssetAtPath<ItemData>(itemRoot + ArtSlugs[i] + ".asset");
                var so = new SerializedObject(item);
                so.FindProperty("icon").objectReferenceValue = sprite;
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(item);
            }
            var collection = LocalizationEditorSettings.GetStringTableCollection("Item_Text");
            var korean = collection?.GetTable(new LocaleIdentifier("ko")) as StringTable;
            var name = korean?.GetEntry("item.ashen_roar_amulet.name");
            if (name != null && name.Value == "잿빛 포효의 목걸이")
            {
                name.Value = "잿빛 포효의 부적";
                EditorUtility.SetDirty(korean);
                AssetDatabase.SaveAssetIfDirty(korean);
            }
            Debug.Log("Ashen Roar: six owner-approved icons applied; Korean amulet name aligned with the talisman art.");
        }

        [MenuItem("AshenVeil/Setup/Build Ashen Roar Set")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) return;
            const string root = "Assets/_Project/ScriptableObjects/Items/";
            const string setPath = "Assets/_Project/Resources/Set_AshenRoar.asset";
            var set = AssetDatabase.LoadAssetAtPath<ItemSetData>(setPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<ItemSetData>();
                AssetDatabase.CreateAsset(set, setPath);
                var so = new SerializedObject(set);
                so.FindProperty("setId").stringValue = "set.ashen_roar";
                so.FindProperty("nameKey").stringValue = "ui.set.ashen_roar.name";
                so.FindProperty("shoutSkill").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AshenVeil.Skills.SkillData>(
                    "Assets/_Project/ScriptableObjects/Skills/Skill_BloodRoar.asset");
                var thresholds = so.FindProperty("thresholds");
                thresholds.arraySize = 3;
                string[] labels = { "two", "four", "six" };
                for (int i = 0; i < 3; i++)
                {
                    var t = thresholds.GetArrayElementAtIndex(i);
                    t.FindPropertyRelative("pieces").intValue = (i + 1) * 2;
                    t.FindPropertyRelative("descriptionKey").stringValue = "ui.set.ashen_roar." + labels[i];
                    t.FindPropertyRelative("experiencePercent").floatValue = i == 0 ? 5 : 0;
                    t.FindPropertyRelative("shoutPowerPercent").floatValue = i == 1 ? 25 : 0;
                    t.FindPropertyRelative("shoutDurationPercent").floatValue = i == 2 ? 50 : 0;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            string[] slugs = { "blade", "armor", "gauntlets", "boots", "amulet", "ring" };
            string[] originals = { "PyrewardenEdge", "GravetitheBrigandine", "GallowsmithGauntlets", "HoundstepGreaves", "HollowboneAmulet", "CharredSealRing" };
            var members = new ItemData[6];
            for (int i = 0; i < 6; i++)
            {
                string path = root + "Item_AshenRoar_" + slugs[i] + ".asset";
                var item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
                if (item == null)
                {
                    var source = AssetDatabase.LoadAssetAtPath<ItemData>(root + "Item_" + originals[i] + ".asset");
                    if (source == null) throw new InvalidOperationException("Missing base equipment: " + originals[i]);
                    item = UnityEngine.Object.Instantiate(source);
                    item.name = "Item_AshenRoar_" + slugs[i];
                    AssetDatabase.CreateAsset(item, path);
                    var so = new SerializedObject(item);
                    string id = "item.ashen_roar_" + slugs[i];
                    so.FindProperty("itemId").stringValue = id;
                    so.FindProperty("displayNameKey").stringValue = id + ".name";
                    so.FindProperty("descriptionKey").stringValue = id + ".desc";
                    so.FindProperty("itemSet").objectReferenceValue = set;
                    // Preserve the existing per-slot base values. The approved art is bound
                    // separately so later setup runs never reset a supplied icon.
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                members[i] = item;
            }
            var setSo = new SerializedObject(set);
            var memberRefs = setSo.FindProperty("members");
            memberRefs.arraySize = 6;
            for (int i = 0; i < 6; i++) memberRefs.GetArrayElementAtIndex(i).objectReferenceValue = members[i];
            setSo.ApplyModifiedPropertiesWithoutUndo();
            var registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>("Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            var registrySo = new SerializedObject(registry);
            var pool = registrySo.FindProperty("items");
            foreach (var item in members)
            {
                if (registry.Items.Contains(item)) continue;
                pool.InsertArrayElementAtIndex(pool.arraySize);
                pool.GetArrayElementAtIndex(pool.arraySize - 1).objectReferenceValue = item;
            }
            registrySo.ApplyModifiedPropertiesWithoutUndo();

            var catalog = Resources.Load<AshenImprintCatalog>("AshenImprints");
            var catalogSo = new SerializedObject(catalog);
            var defs = catalogSo.FindProperty("definitions");
            for (int i = 0; i < defs.arraySize; i++)
            {
                var d = defs.GetArrayElementAtIndex(i);
                string id = d.FindPropertyRelative("id").stringValue;
                if (id != "imprint.normal" && id != "imprint.runes") continue;
                // One-time conversion: subsequent setup runs preserve designer adjustments.
                if (d.FindPropertyRelative("bonusOperation").enumValueIndex != 0) continue;
                d.FindPropertyRelative("bonusOperation").enumValueIndex = 1;
                d.FindPropertyRelative("bonus").FindPropertyRelative("value").floatValue = 3f;
            }
            catalogSo.ApplyModifiedPropertiesWithoutUndo();
            string[] locales = { "en", "ko", "ja", "zh-Hans", "zh-Hant" };
            foreach (string[] row in Translations)
            {
                var collection = LocalizationEditorSettings.GetStringTableCollection(UiTextSource.GetTableName(row[0]));
                if (collection == null) throw new InvalidOperationException("Missing localization table: " + row[0]);
                for (int i = 0; i < locales.Length; i++)
                {
                    var locale = new LocaleIdentifier(locales[i]);
                    var table = collection.GetTable(locale) as StringTable ?? collection.AddNewTable(locale) as StringTable;
                    if (table.GetEntry(row[0]) == null) table.AddEntry(row[0], row[i + 1]);
                    EditorUtility.SetDirty(table); EditorUtility.SetDirty(table.SharedData);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Ashen Roar: six Rare set pieces registered; existing rarity weights and six Relic rewards preserved.");
        }

        private static readonly string[][] Translations = {
            new[] { "ui.imprint.bonus_percent", "{0} +{1}%", "{0} +{1}%", "{0} +{1}%", "{0} +{1}%", "{0} +{1}%" },
            new[] { "ui.rarity.set", "Set", "세트", "セット", "套装", "套裝" },
            new[] { "ui.set.ashen_roar.name", "Ashen Roar", "잿빛 포효", "灰の咆哮", "灰烬咆哮", "灰燼咆哮" },
            new[] { "ui.set.title", "{0} ({1}/{2})", "{0} ({1}/{2})", "{0} ({1}/{2})", "{0} ({1}/{2})", "{0} ({1}/{2})" },
            new[] { "ui.set.threshold", "({0}) {1}", "({0}) {1}", "({0}) {1}", "({0}) {1}", "({0}) {1}" },
            new[] { "ui.set.ashen_roar.two", "Experience gained +{0}%", "경험치 획득량 +{0}%", "経験値獲得量 +{0}%", "经验获取量 +{0}%", "經驗獲取量 +{0}%" },
            new[] { "ui.set.ashen_roar.four", "Blood Roar buff strength +{1}%", "피의 포효 버프 강도 +{1}%", "血の咆哮のバフ効果 +{1}%", "血之咆哮增益强度 +{1}%", "血之咆哮增益強度 +{1}%" },
            new[] { "ui.set.ashen_roar.six", "Blood Roar buff duration +{2}%", "피의 포효 버프 지속시간 +{2}%", "血の咆哮のバフ持続時間 +{2}%", "血之咆哮增益持续时间 +{2}%", "血之咆哮增益持續時間 +{2}%" },
            new[] { "item.ashen_roar_blade.name", "Ashen Roar Blade", "잿빛 포효의 검", "灰の咆哮の剣", "灰烬咆哮之剑", "灰燼咆哮之劍" },
            new[] { "item.ashen_roar_armor.name", "Ashen Roar Armor", "잿빛 포효의 갑옷", "灰の咆哮の鎧", "灰烬咆哮之甲", "灰燼咆哮之甲" },
            new[] { "item.ashen_roar_gauntlets.name", "Ashen Roar Gauntlets", "잿빛 포효의 장갑", "灰の咆哮の籠手", "灰烬咆哮护手", "灰燼咆哮護手" },
            new[] { "item.ashen_roar_boots.name", "Ashen Roar Boots", "잿빛 포효의 장화", "灰の咆哮の長靴", "灰烬咆哮战靴", "灰燼咆哮戰靴" },
            new[] { "item.ashen_roar_amulet.name", "Ashen Roar Amulet", "잿빛 포효의 부적", "灰の咆哮の護符", "灰烬咆哮护符", "灰燼咆哮護符" },
            new[] { "item.ashen_roar_ring.name", "Ashen Roar Ring", "잿빛 포효의 반지", "灰の咆哮の指輪", "灰烬咆哮之戒", "灰燼咆哮之戒" },
            new[] { "item.ashen_roar_blade.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
            new[] { "item.ashen_roar_armor.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
            new[] { "item.ashen_roar_gauntlets.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
            new[] { "item.ashen_roar_boots.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
            new[] { "item.ashen_roar_amulet.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
            new[] { "item.ashen_roar_ring.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set.", "검게 그을린 철에 녹색 잔불이 깃들었다. 잿빛 포효 세트의 일부.", "黒く焼けた鉄に緑の残り火が宿る。灰の咆哮セットの一部。", "焦黑铁器中寄宿着绿色余烬，属于灰烬咆哮套装。", "焦黑鐵器中寄宿著綠色餘燼，屬於灰燼咆哮套裝。" },
        };
    }
}
