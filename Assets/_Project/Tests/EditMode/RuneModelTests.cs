using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Runes;
using AshenVeil.Skills;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Rune ownership, the 3x3 loadout rules (skill/family compatibility, level gates 1/18/35,
    /// no duplicate equips, safe save restore), and the numeric resolver math including the
    /// final-damage amplify axis, cooldown floor, behavioral pass-through, and the
    /// equip/unequip-cycles-never-accumulate contract.
    /// </summary>
    public class RuneModelTests
    {
        private readonly List<Object> created = new List<Object>();
        private SkillData skillQ;
        private SkillData skillE;
        private SkillData skillR;

        [SetUp]
        public void SetUp()
        {
            skillQ = TestAssetFactory.CreateSkillData(created, damage: 10f, cooldown: 6f);
            skillE = TestAssetFactory.CreateSkillData(created, damage: 0f, cooldown: 12f);
            skillR = TestAssetFactory.CreateSkillData(created, damage: 20f, cooldown: 15f);
        }

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        private RuneLoadoutModel NewLoadout()
        {
            var loadout = new RuneLoadoutModel();
            loadout.Initialize(new[] { skillQ, skillE, skillR });
            return loadout;
        }

        private RuneInventoryModel OwnedInventory(params SkillRuneData[] runes)
        {
            var inventory = new RuneInventoryModel();
            foreach (SkillRuneData rune in runes)
            {
                inventory.Add(rune.RuneId);
            }
            return inventory;
        }

        // --- inventory ---

        [Test]
        public void Inventory_AddRemoveCounts()
        {
            var inventory = new RuneInventoryModel();
            inventory.Add("r1", 2);
            inventory.Add("r1");
            Assert.AreEqual(3, inventory.GetCount("r1"));
            Assert.AreEqual(3, inventory.TotalCount);
            Assert.AreEqual(1, inventory.DistinctCount);

            Assert.IsFalse(inventory.TryRemove("r1", 5), "Cannot remove more than owned.");
            Assert.IsTrue(inventory.TryRemove("r1", 3));
            Assert.AreEqual(0, inventory.GetCount("r1"));

            inventory.Add("", 1);
            inventory.Add("x", 0);
            Assert.AreEqual(0, inventory.TotalCount, "Invalid input is a no-op.");
        }

        [Test]
        public void Inventory_LoadEntries_TolerantAndSilent()
        {
            var inventory = new RuneInventoryModel();
            int changes = 0;
            inventory.OnChanged += () => changes++;

            inventory.LoadEntries(new[] { ("a", 2), ("", 1), ("b", -3), ("a", 1) });

            Assert.AreEqual(3, inventory.GetCount("a"), "Duplicate ids merge.");
            Assert.AreEqual(0, inventory.GetCount("b"));
            Assert.AreEqual(0, changes, "Restores never raise OnChanged.");
        }

        // --- unlock levels ---

        [TestCase(RuneSlotFamily.Transform, 1)]
        [TestCase(RuneSlotFamily.Operation, 18)]
        [TestCase(RuneSlotFamily.Amplify, 35)]
        public void SlotUnlockLevels_MatchThePlan(RuneSlotFamily family, int unlockLevel)
        {
            Assert.AreEqual(unlockLevel, RuneLoadoutModel.GetUnlockLevel(family));
            Assert.IsFalse(RuneLoadoutModel.IsSlotUnlocked(family, unlockLevel - 1));
            Assert.IsTrue(RuneLoadoutModel.IsSlotUnlocked(family, unlockLevel));
        }

        // --- equip rules ---

        [Test]
        public void TryEquip_HappyPath()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform);
            var loadout = NewLoadout();

            RuneEquipResult result = loadout.TryEquip(0, RuneSlotFamily.Transform, rune, level: 1, OwnedInventory(rune));

            Assert.AreEqual(RuneEquipResult.Success, result);
            Assert.AreSame(rune, loadout.GetEquipped(0, RuneSlotFamily.Transform));
            Assert.AreEqual(1, loadout.EquippedCount);
        }

        [Test]
        public void TryEquip_RejectsEveryRuleBreak()
        {
            SkillRuneData qTransform = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform);
            SkillRuneData qOperation = TestAssetFactory.CreateRune(created, "q.o1", skillQ, RuneSlotFamily.Operation);
            SkillRuneData eTransform = TestAssetFactory.CreateRune(created, "e.t1", skillE, RuneSlotFamily.Transform);
            var loadout = NewLoadout();
            RuneInventoryModel inventory = OwnedInventory(qTransform, qOperation, eTransform);

            Assert.AreEqual(RuneEquipResult.InvalidRune, loadout.TryEquip(0, RuneSlotFamily.Transform, null, 50, inventory));
            Assert.AreEqual(RuneEquipResult.InvalidSlot, loadout.TryEquip(3, RuneSlotFamily.Transform, qTransform, 50, inventory));
            Assert.AreEqual(RuneEquipResult.SlotLocked, loadout.TryEquip(0, RuneSlotFamily.Operation, qOperation, 17, inventory));
            Assert.AreEqual(RuneEquipResult.FamilyMismatch, loadout.TryEquip(0, RuneSlotFamily.Transform, qOperation, 50, inventory));
            Assert.AreEqual(RuneEquipResult.SkillMismatch, loadout.TryEquip(0, RuneSlotFamily.Transform, eTransform, 50, inventory));

            var emptyInventory = new RuneInventoryModel();
            Assert.AreEqual(RuneEquipResult.NotOwned, loadout.TryEquip(0, RuneSlotFamily.Transform, qTransform, 50, emptyInventory));

            Assert.AreEqual(RuneEquipResult.Success, loadout.TryEquip(0, RuneSlotFamily.Transform, qTransform, 50, inventory));
            Assert.AreEqual(RuneEquipResult.AlreadyEquipped, loadout.TryEquip(0, RuneSlotFamily.Transform, qTransform, 50, inventory),
                "Same rune id can never sit in two slots (or re-enter its own).");
        }

        [Test]
        public void TryEquip_OperationAt18_AmplifyAt35()
        {
            SkillRuneData op = TestAssetFactory.CreateRune(created, "q.o1", skillQ, RuneSlotFamily.Operation);
            SkillRuneData amp = TestAssetFactory.CreateRune(created, "q.a1", skillQ, RuneSlotFamily.Amplify);
            var loadout = NewLoadout();
            RuneInventoryModel inventory = OwnedInventory(op, amp);

            Assert.AreEqual(RuneEquipResult.Success, loadout.TryEquip(0, RuneSlotFamily.Operation, op, 18, inventory));
            Assert.AreEqual(RuneEquipResult.SlotLocked, loadout.TryEquip(0, RuneSlotFamily.Amplify, amp, 34, inventory));
            Assert.AreEqual(RuneEquipResult.Success, loadout.TryEquip(0, RuneSlotFamily.Amplify, amp, 35, inventory));
        }

        [Test]
        public void NineSlots_CanAllBeFilled()
        {
            var loadout = NewLoadout();
            var inventory = new RuneInventoryModel();
            SkillData[] skills = { skillQ, skillE, skillR };

            for (int s = 0; s < 3; s++)
            {
                for (int f = 0; f < 3; f++)
                {
                    SkillRuneData rune = TestAssetFactory.CreateRune(created, $"rune.{s}.{f}", skills[s], (RuneSlotFamily)f);
                    inventory.Add(rune.RuneId);
                    Assert.AreEqual(RuneEquipResult.Success,
                        loadout.TryEquip(s, (RuneSlotFamily)f, rune, 50, inventory));
                }
            }

            Assert.AreEqual(9, loadout.EquippedCount);
        }

        [Test]
        public void TryUnequip_LeavesRuneOwned()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform);
            var loadout = NewLoadout();
            RuneInventoryModel inventory = OwnedInventory(rune);
            loadout.TryEquip(0, RuneSlotFamily.Transform, rune, 1, inventory);

            Assert.IsTrue(loadout.TryUnequip(0, RuneSlotFamily.Transform));
            Assert.IsFalse(loadout.TryUnequip(0, RuneSlotFamily.Transform), "Already empty.");
            Assert.IsNull(loadout.GetEquipped(0, RuneSlotFamily.Transform));
            Assert.AreEqual(1, inventory.GetCount(rune.RuneId), "Equipping never consumed the copy.");
        }

        // --- save restore ---

        [Test]
        public void LoadEquipped_RestoresValid_SkipsUnknownAndLocked()
        {
            SkillRuneData qt = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform);
            SkillRuneData qa = TestAssetFactory.CreateRune(created, "q.a1", skillQ, RuneSlotFamily.Amplify);
            var runesById = new Dictionary<string, SkillRuneData> { { qt.RuneId, qt }, { qa.RuneId, qa } };
            RuneInventoryModel inventory = OwnedInventory(qt, qa);

            var saved = new List<RuneLoadoutModel.SlotAssignment>
            {
                new RuneLoadoutModel.SlotAssignment { SkillIndex = 0, Family = 0, RuneId = qt.RuneId },
                new RuneLoadoutModel.SlotAssignment { SkillIndex = 0, Family = 2, RuneId = qa.RuneId },
                new RuneLoadoutModel.SlotAssignment { SkillIndex = 1, Family = 0, RuneId = "deleted.rune" },
            };

            // Restored at level 20: the amplify slot (35) is locked again -> its rune stays in
            // the inventory; the unknown id is skipped without exceptions.
            var loadout = NewLoadout();
            int applied = loadout.LoadEquipped(saved, level: 20,
                id => runesById.TryGetValue(id, out SkillRuneData r) ? r : null, inventory);

            Assert.AreEqual(1, applied);
            Assert.AreSame(qt, loadout.GetEquipped(0, RuneSlotFamily.Transform));
            Assert.IsNull(loadout.GetEquipped(0, RuneSlotFamily.Amplify));
            Assert.AreEqual(1, inventory.GetCount(qa.RuneId), "Locked-slot rune returned to the inventory.");
        }

        [Test]
        public void EntriesForSave_RoundTrip()
        {
            SkillRuneData qt = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform);
            SkillRuneData eo = TestAssetFactory.CreateRune(created, "e.o1", skillE, RuneSlotFamily.Operation);
            var runesById = new Dictionary<string, SkillRuneData> { { qt.RuneId, qt }, { eo.RuneId, eo } };
            RuneInventoryModel inventory = OwnedInventory(qt, eo);

            var loadout = NewLoadout();
            loadout.TryEquip(0, RuneSlotFamily.Transform, qt, 50, inventory);
            loadout.TryEquip(1, RuneSlotFamily.Operation, eo, 50, inventory);
            List<RuneLoadoutModel.SlotAssignment> saved = loadout.EntriesForSave;

            var restored = NewLoadout();
            int applied = restored.LoadEquipped(saved, 50,
                id => runesById.TryGetValue(id, out SkillRuneData r) ? r : null, inventory);

            Assert.AreEqual(2, applied);
            Assert.AreSame(qt, restored.GetEquipped(0, RuneSlotFamily.Transform));
            Assert.AreSame(eo, restored.GetEquipped(1, RuneSlotFamily.Operation));
        }

        // --- resolver ---

        [Test]
        public void Resolver_AppliesNumericKinds()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform,
                new RuneEffect(RuneEffectKind.DamagePercent, -20f),
                new RuneEffect(RuneEffectKind.RadiusPercent, 40f),
                new RuneEffect(RuneEffectKind.CooldownFlatSeconds, 2f));

            RuneResolvedSkill result = RuneEffectResolver.Resolve(ResolvedSkill.From(skillQ), new[] { rune });

            Assert.AreEqual(8f, result.Skill.Damage, 0.001f, "10 damage x 0.8");
            Assert.AreEqual(2.8f, result.Skill.Radius, 0.001f, "default 2 radius x 1.4");
            Assert.AreEqual(8f, result.Skill.Cooldown, 0.001f, "6s + 2s flat");
            Assert.AreEqual(1f, result.FinalDamageMultiplier, 0.001f);
            Assert.AreEqual(0, result.BehavioralEffects.Count);
        }

        [Test]
        public void Resolver_FinalDamageAxis_StacksMultiplicatively()
        {
            SkillRuneData amp = TestAssetFactory.CreateRune(created, "r.a1", skillR, RuneSlotFamily.Amplify,
                new RuneEffect(RuneEffectKind.FinalDamagePercent, 30f));
            SkillRuneData penalty = TestAssetFactory.CreateRune(created, "r.a2", skillR, RuneSlotFamily.Amplify,
                new RuneEffect(RuneEffectKind.FinalDamagePercent, -15f));

            RuneResolvedSkill result = RuneEffectResolver.Resolve(ResolvedSkill.From(skillR), new[] { amp, penalty });

            Assert.AreEqual(1.3f * 0.85f, result.FinalDamageMultiplier, 0.0001f);
            Assert.AreEqual(20f, result.Skill.Damage, 0.001f, "Base damage is untouched by the final axis.");
        }

        [Test]
        public void Resolver_CooldownFloor_HoldsAgainstExtremeReduction()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.o1", skillQ, RuneSlotFamily.Operation,
                new RuneEffect(RuneEffectKind.CooldownPercent, -100f));

            RuneResolvedSkill result = RuneEffectResolver.Resolve(ResolvedSkill.From(skillQ), new[] { rune });

            Assert.AreEqual(RuneEffectResolver.MinCooldown, result.Skill.Cooldown, 0.0001f);
        }

        [Test]
        public void Resolver_BehavioralEffects_PassThroughUntouched()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.a1", skillQ, RuneSlotFamily.Amplify,
                new RuneEffect(RuneEffectKind.ChargeCount, 1f),
                new RuneEffect(RuneEffectKind.EliteDamagePercent, 30f),
                new RuneEffect(RuneEffectKind.FinalDamagePercent, -25f));

            RuneResolvedSkill result = RuneEffectResolver.Resolve(ResolvedSkill.From(skillQ), new[] { rune });

            Assert.AreEqual(2, result.BehavioralEffects.Count, "Charge + elite are behavioral.");
            Assert.AreEqual(10f, result.Skill.Damage, 0.001f, "Behavioral kinds never leak into numerics.");
            Assert.AreEqual(0.75f, result.FinalDamageMultiplier, 0.001f);
        }

        [Test]
        public void Resolver_BuffNumbers_ScaleForRoarRunes()
        {
            SkillData roar = TestAssetFactory.CreateSkillData(created, damage: 0f, cooldown: 12f);
            var baseResolved = new ResolvedSkill(roar, 0f, 1f, 12f, 1.5f, 1f, 2f, 0f,
                buffAttackPower: 20f, buffDuration: 5f);
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "e.a1", roar, RuneSlotFamily.Amplify,
                new RuneEffect(RuneEffectKind.BuffPowerPercent, 50f),
                new RuneEffect(RuneEffectKind.BuffDurationPercent, -25f));

            RuneResolvedSkill result = RuneEffectResolver.Resolve(baseResolved, new[] { rune });

            Assert.AreEqual(30f, result.Skill.BuffAttackPower, 0.001f);
            Assert.AreEqual(3.75f, result.Skill.BuffDuration, 0.001f);
        }

        [Test]
        public void Resolver_EquipUnequipCycles_NeverAccumulate()
        {
            SkillRuneData rune = TestAssetFactory.CreateRune(created, "q.t1", skillQ, RuneSlotFamily.Transform,
                new RuneEffect(RuneEffectKind.DamagePercent, 25f));
            var loadout = NewLoadout();
            RuneInventoryModel inventory = OwnedInventory(rune);
            ResolvedSkill baseline = ResolvedSkill.From(skillQ);
            var buffer = new List<SkillRuneData>();

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(RuneEquipResult.Success, loadout.TryEquip(0, RuneSlotFamily.Transform, rune, 1, inventory));
                loadout.CollectForSkillIndex(0, buffer);
                Assert.AreEqual(12.5f, RuneEffectResolver.Resolve(baseline, buffer).Skill.Damage, 0.001f,
                    "Equipped: always exactly +25% of the pristine base.");
                Assert.IsTrue(loadout.TryUnequip(0, RuneSlotFamily.Transform));
                loadout.CollectForSkillIndex(0, buffer);
                Assert.AreEqual(10f, RuneEffectResolver.Resolve(baseline, buffer).Skill.Damage, 0.001f,
                    "Unequipped: exactly the original value, cycle " + i);
            }
        }

        [Test]
        public void Classifier_SplitsNumericFromBehavioral()
        {
            Assert.IsTrue(RuneEffectClassifier.IsNumeric(RuneEffectKind.DamagePercent));
            Assert.IsTrue(RuneEffectClassifier.IsNumeric(RuneEffectKind.FinalDamagePercent));
            Assert.IsFalse(RuneEffectClassifier.IsNumeric(RuneEffectKind.CastTimePercent));
            Assert.IsFalse(RuneEffectClassifier.IsNumeric(RuneEffectKind.MoveWhileSpinPercent));
        }
    }
}
