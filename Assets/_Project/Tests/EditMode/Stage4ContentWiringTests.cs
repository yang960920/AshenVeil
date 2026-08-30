using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    public class Stage4ContentWiringTests
    {
        [Test]
        public void EnemyDefinitions_MapToExpectedTierProfiles()
        {
            var expected = new Dictionary<string, string>
            {
                { "HollowThrall", "DropProfile_EarlyNormal" },
                { "RotHound", "DropProfile_EarlyNormal" },
                { "BoneArcher", "DropProfile_MidNormal" },
                { "EmberCrawler", "DropProfile_MidNormal" },
                { "AshCaster", "DropProfile_LateNormal" },
                { "GraveBrute", "DropProfile_LateNormal" },
                { "CursedCaptain", "DropProfile_Elite" },
                { "BurningWarden", "DropProfile_Elite" },
            };

            foreach (KeyValuePair<string, string> pair in expected)
            {
                EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(
                    $"Assets/_Project/ScriptableObjects/Enemies/EnemyData_{pair.Key}.asset");
                Assert.NotNull(data, pair.Key);
                Assert.NotNull(data.DropProfile, pair.Key);
                Assert.AreEqual(pair.Value, data.DropProfile.name, pair.Key);
            }
        }

        [Test]
        public void DropperPrefabs_HaveCatalogAndRuneDrop_BossHasBossProfile()
        {
            foreach (string path in new[]
            {
                "Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab",
                "Assets/_Project/Prefabs/Enemies/Enemy_HollowThrall.prefab",
                "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab",
            })
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.NotNull(prefab, path);
                LootDropper dropper = prefab.GetComponent<LootDropper>();
                Assert.NotNull(dropper, path);
                Assert.NotNull(dropper.Registry, path);
                Assert.NotNull(dropper.RuneDropPrefab, path);
                Assert.NotNull(dropper.DropProfile, path);
            }

            GameObject boss = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab");
            Assert.AreEqual("DropProfile_Boss", boss.GetComponent<LootDropper>().DropProfile.name);
            GameObject common = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab");
            Assert.AreEqual("DropProfile_EarlyNormal", common.GetComponent<LootDropper>().DropProfile.name,
                "A definition-less tutorial/legacy enemy needs a conservative fallback profile.");
        }

        [Test]
        public void SaveRegistry_ContainsTwentyFourItemsAndAllEighteenRunes()
        {
            SaveRegistry registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(
                "Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            Assert.NotNull(registry);
            Assert.AreEqual(24, registry.Items.Count);
            Assert.AreEqual(18, registry.Runes.Count);
            Assert.IsFalse(registry.Items.Any(item => item == null));
            Assert.IsFalse(registry.Runes.Any(rune => rune == null));
            Assert.AreEqual(24, registry.Items.Select(item => item.ItemId).Distinct().Count(),
                "Every equipment item needs one stable save id.");
        }

        [Test]
        public void BerserkerAnimator_HasRuneTimingSpeedParametersOnQAndRStates()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/_Project/Animation/Berserker/Berserker_Locomotion.controller");
            Assert.NotNull(controller);
            Assert.IsTrue(controller.parameters.Any(p => p.name == "QSkillSpeed" &&
                p.type == AnimatorControllerParameterType.Float));
            Assert.IsTrue(controller.parameters.Any(p => p.name == "RSkillSpeed" &&
                p.type == AnimatorControllerParameterType.Float));

            AnimatorState[] states = controller.layers[0].stateMachine.states.Select(s => s.state).ToArray();
            AnimatorState q = states.Single(s => s.name == "QSkill");
            AnimatorState r = states.Single(s => s.name == "RSkill");
            Assert.IsTrue(q.speedParameterActive);
            Assert.AreEqual("QSkillSpeed", q.speedParameter);
            Assert.IsTrue(r.speedParameterActive);
            Assert.AreEqual("RSkillSpeed", r.speedParameter);
        }

        [Test]
        public void CharacterCreateCatalog_ExposesOnlyBerserker()
        {
            CharacterCreateClassCatalog catalog = AssetDatabase.LoadAssetAtPath<CharacterCreateClassCatalog>(
                "Assets/_Project/ScriptableObjects/Characters/CharacterCreateCatalog.asset");
            Assert.NotNull(catalog);
            Assert.AreEqual(1, catalog.Entries.Count);
            Assert.AreEqual("class.ashbound_berserker.name", catalog.Entries[0].ClassKey);
        }
    }
}
