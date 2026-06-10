using UnityEngine;

namespace AshenVeil.Progression
{
    /// <summary>
    /// Tuning data for the demo level-up system (XP curve, points, per-level stat growth).
    /// Create instances via Create > AshenVeil > Progression Data and save them under
    /// Assets/_Project/ScriptableObjects/Balance/.
    /// </summary>
    [CreateAssetMenu(fileName = "Progression_", menuName = "AshenVeil/Progression Data", order = 3)]
    public class ProgressionData : ScriptableObject
    {
        [Header("Level Curve")]
        [Tooltip("Level cap for the demo. The XP bar reads full at this level.")]
        [SerializeField] private int maxLevel = 8;

        [Tooltip("XP required to go from level 1 to level 2.")]
        [SerializeField] private int baseXpToNext = 20;

        [Tooltip("Extra XP required per level: XPToNext(L) = baseXpToNext + xpGrowthPerLevel * (L - 1).")]
        [SerializeField] private int xpGrowthPerLevel = 10;

        [Header("Rewards Per Level")]
        [Tooltip("Skill points granted on each level-up.")]
        [SerializeField] private int skillPointsPerLevel = 1;

        [Tooltip("Flat AttackPower added to the player's base stats per level above 1.")]
        [SerializeField] private float attackPowerPerLevel = 1f;

        [Tooltip("Flat MaxHP added to the player's base stats per level above 1.")]
        [SerializeField] private float maxHealthPerLevel = 8f;

        public int MaxLevel => maxLevel;
        public int BaseXpToNext => baseXpToNext;
        public int XpGrowthPerLevel => xpGrowthPerLevel;
        public int SkillPointsPerLevel => skillPointsPerLevel;
        public float AttackPowerPerLevel => attackPowerPerLevel;
        public float MaxHealthPerLevel => maxHealthPerLevel;

        /// <summary>Builds a fresh runtime model from this tuning data.</summary>
        public ProgressionModel CreateModel()
        {
            return new ProgressionModel(maxLevel, baseXpToNext, xpGrowthPerLevel, skillPointsPerLevel);
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            maxLevel = Mathf.Max(1, maxLevel);
            baseXpToNext = Mathf.Max(1, baseXpToNext);
            xpGrowthPerLevel = Mathf.Max(0, xpGrowthPerLevel);
            skillPointsPerLevel = Mathf.Max(0, skillPointsPerLevel);
            attackPowerPerLevel = Mathf.Max(0f, attackPowerPerLevel);
            maxHealthPerLevel = Mathf.Max(0f, maxHealthPerLevel);
        }
    }
}
