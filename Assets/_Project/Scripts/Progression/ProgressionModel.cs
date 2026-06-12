using System;

namespace AshenVeil.Progression
{
    /// <summary>
    /// Plain C# level/XP/skill-point model. Levels start at 1; XP gained past a threshold rolls
    /// into the next level; each level-up grants skill points. XP gained at max level is discarded.
    /// Unity-free so it can be exercised from EditMode tests and save data; use the
    /// PlayerProgression MonoBehaviour to attach it to the Player.
    /// </summary>
    public class ProgressionModel
    {
        private readonly int maxLevel;
        private readonly int baseXpToNext;
        private readonly int xpGrowthPerLevel;
        private readonly int skillPointsPerLevel;

        /// <summary>Current level, starting at 1.</summary>
        public int Level { get; private set; } = 1;

        /// <summary>XP accumulated inside the current level (0 at max level).</summary>
        public int XpIntoLevel { get; private set; }

        /// <summary>Unspent skill points.</summary>
        public int SkillPoints { get; private set; }

        /// <summary>Raised after any XP/level/point change.</summary>
        public event Action OnChanged;

        /// <summary>Raised once per level gained, with the new level value.</summary>
        public event Action<int> OnLevelUp;

        public ProgressionModel(int maxLevel, int baseXpToNext, int xpGrowthPerLevel, int skillPointsPerLevel)
        {
            this.maxLevel = Math.Max(1, maxLevel);
            this.baseXpToNext = Math.Max(1, baseXpToNext);
            this.xpGrowthPerLevel = Math.Max(0, xpGrowthPerLevel);
            this.skillPointsPerLevel = Math.Max(0, skillPointsPerLevel);
        }

        public int MaxLevel => maxLevel;
        public bool IsMaxLevel => Level >= maxLevel;

        /// <summary>XP required to advance FROM the given level to the next one.</summary>
        public int XpToNext(int level)
        {
            return baseXpToNext + xpGrowthPerLevel * (Math.Max(1, level) - 1);
        }

        /// <summary>Adds XP, resolving any number of level-ups in one call. Non-positive amounts are ignored.</summary>
        public void AddXp(int amount)
        {
            if (amount <= 0 || IsMaxLevel)
            {
                return;
            }

            XpIntoLevel += amount;
            while (!IsMaxLevel && XpIntoLevel >= XpToNext(Level))
            {
                XpIntoLevel -= XpToNext(Level);
                Level++;
                SkillPoints += skillPointsPerLevel;
                OnLevelUp?.Invoke(Level);
            }

            if (IsMaxLevel)
            {
                // Overflow XP at the cap is discarded so the bar reads "full" rather than mid-fill.
                XpIntoLevel = 0;
            }

            OnChanged?.Invoke();
        }

        /// <summary>
        /// Restores saved state directly, clamping every value into the valid range for this
        /// curve (level 1..max, XP below the current level's threshold, points >= 0).
        /// Raises OnChanged but NOT OnLevelUp - restoring is not leveling up.
        /// </summary>
        public void LoadState(int level, int xpIntoLevel, int skillPoints)
        {
            Level = Math.Min(Math.Max(1, level), maxLevel);
            XpIntoLevel = IsMaxLevel ? 0 : Math.Max(0, Math.Min(xpIntoLevel, XpToNext(Level) - 1));
            SkillPoints = Math.Max(0, skillPoints);
            OnChanged?.Invoke();
        }

        /// <summary>Spends skill points. Returns false (and changes nothing) when not affordable.</summary>
        public bool TrySpendSkillPoints(int cost)
        {
            if (cost <= 0 || SkillPoints < cost)
            {
                return false;
            }

            SkillPoints -= cost;
            OnChanged?.Invoke();
            return true;
        }
    }
}
