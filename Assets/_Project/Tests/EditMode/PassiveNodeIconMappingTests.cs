using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Passives;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    public class PassiveNodeIconMappingTests
    {
        [TestCase("ember", "entry", 0, 0)]
        [TestCase("ember", "b0", 1, 1)]
        [TestCase("ember", "b1", 1, 2)]
        [TestCase("ember", "b2", 1, 3)]
        [TestCase("iron", "entry", 0, 4)]
        [TestCase("iron", "b0", 1, 5)]
        [TestCase("iron", "b1", 1, 6)]
        [TestCase("iron", "b2", 1, 7)]
        [TestCase("pursuit", "entry", 0, 8)]
        [TestCase("pursuit", "b0", 1, 9)]
        [TestCase("pursuit", "b1", 1, 10)]
        [TestCase("pursuit", "b2", 1, 11)]
        public void NodeFamily_MapsToExpectedSharedIcon(
            string region, string family, int cost, int expectedIndex)
        {
            string nodeId = family == "entry"
                ? $"berserker.passive.{region}.entry"
                : $"berserker.passive.{region}.{family}.n00";
            var node = new PassiveNodeData(
                nodeId,
                $"passive.berserker.{region}.{family}_n00",
                PassiveNodeKind.Small,
                region,
                cost,
                Vector2.zero,
                new List<PassiveStatModifier>());

            MethodInfo method = typeof(PassiveTreeUI).GetMethod(
                "GetNodeIconIndex",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method, "PassiveTreeUI.GetNodeIconIndex was renamed or removed.");
            int actualIndex = (int)method.Invoke(null, new object[] { node });

            Assert.AreEqual(expectedIndex, actualIndex);
        }
    }
}
