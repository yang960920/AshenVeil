using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Runes;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Fixed-seed distribution checks over DropResolver + DropProfileData (plan sections 6-7):
    /// the elite tier's Rare/Relic expectation must beat the normal tiers, the boss must
    /// guarantee equipment at Rare-or-better, gates must track their configured chances, and
    /// rarity choice stays cleanly separated from item choice (with a step-down fallback).
    /// </summary>
    public class DropResolverTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        private DropProfileData EarlyNormal() => TestAssetFactory.CreateDropProfile(created, 0.010f, 800, 180, 18, 2, 0.0010f);
        private DropProfileData Elite() => TestAssetFactory.CreateDropProfile(created, 0.120f, 200, 420, 330, 50, 0.0400f);
        private DropProfileData Boss() => TestAssetFactory.CreateDropProfile(created, 1f, 0, 0, 850, 150, 0.20f);

        [Test]
        public void Elite_RareRelicExpectation_BeatsEarlyNormal()
        {
            var rng = new System.Random(12345);
            DropProfileData early = EarlyNormal();
            DropProfileData elite = Elite();
            const int rolls = 50000;

            int earlyHigh = 0, eliteHigh = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (DropResolver.TryRollRarity(early, rng, out ItemRarity a) && a >= ItemRarity.Rare) earlyHigh++;
                if (DropResolver.TryRollRarity(elite, rng, out ItemRarity b) && b >= ItemRarity.Rare) eliteHigh++;
            }

            float earlyRate = earlyHigh / (float)rolls;   // expected 2%
            float eliteRate = eliteHigh / (float)rolls;   // expected 38%
            Assert.Less(earlyRate, 0.05f, "Early normals almost never roll Rare+.");
            Assert.Greater(eliteRate, 0.30f, "Elites roll Rare+ far more often.");
            Assert.Greater(eliteRate, earlyRate * 5f, "Elite expectation clearly above normal.");
        }

        [Test]
        public void Boss_AlwaysPassesGate_AndOnlyRollsRareOrRelic()
        {
            var rng = new System.Random(777);
            DropProfileData boss = Boss();

            int relics = 0;
            for (int i = 0; i < 5000; i++)
            {
                Assert.IsTrue(DropResolver.RollEquipmentGate(boss, rng), "Boss guarantees equipment.");
                Assert.IsTrue(DropResolver.TryRollRarity(boss, rng, out ItemRarity rarity));
                Assert.GreaterOrEqual(rarity, ItemRarity.Rare, "Boss table has no Common/Magic weight.");
                if (rarity == ItemRarity.Relic) relics++;
            }

            float relicRate = relics / 5000f; // expected 15%
            Assert.Greater(relicRate, 0.10f);
            Assert.Less(relicRate, 0.20f);
        }

        [Test]
        public void EquipmentGate_TracksConfiguredChance()
        {
            var rng = new System.Random(2026);
            DropProfileData early = EarlyNormal();
            const int rolls = 100000;

            int wins = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (DropResolver.RollEquipmentGate(early, rng)) wins++;
            }

            float rate = wins / (float)rolls; // expected 1.0%
            Assert.Greater(rate, 0.007f);
            Assert.Less(rate, 0.013f);
        }

        [Test]
        public void RuneGate_TracksConfiguredChance_OnElite()
        {
            var rng = new System.Random(31337);
            DropProfileData elite = Elite();
            const int rolls = 100000;

            int wins = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (DropResolver.RollRuneGate(elite, rng)) wins++;
            }

            float rate = wins / (float)rolls; // expected 4%
            Assert.Greater(rate, 0.03f);
            Assert.Less(rate, 0.05f);
        }

        [Test]
        public void ZeroWeightProfile_NeverYieldsARarity()
        {
            DropProfileData empty = TestAssetFactory.CreateDropProfile(created, 1f, 0, 0, 0, 0, 0f);
            Assert.IsFalse(DropResolver.TryRollRarity(empty, new System.Random(1), out _));
        }

        [Test]
        public void PickItemOfRarity_StaysInsideTheRolledTier()
        {
            var rng = new System.Random(9);
            var pool = new List<ItemData>
            {
                TestAssetFactory.CreateItemWithRarity(created, EquipmentSlot.Weapon, ItemRarity.Common),
                TestAssetFactory.CreateItemWithRarity(created, EquipmentSlot.Armor, ItemRarity.Rare),
                TestAssetFactory.CreateItemWithRarity(created, EquipmentSlot.Boots, ItemRarity.Rare),
            };

            for (int i = 0; i < 200; i++)
            {
                ItemData picked = DropResolver.PickItemOfRarity(pool, ItemRarity.Rare, rng);
                Assert.AreEqual(ItemRarity.Rare, picked.Rarity);
            }
        }

        [Test]
        public void PickItemOfRarity_StepsDownWhenTierIsEmpty()
        {
            var rng = new System.Random(9);
            var pool = new List<ItemData>
            {
                TestAssetFactory.CreateItemWithRarity(created, EquipmentSlot.Weapon, ItemRarity.Common),
                TestAssetFactory.CreateItemWithRarity(created, EquipmentSlot.Armor, ItemRarity.Magic),
            };

            ItemData picked = DropResolver.PickItemOfRarity(pool, ItemRarity.Relic, rng);
            Assert.AreEqual(ItemRarity.Magic, picked.Rarity,
                "A Relic roll on a Relic-less pool steps down to the best available tier.");
        }

        [Test]
        public void PickItemOfRarity_EmptyPool_ReturnsNull()
        {
            Assert.IsNull(DropResolver.PickItemOfRarity(new List<ItemData>(), ItemRarity.Rare, new System.Random(1)));
            Assert.IsNull(DropResolver.PickItemOfRarity(null, ItemRarity.Rare, new System.Random(1)));
        }

        [Test]
        public void PickRune_CoversTheWholePool()
        {
            var rng = new System.Random(4242);
            var skill = TestAssetFactory.CreateSkillData(created);
            var pool = new List<SkillRuneData>
            {
                TestAssetFactory.CreateRune(created, "r.a", skill, RuneSlotFamily.Transform),
                TestAssetFactory.CreateRune(created, "r.b", skill, RuneSlotFamily.Operation),
                TestAssetFactory.CreateRune(created, "r.c", skill, RuneSlotFamily.Amplify),
            };

            var seen = new HashSet<string>();
            for (int i = 0; i < 200; i++)
            {
                seen.Add(DropResolver.PickRune(pool, rng).RuneId);
            }
            Assert.AreEqual(3, seen.Count, "Uniform pick reaches every rune in 200 draws.");
            Assert.IsNull(DropResolver.PickRune(new List<SkillRuneData>(), rng));
        }

        [Test]
        public void NullInputs_AreAlwaysSafe()
        {
            Assert.IsFalse(DropResolver.RollEquipmentGate(null, new System.Random(1)));
            Assert.IsFalse(DropResolver.RollRuneGate(EarlyNormal(), null));
            Assert.IsFalse(DropResolver.TryRollRarity(null, new System.Random(1), out _));
        }
    }
}
