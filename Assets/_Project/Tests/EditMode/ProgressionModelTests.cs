using NUnit.Framework;
using AshenVeil.Progression;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the level/XP/skill-point model: curve, carry-over, cap, and point spending.</summary>
    public class ProgressionModelTests
    {
        private static ProgressionModel NewModel(int maxLevel = 8)
        {
            // Demo tuning: 20 base XP, +10 per level, 1 point per level-up.
            return new ProgressionModel(maxLevel, 20, 10, 1);
        }

        [Test]
        public void XpToNext_FollowsLinearCurve()
        {
            ProgressionModel model = NewModel();
            Assert.AreEqual(20, model.XpToNext(1));
            Assert.AreEqual(30, model.XpToNext(2));
            Assert.AreEqual(40, model.XpToNext(3));
        }

        [Test]
        public void AddXp_BelowThreshold_DoesNotLevel()
        {
            ProgressionModel model = NewModel();
            model.AddXp(19);
            Assert.AreEqual(1, model.Level);
            Assert.AreEqual(19, model.XpIntoLevel);
            Assert.AreEqual(0, model.SkillPoints);
        }

        [Test]
        public void AddXp_LevelsUpAndCarriesRemainder()
        {
            ProgressionModel model = NewModel();
            model.AddXp(25);
            Assert.AreEqual(2, model.Level);
            Assert.AreEqual(5, model.XpIntoLevel);
            Assert.AreEqual(1, model.SkillPoints);
        }

        [Test]
        public void AddXp_ResolvesMultipleLevelsInOneCall()
        {
            ProgressionModel model = NewModel();
            // 20 (1->2) + 30 (2->3) + 10 leftover = 60.
            model.AddXp(60);
            Assert.AreEqual(3, model.Level);
            Assert.AreEqual(10, model.XpIntoLevel);
            Assert.AreEqual(2, model.SkillPoints);
        }

        [Test]
        public void OnLevelUp_FiresOncePerLevelGained()
        {
            ProgressionModel model = NewModel();
            int events = 0;
            model.OnLevelUp += _ => events++;
            model.AddXp(60);
            Assert.AreEqual(2, events);
        }

        [Test]
        public void AddXp_AtMaxLevel_IsIgnoredAndOverflowIsDiscarded()
        {
            ProgressionModel model = NewModel(maxLevel: 2);
            model.AddXp(500);
            Assert.AreEqual(2, model.Level);
            Assert.AreEqual(0, model.XpIntoLevel);

            model.AddXp(100);
            Assert.AreEqual(2, model.Level);
            Assert.AreEqual(0, model.XpIntoLevel);
        }

        [Test]
        public void AddXp_NonPositive_IsIgnored()
        {
            ProgressionModel model = NewModel();
            model.AddXp(0);
            model.AddXp(-5);
            Assert.AreEqual(1, model.Level);
            Assert.AreEqual(0, model.XpIntoLevel);
        }

        [Test]
        public void TrySpendSkillPoints_SucceedsWhenAffordable_FailsOtherwise()
        {
            ProgressionModel model = NewModel();
            model.AddXp(25); // 1 point

            Assert.IsFalse(model.TrySpendSkillPoints(2));
            Assert.AreEqual(1, model.SkillPoints);

            Assert.IsTrue(model.TrySpendSkillPoints(1));
            Assert.AreEqual(0, model.SkillPoints);

            Assert.IsFalse(model.TrySpendSkillPoints(1));
        }
    }
}
