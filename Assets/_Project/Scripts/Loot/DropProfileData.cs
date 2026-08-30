using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Per-monster-tier drop tuning (plan sections 6-7): one gate chance for equipment, a
    /// rarity weight row (rarity choice is separated from item choice so distributions are
    /// testable), and a separate hidden-rune gate. Five assets cover the demo tiers:
    /// EarlyNormal / MidNormal / LateNormal / Elite / Boss.
    /// Values are stage-1 starting numbers; stage 5 rebalances from run statistics.
    /// Generated/updated by AshenVeil > Setup > Build Berserker Runes And Drop Profiles;
    /// saved under Assets/_Project/ScriptableObjects/Balance/DropProfiles/.
    /// </summary>
    [CreateAssetMenu(fileName = "DropProfile_", menuName = "AshenVeil/Drop Profile", order = 8)]
    public class DropProfileData : ScriptableObject
    {
        [Header("Equipment")]
        [Tooltip("Probability (0..1) that a kill drops ANY equipment. Boss uses 1 (guaranteed).")]
        [Range(0f, 1f)]
        [SerializeField] private float equipmentDropChance = 0.01f;

        [Tooltip("Relative weight of a Common result once the gate passes. 0 disables the tier.")]
        [SerializeField] private int weightCommon = 800;

        [Tooltip("Relative weight of a Magic result.")]
        [SerializeField] private int weightMagic = 180;

        [Tooltip("Relative weight of a Rare result.")]
        [SerializeField] private int weightRare = 18;

        [Tooltip("Relative weight of a Relic result (the demo's top rarity - no Legendary enum).")]
        [SerializeField] private int weightRelic = 2;

        [Header("Runes (hidden drops, rolled separately from equipment)")]
        [Tooltip("Probability (0..1) that a kill drops a skill rune. Kept very low on normals.")]
        [Range(0f, 1f)]
        [SerializeField] private float runeDropChance = 0.001f;

        public float EquipmentDropChance => equipmentDropChance;
        public float RuneDropChance => runeDropChance;

        /// <summary>The configured weight for a rarity (0 for anything outside the four tiers).</summary>
        public int RarityWeight(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return weightCommon;
                case ItemRarity.Magic: return weightMagic;
                case ItemRarity.Rare: return weightRare;
                case ItemRarity.Relic: return weightRelic;
                default: return 0;
            }
        }

        /// <summary>Sum of all rarity weights (0 means the profile can never yield equipment).</summary>
        public int TotalRarityWeight => weightCommon + weightMagic + weightRare + weightRelic;

        /// <summary>
        /// Fills every field. Editor builder / test use ONLY - never call from gameplay code.
        /// </summary>
        public void Configure(float newEquipmentDropChance, int common, int magic, int rare, int relic,
            float newRuneDropChance)
        {
            equipmentDropChance = Mathf.Clamp01(newEquipmentDropChance);
            weightCommon = Mathf.Max(0, common);
            weightMagic = Mathf.Max(0, magic);
            weightRare = Mathf.Max(0, rare);
            weightRelic = Mathf.Max(0, relic);
            runeDropChance = Mathf.Clamp01(newRuneDropChance);
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            equipmentDropChance = Mathf.Clamp01(equipmentDropChance);
            runeDropChance = Mathf.Clamp01(runeDropChance);
            weightCommon = Mathf.Max(0, weightCommon);
            weightMagic = Mathf.Max(0, weightMagic);
            weightRare = Mathf.Max(0, weightRare);
            weightRelic = Mathf.Max(0, weightRelic);
        }
    }
}
