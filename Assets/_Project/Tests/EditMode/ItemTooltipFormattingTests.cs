using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    public class ItemTooltipFormattingTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        [Test]
        public void AcquiredCard_ShowsGainedAndLostStatsAgainstEquippedItem()
        {
            ItemData hovered = TestAssetFactory.CreateItem(
                created,
                EquipmentSlot.Weapon,
                new StatModifier(StatType.AttackPower, 10f));
            ItemData equipped = TestAssetFactory.CreateItem(
                created,
                EquipmentSlot.Weapon,
                new StatModifier(StatType.AttackPower, 7f),
                new StatModifier(StatType.Defense, 3f));

            string body = InvokeBodyBuilder(hovered, equipped);

            StringAssert.Contains("+10 " + UiTextSource.GetStatName(StatType.AttackPower), body);
            StringAssert.Contains("▲ +3", body);
            StringAssert.Contains("0 " + UiTextSource.GetStatName(StatType.Defense), body);
            StringAssert.Contains("▼ -3", body);
        }

        [Test]
        public void EquippedCard_ShowsCompleteStatsWithoutComparisonArrows()
        {
            ItemData equipped = TestAssetFactory.CreateItem(
                created,
                EquipmentSlot.Armor,
                new StatModifier(StatType.Defense, 5f),
                new StatModifier(StatType.MaxHP, 12f));

            string body = InvokeBodyBuilder(equipped, null);

            StringAssert.Contains("+5 " + UiTextSource.GetStatName(StatType.Defense), body);
            StringAssert.Contains("+12 " + UiTextSource.GetStatName(StatType.MaxHP), body);
            StringAssert.DoesNotContain("▲", body);
            StringAssert.DoesNotContain("▼", body);
        }

        [Test]
        public void TooltipCanvas_RendersAbovePassiveAndRuneWindows()
        {
            var parent = new GameObject("HudCanvasTest", typeof(RectTransform), typeof(Canvas));
            created.Add(parent);
            var root = new GameObject("ItemTooltipTest", typeof(RectTransform));
            root.transform.SetParent(parent.transform, false);
            ItemTooltipUI tooltip = root.AddComponent<ItemTooltipUI>();

            MethodInfo method = typeof(ItemTooltipUI).GetMethod(
                "EnsureTopmostCanvas",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(method, "ItemTooltipUI.EnsureTopmostCanvas was renamed or removed.");
            method.Invoke(tooltip, null);

            Canvas canvas = root.GetComponent<Canvas>();
            Assert.NotNull(canvas, "The tooltip needs its own nested Canvas.");
            Assert.IsTrue(canvas.overrideSorting, "The tooltip Canvas must override parent sorting.");
            Assert.Greater(canvas.sortingOrder, 220, "The tooltip must render above modal UI canvases.");
        }

        private static string InvokeBodyBuilder(ItemData item, ItemData comparisonTarget)
        {
            MethodInfo method = typeof(ItemTooltipUI).GetMethod(
                "BuildItemBody",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method, "ItemTooltipUI.BuildItemBody was renamed or removed.");
            return (string)method.Invoke(null, new object[] { item, comparisonTarget });
        }

    }
}
