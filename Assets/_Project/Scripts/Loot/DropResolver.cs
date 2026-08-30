using System;
using System.Collections.Generic;
using AshenVeil.Items;
using AshenVeil.Runes;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Stateless drop math over DropProfileData with an INJECTED System.Random, so fixed-seed
    /// EditMode tests can verify distributions (elite Rare/Relic expectation above normals,
    /// boss guarantees) across tens of thousands of rolls. Rarity choice and item choice are
    /// deliberately separate steps per the plan. UnityEngine.Random is never used here.
    /// Runtime wiring (LootDropper.Configure / EnemyData profile injection) lands in stage 4.
    /// </summary>
    public static class DropResolver
    {
        /// <summary>True when this kill passes the equipment gate.</summary>
        public static bool RollEquipmentGate(DropProfileData profile, Random rng)
        {
            return profile != null && rng != null && rng.NextDouble() < profile.EquipmentDropChance;
        }

        /// <summary>True when this kill passes the hidden-rune gate (independent of equipment).</summary>
        public static bool RollRuneGate(DropProfileData profile, Random rng)
        {
            return profile != null && rng != null && rng.NextDouble() < profile.RuneDropChance;
        }

        /// <summary>
        /// Picks a rarity by the profile's weight row. Returns false when the profile is null,
        /// rng is null, or every weight is zero.
        /// </summary>
        public static bool TryRollRarity(DropProfileData profile, Random rng, out ItemRarity rarity)
        {
            rarity = ItemRarity.Common;
            if (profile == null || rng == null)
            {
                return false;
            }

            int total = profile.TotalRarityWeight;
            if (total <= 0)
            {
                return false;
            }

            int pick = rng.Next(0, total);
            int running = 0;
            for (ItemRarity tier = ItemRarity.Common; tier <= ItemRarity.Relic; tier++)
            {
                running += profile.RarityWeight(tier);
                if (pick < running)
                {
                    rarity = tier;
                    return true;
                }
            }
            return false; // unreachable in normal flow; defensive
        }

        /// <summary>
        /// Uniform pick among pool items of the rolled rarity. When that tier has no items the
        /// search steps DOWN one rarity at a time (a Relic roll on a Relic-less pool still
        /// yields the best available item instead of nothing); null only for an empty pool.
        /// </summary>
        public static ItemData PickItemOfRarity(IReadOnlyList<ItemData> pool, ItemRarity rarity, Random rng)
        {
            if (pool == null || pool.Count == 0 || rng == null)
            {
                return null;
            }

            for (int tier = (int)rarity; tier >= (int)ItemRarity.Common; tier--)
            {
                ItemData picked = PickUniform(pool, (ItemRarity)tier, rng);
                if (picked != null)
                {
                    return picked;
                }
            }

            // Nothing at or below the rolled tier: fall back to any item so the gate win is kept.
            int index = rng.Next(0, pool.Count);
            return pool[index];
        }

        /// <summary>Uniform pick over the whole rune pool. Null when the pool is empty.</summary>
        public static SkillRuneData PickRune(IReadOnlyList<SkillRuneData> pool, Random rng)
        {
            if (pool == null || pool.Count == 0 || rng == null)
            {
                return null;
            }
            return pool[rng.Next(0, pool.Count)];
        }

        private static ItemData PickUniform(IReadOnlyList<ItemData> pool, ItemRarity rarity, Random rng)
        {
            int matches = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null && pool[i].Rarity == rarity)
                {
                    matches++;
                }
            }
            if (matches == 0)
            {
                return null;
            }

            int pick = rng.Next(0, matches);
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null && pool[i].Rarity == rarity)
                {
                    if (pick == 0)
                    {
                        return pool[i];
                    }
                    pick--;
                }
            }
            return null; // unreachable; defensive
        }
    }
}
