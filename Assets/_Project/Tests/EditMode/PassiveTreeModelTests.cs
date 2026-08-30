using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Passives;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Purchase rules, derived points, free reset, and save restore of PassiveTreeModel over a
    /// small hand-built graph: start(free) - a - b - c chain plus an unreachable "island" node.
    /// The invariant under test everywhere: (level - 1) == available + spent.
    /// </summary>
    public class PassiveTreeModelTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        private static PassiveNodeData Node(string id, int cost, params PassiveStatModifier[] effects)
        {
            return new PassiveNodeData(id, "k." + id, PassiveNodeKind.Small, "test", cost,
                Vector2.zero, new List<PassiveStatModifier>(effects));
        }

        private PassiveTreeData BuildLineTree()
        {
            var tree = ScriptableObject.CreateInstance<PassiveTreeData>();
            var nodes = new List<PassiveNodeData>
            {
                Node("start", 0),
                Node("a", 1, new PassiveStatModifier(StatType.AttackPower, PassiveModifierOperation.Flat, 5f)),
                Node("b", 1),
                Node("c", 1),
                Node("island", 1),
            };
            var edges = new List<PassiveEdgeData>
            {
                new PassiveEdgeData("start", "a"),
                new PassiveEdgeData("a", "b"),
                new PassiveEdgeData("b", "c"),
            };
            tree.SetGraph("test", nodes, edges, new List<string> { "start" });
            created.Add(tree);
            return tree;
        }

        private void AssertInvariant(PassiveTreeModel model, int level)
        {
            Assert.AreEqual(level - 1, model.GetAvailablePoints(level) + model.SpentPoints,
                "(level - 1) must equal available + spent at every moment.");
        }

        [Test]
        public void StartNode_IsOwnedForFree()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            Assert.IsTrue(model.IsOwned("start"));
            Assert.AreEqual(0, model.SpentPoints);
            Assert.AreEqual(0, model.PurchasedForSave.Count, "Free start nodes are never saved.");
        }

        [Test]
        public void CanPurchase_RequiresAdjacency()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            Assert.IsTrue(model.CanPurchase("a", 5), "a touches the owned start node.");
            Assert.IsFalse(model.CanPurchase("b", 5), "b is not connected to any owned node yet.");
            Assert.IsFalse(model.CanPurchase("island", 5), "island has no edges at all.");
        }

        [Test]
        public void TryPurchase_SpendsDerivedPoints_AndKeepsInvariant()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            Assert.IsTrue(model.TryPurchase("a", 3));
            AssertInvariant(model, 3);
            Assert.IsTrue(model.TryPurchase("b", 3));
            AssertInvariant(model, 3);
            Assert.IsFalse(model.TryPurchase("c", 3), "Level 3 grants only 2 points.");
            Assert.AreEqual(2, model.SpentPoints);
        }

        [Test]
        public void TryPurchase_AtLevel1_HasNoPoints()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            Assert.IsFalse(model.TryPurchase("a", 1));
            Assert.AreEqual(0, model.SpentPoints);
        }

        [Test]
        public void TryPurchase_Duplicate_And_Unknown_Fail()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            Assert.IsTrue(model.TryPurchase("a", 10));
            Assert.IsFalse(model.TryPurchase("a", 10), "Already owned.");
            Assert.IsFalse(model.TryPurchase("nope", 10), "Unknown id.");
            Assert.IsFalse(model.TryPurchase("start", 10), "Start node is auto-owned, never purchasable.");
            Assert.AreEqual(1, model.SpentPoints);
        }

        [Test]
        public void ResetAll_ReturnsEveryPoint_AndKeepsStart()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            model.TryPurchase("a", 10);
            model.TryPurchase("b", 10);
            int changes = 0;
            model.OnChanged += () => changes++;

            model.ResetAll();

            Assert.AreEqual(1, changes, "Reset raises OnChanged exactly once.");
            Assert.AreEqual(0, model.SpentPoints);
            Assert.IsTrue(model.IsOwned("start"));
            Assert.IsFalse(model.IsOwned("a"));
            AssertInvariant(model, 10);

            model.ResetAll();
            Assert.AreEqual(1, changes, "Resetting an already-clean model is a silent no-op.");
        }

        [Test]
        public void LoadPurchased_IsOrderIndependent()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            int restored = model.LoadPurchased(new[] { "c", "b", "a" });

            Assert.AreEqual(3, restored);
            Assert.IsTrue(model.IsOwned("c"));
            Assert.AreEqual(3, model.SpentPoints, "Restored costs re-derive the spent sum.");
            AssertInvariant(model, 4);
        }

        [Test]
        public void LoadPurchased_SkipsUnknown_AndDisconnected()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            int restored = model.LoadPurchased(new[] { "a", "ghost", "island", "c" });

            Assert.AreEqual(1, restored, "Only 'a' connects; 'c' lacks 'b', island has no edges, ghost is unknown.");
            Assert.IsFalse(model.IsOwned("island"));
            Assert.AreEqual(1, model.SpentPoints);
        }

        [Test]
        public void PurchasedForSave_RoundTripsThroughLoad()
        {
            var tree = BuildLineTree();
            var model = new PassiveTreeModel(tree);
            model.TryPurchase("a", 10);
            model.TryPurchase("b", 10);
            List<string> saved = model.PurchasedForSave;

            var restoredModel = new PassiveTreeModel(tree);
            restoredModel.LoadPurchased(saved);

            CollectionAssert.AreEquivalent(saved, restoredModel.PurchasedForSave);
            Assert.AreEqual(model.SpentPoints, restoredModel.SpentPoints);
        }

        [Test]
        public void Invariant_HoldsAcrossPurchaseLevelUpResetLoad()
        {
            var tree = BuildLineTree();
            var model = new PassiveTreeModel(tree);

            model.TryPurchase("a", 2); // level 2: 1 point
            AssertInvariant(model, 2);
            AssertInvariant(model, 5); // level-up: derived points simply grow
            model.TryPurchase("b", 5);
            model.TryPurchase("c", 5);
            AssertInvariant(model, 5);
            List<string> saved = model.PurchasedForSave;
            model.ResetAll();
            AssertInvariant(model, 5);
            model.LoadPurchased(saved);
            AssertInvariant(model, 5);
        }

        [Test]
        public void CollectEffects_ReturnsOwnedEffectsOnly()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            var buffer = new List<PassiveStatModifier>();

            model.CollectEffects(buffer);
            Assert.AreEqual(0, buffer.Count, "Only the effect-less start node is owned.");

            model.TryPurchase("a", 10);
            model.CollectEffects(buffer);
            Assert.AreEqual(1, buffer.Count);
            Assert.AreEqual(StatType.AttackPower, buffer[0].StatType);
            Assert.AreEqual(5f, buffer[0].Value);
        }

        [Test]
        public void GetAvailablePoints_FloorsAtZero()
        {
            var model = new PassiveTreeModel(BuildLineTree());
            model.LoadPurchased(new[] { "a", "b", "c" }); // 3 spent, no affordability check on load
            Assert.AreEqual(0, model.GetAvailablePoints(2), "Over-spent restores floor at zero, never negative.");
        }
    }
}
