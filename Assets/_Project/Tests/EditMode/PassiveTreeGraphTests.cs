using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Passives;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Structure of the generated berserker passive graph (plan section 5): 120 nodes split
    /// 84 small / 27 major / 9 keystone across three 40-node regions, three free entry start
    /// nodes, three cross links, every purchasable node costing exactly 1 point (demo rule),
    /// full reachability, and the level-50 = 49-point budget never buying everything.
    /// </summary>
    public class PassiveTreeGraphTests
    {
        private readonly List<Object> created = new List<Object>();
        private PassiveTreeData tree;

        [SetUp]
        public void SetUp()
        {
            tree = PassiveTreeGenerator.CreateInstance();
            created.Add(tree);
        }

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        [Test]
        public void NodeCount_Is120_WithPlannedKindSplit()
        {
            Assert.AreEqual(120, tree.Nodes.Count);
            Assert.AreEqual(84, tree.Nodes.Count(n => n.Kind == PassiveNodeKind.Small));
            Assert.AreEqual(27, tree.Nodes.Count(n => n.Kind == PassiveNodeKind.Major));
            Assert.AreEqual(9, tree.Nodes.Count(n => n.Kind == PassiveNodeKind.Keystone));
        }

        [Test]
        public void Regions_HaveFortyNodesEach_With28_9_3Split()
        {
            foreach (string region in new[] { "ember", "iron", "pursuit" })
            {
                var nodes = tree.Nodes.Where(n => n.RegionKey == region).ToList();
                Assert.AreEqual(40, nodes.Count, region);
                Assert.AreEqual(28, nodes.Count(n => n.Kind == PassiveNodeKind.Small), region + " smalls (entry included)");
                Assert.AreEqual(9, nodes.Count(n => n.Kind == PassiveNodeKind.Major), region + " majors");
                Assert.AreEqual(3, nodes.Count(n => n.Kind == PassiveNodeKind.Keystone), region + " keystones");
            }
        }

        [Test]
        public void StartNodes_AreThreeFreeEffectlessEntries()
        {
            Assert.AreEqual(3, tree.StartNodeIds.Count);
            foreach (string startId in tree.StartNodeIds)
            {
                PassiveNodeData node = tree.FindNode(startId);
                Assert.IsNotNull(node, startId);
                Assert.AreEqual(0, node.Cost, "Start nodes are free (plan: free start node).");
                Assert.AreEqual(0, node.Effects.Count, "Entry nodes grant no effect.");
            }
        }

        [Test]
        public void EveryPurchasableNode_CostsExactlyOne()
        {
            foreach (PassiveNodeData node in tree.Nodes)
            {
                if (tree.StartNodeIds.Contains(node.NodeId))
                {
                    continue;
                }
                Assert.AreEqual(1, node.Cost, node.NodeId + " (demo rule: all node costs fixed at 1 point)");
            }
        }

        [Test]
        public void NodeIds_AreUnique_AndValidationFindsNoProblems()
        {
            Assert.AreEqual(tree.Nodes.Count, tree.Nodes.Select(n => n.NodeId).Distinct().Count());
            List<string> problems = tree.Validate();
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void CrossLinks_AreExactlyThree()
        {
            Assert.AreEqual(3, tree.Edges.Count(e => e.IsCross));
        }

        [Test]
        public void Generation_IsDeterministic()
        {
            var second = PassiveTreeGenerator.CreateInstance();
            created.Add(second);

            Assert.AreEqual(tree.Nodes.Count, second.Nodes.Count);
            for (int i = 0; i < tree.Nodes.Count; i++)
            {
                Assert.AreEqual(tree.Nodes[i].NodeId, second.Nodes[i].NodeId);
                Assert.AreEqual(tree.Nodes[i].Position, second.Nodes[i].Position);
                Assert.AreEqual(tree.Nodes[i].Kind, second.Nodes[i].Kind);
            }
        }

        [Test]
        public void Keystones_CarryUpsideAndDownside()
        {
            foreach (PassiveNodeData node in tree.Nodes.Where(n => n.Kind == PassiveNodeKind.Keystone))
            {
                Assert.GreaterOrEqual(node.Effects.Count, 2, node.NodeId);
                Assert.IsTrue(node.Effects.Any(e => e.Value > 0f), node.NodeId + " needs an upside");
                Assert.IsTrue(node.Effects.Any(e => e.Value < 0f), node.NodeId + " needs a downside");
            }
        }

        [Test]
        public void ConditionalEffects_HaveValidParameters_AndAllThreeHookKindsExist()
        {
            var kindsSeen = new HashSet<PassiveConditionKind>();
            foreach (PassiveNodeData node in tree.Nodes)
            {
                foreach (PassiveStatModifier effect in node.Effects)
                {
                    if (!effect.IsConditional)
                    {
                        continue;
                    }
                    kindsSeen.Add(effect.Condition);
                    if (effect.Condition == PassiveConditionKind.LowHealth)
                    {
                        Assert.Greater(effect.ConditionThresholdPercent, 0f, node.NodeId);
                    }
                    else
                    {
                        Assert.Greater(effect.ConditionDurationSeconds, 0f, node.NodeId);
                    }
                }
            }
            Assert.Contains(PassiveConditionKind.LowHealth, kindsSeen.ToList());
            Assert.Contains(PassiveConditionKind.OnDamagedTimed, kindsSeen.ToList());
            Assert.Contains(PassiveConditionKind.OnKillTimed, kindsSeen.ToList());
        }

        [Test]
        public void FortyNinePoints_CannotBuyTheWholeTree()
        {
            int purchasableCost = tree.Nodes
                .Where(n => !tree.StartNodeIds.Contains(n.NodeId))
                .Sum(n => n.Cost);
            Assert.AreEqual(117, purchasableCost);
            Assert.Less(49, purchasableCost, "Level 50's 49 points must never afford the full tree.");
        }

        [Test]
        public void Level50_BuysExactly49Nodes_ThenStops()
        {
            var model = new PassiveTreeModel(tree);
            int bought = 0;

            // March down the ember branches (39 nodes) then into iron b0 (10 more) - all
            // adjacent steps, exactly how a player would path.
            foreach (string region in new[] { "ember", "iron" })
            {
                for (int branch = 0; branch < 3; branch++)
                {
                    for (int step = 0; step < 13 && bought < 60; step++)
                    {
                        string id = $"berserker.passive.{region}.b{branch}.n{step:D2}";
                        if (model.TryPurchase(id, 50))
                        {
                            bought++;
                        }
                    }
                }
            }

            Assert.AreEqual(49, bought, "49 points buy exactly 49 one-point nodes.");
            Assert.AreEqual(0, model.GetAvailablePoints(50));
            Assert.IsFalse(model.TryPurchase("berserker.passive.iron.b0.n10", 50),
                "The 50th purchase must fail for lack of points.");
        }

        [Test]
        public void SaveRoundTrip_OnGeneratedTree_RestoresSameOwnership()
        {
            var model = new PassiveTreeModel(tree);
            Assert.IsTrue(model.TryPurchase("berserker.passive.ember.b0.n00", 10));
            Assert.IsTrue(model.TryPurchase("berserker.passive.ember.b0.n01", 10));
            Assert.IsTrue(model.TryPurchase("berserker.passive.pursuit.b1.n00", 10));

            var restored = new PassiveTreeModel(tree);
            Assert.AreEqual(3, restored.LoadPurchased(model.PurchasedForSave));
            CollectionAssert.AreEquivalent(model.PurchasedForSave, restored.PurchasedForSave);
        }
    }
}
