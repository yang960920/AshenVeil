using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Passives;

namespace AshenVeil.Progression
{
    public enum ImprintClaimResult { Success, Locked, AlreadyClaimed, Busy, BagFull, NoPool, SaveFailed, NoSession }

    /// <summary>One character's permanent ledger. No static progress and no polling.</summary>
    public sealed class AshenImprintModel
    {
        private readonly IReadOnlyList<AshenImprintDefinition> definitions;
        private readonly HashSet<ulong> killReceipts = new HashSet<ulong>();
        private HashSet<string> equipment, runes, bosses, completed;
        private readonly HashSet<string> claimedImprints;
        private string stagedImprintClaim;
        private AshenImprintState state;
        private bool claiming;
        public event Action OnChanged;
        public event Action OnBonusesChanged;
        public bool Claimed => state.rewardClaimed;
        public string RewardItemId => state.pendingRelicId;
        public int CompletedCount => definitions.Count(d => completed.Contains(d.id));
        public bool CanClaim => !claiming && !Claimed && CompletedCount >= 3;

        public AshenImprintModel(IReadOnlyList<AshenImprintDefinition> definitions, AshenImprintState saved = null)
        {
            this.definitions = definitions ?? Array.Empty<AshenImprintDefinition>();
            state = saved?.Clone() ?? new AshenImprintState();
            equipment = Set(state.equipmentIds); runes = Set(state.runeIds); bosses = Set(state.bossIds);
            completed = Set(state.completedIds);
            claimedImprints = Set(state.claimedImprintIds);
            state.normalKills = Math.Max(0, state.normalKills);
            state.specificEnemyKills = Math.Max(0, state.specificEnemyKills);
            state.eliteKills = Math.Max(0, state.eliteKills);
            Evaluate();
        }

        private static HashSet<string> Set(IEnumerable<string> ids) => new HashSet<string>(
            (ids ?? Array.Empty<string>()).Where(id => !string.IsNullOrWhiteSpace(id)), StringComparer.Ordinal);
        public bool IsComplete(string id) => completed.Contains(id);
        public bool IsRewardClaimed(string id) => IsComplete(id) && claimedImprints.Contains(id);
        public bool CanClaimImprint(string id) => !claiming && IsComplete(id) && !IsRewardClaimed(id)
            && definitions.Any(d => d.id == id && d.rewardKind != ImprintRewardKind.AutomaticPassive);
        public int Progress(AshenImprintDefinition d)
        {
            int value;
            switch (d.condition)
            {
                case ImprintCondition.NormalKills: value = state.normalKills; break;
                case ImprintCondition.SpecificEnemyKills: value = state.specificEnemyKills; break;
                case ImprintCondition.EliteKills: value = state.eliteKills; break;
                case ImprintCondition.EquipmentTypes: value = equipment.Count; break;
                case ImprintCondition.RuneTypes: value = runes.Count; break;
                case ImprintCondition.EquipmentSetTypes:
                    value = d.equipmentSet == null ? 0 : d.equipmentSet.Members
                        .Where(i => i != null && !string.IsNullOrWhiteSpace(i.ItemId))
                        .Select(i => i.ItemId).Distinct(StringComparer.Ordinal).Count(equipment.Contains);
                    break;
                default: value = bosses.Contains(d.bossId ?? "") ? 1 : 0; break;
            }
            return IsComplete(d.id) ? d.target : Math.Min(value, Math.Max(1, d.target));
        }
        public List<PassiveStatModifier> Bonuses() => definitions.Where(d => completed.Contains(d.id)
                && d.rewardKind == ImprintRewardKind.AutomaticPassive)
            .Select(d => new PassiveStatModifier(d.bonus.StatType, d.bonusOperation, d.bonus.Value)).ToList();

        public void RecordKill(EnemyData enemy, ulong receipt)
        {
            if (enemy == null || receipt == 0) return;
            bool general = definitions.Any(d => !IsComplete(d.id) && d.condition ==
                (enemy.IsElite ? ImprintCondition.EliteKills : ImprintCondition.NormalKills));
            bool specific = definitions.Any(d => !IsComplete(d.id) &&
                d.condition == ImprintCondition.SpecificEnemyKills && d.enemy == enemy);
            // Retain receipts only for kills that can still advance a condition. Memory is
            // bounded by the configured kill goals, even across an arbitrarily long session.
            if ((!general && !specific) || !killReceipts.Add(receipt)) return;
            if (general && enemy.IsElite) state.eliteKills = Increment(state.eliteKills);
            else if (general) state.normalKills = Increment(state.normalKills);
            if (specific)
                state.specificEnemyKills = Increment(state.specificEnemyKills);
            Changed();
        }
        private static int Increment(int count) => count == int.MaxValue ? count : count + 1;
        public void RecordEquipment(string id) { if (!string.IsNullOrWhiteSpace(id) && equipment.Add(id)) Changed(); }
        public void RecordRune(string id) { if (!string.IsNullOrWhiteSpace(id) && runes.Add(id)) Changed(); }
        public void RecordBoss(string id) { if (!string.IsNullOrWhiteSpace(id) && bosses.Add(id)) Changed(); }

        public void Migrate(IEnumerable<string> wornAndOwned, IEnumerable<string> ownedRunes, IEnumerable<string> clearedBosses)
        {
            if (state.migrationVersion >= 1) return;
            equipment.UnionWith(Set(wornAndOwned)); runes.UnionWith(Set(ownedRunes)); bosses.UnionWith(Set(clearedBosses));
            // No reliable historical kill totals exist. Never infer them from XP or level.
            state.migrationVersion = 1;
            Changed();
        }

        private bool Evaluate()
        {
            bool changed = false;
            foreach (AshenImprintDefinition definition in definitions)
                if (Progress(definition) >= Math.Max(1, definition.target)) changed |= completed.Add(definition.id);
            return changed;
        }
        private void Changed()
        {
            if (Evaluate()) OnBonusesChanged?.Invoke();
            OnChanged?.Invoke();
        }
        public AshenImprintState Snapshot()
        {
            AshenImprintState result = state.Clone();
            result.equipmentIds = equipment.OrderBy(id => id, StringComparer.Ordinal).ToList();
            result.runeIds = runes.OrderBy(id => id, StringComparer.Ordinal).ToList();
            result.bossIds = bosses.OrderBy(id => id, StringComparer.Ordinal).ToList();
            result.completedIds = completed.OrderBy(id => id, StringComparer.Ordinal).ToList();
            result.claimedImprintIds = claimedImprints.OrderBy(id => id, StringComparer.Ordinal).ToList();
            if (stagedImprintClaim != null) result.claimedImprintIds.Add(stagedImprintClaim);
            return result;
        }

        public ImprintClaimResult TryClaimImprint(string id, Func<bool> save)
        {
            if (claiming) return ImprintClaimResult.Busy;
            if (IsRewardClaimed(id)) return ImprintClaimResult.AlreadyClaimed;
            if (!CanClaimImprint(id)) return ImprintClaimResult.Locked;
            if (save == null) return ImprintClaimResult.NoSession;
            claiming = true;
            stagedImprintClaim = id;
            try
            {
                // Snapshot includes the staged claim, but gameplay observes only committed
                // claims. A failed/throwing save never enables healing or presentation.
                try { if (!save()) return ImprintClaimResult.SaveFailed; }
                catch (Exception) { return ImprintClaimResult.SaveFailed; }
                claimedImprints.Add(id);
                stagedImprintClaim = null;
                OnChanged?.Invoke();
                return ImprintClaimResult.Success;
            }
            finally { stagedImprintClaim = null; claiming = false; }
        }

        public ImprintClaimResult TryClaim(InventoryModel bag, IEnumerable<ItemData> registeredItems,
            string characterScope, Func<bool> save, out ItemData received)
        {
            received = null;
            if (claiming) return ImprintClaimResult.Busy;
            if (Claimed) return ImprintClaimResult.AlreadyClaimed;
            if (CompletedCount < 3) return ImprintClaimResult.Locked;
            if (bag == null || bag.IsFull) return ImprintClaimResult.BagFull;
            if (save == null || string.IsNullOrEmpty(characterScope)) return ImprintClaimResult.NoSession;
            claiming = true;
            try
            {
                ItemData[] pool = (registeredItems ?? Array.Empty<ItemData>())
                    .Where(i => i != null && i.Rarity == ItemRarity.Relic && !string.IsNullOrWhiteSpace(i.ItemId)
                        && Enum.IsDefined(typeof(EquipmentSlot), i.EquipmentSlot))
                    .GroupBy(i => i.ItemId, StringComparer.Ordinal).Select(g => g.First())
                    .OrderBy(i => i.ItemId, StringComparer.Ordinal).ToArray();
                if (pool.Length == 0) return ImprintClaimResult.NoPool;
                if (string.IsNullOrEmpty(state.pendingRelicId))
                {
                    // A character's random identity supplies a repeatable random ticket even
                    // if the FIRST reservation write fails and the application is restarted.
                    state.pendingRelicId = pool[StableUniformIndex(characterScope, pool.Length)].ItemId;
                    OnChanged?.Invoke();
                }
                ItemData item = pool.FirstOrDefault(i => i.ItemId == state.pendingRelicId);
                if (item == null) return ImprintClaimResult.NoPool; // never re-roll a removed result
                try { if (!save()) return ImprintClaimResult.SaveFailed; } // durable reservation first
                catch (Exception) { return ImprintClaimResult.SaveFailed; }
                AshenImprintState before = Snapshot();
                state.rewardClaimed = true;
                equipment.Add(item.ItemId);
                bool newBonus = Evaluate();
                // Stage the bag entry silently. The atomic snapshot contains BOTH item and
                // claimed flag; observers only see acquisition after the write has committed.
                if (!bag.TryAddTransactional(item, save))
                {
                    state = before; equipment = Set(before.equipmentIds); completed = Set(before.completedIds);
                    return ImprintClaimResult.SaveFailed;
                }
                received = item;
                if (newBonus) OnBonusesChanged?.Invoke();
                OnChanged?.Invoke();
                return ImprintClaimResult.Success;
            }
            finally { claiming = false; }
        }

        public static int StableUniformIndex(string scope, int count)
        {
            if (count <= 0) throw new ArgumentOutOfRangeException(nameof(count));
            using (SHA256 hash = SHA256.Create())
            {
                ulong range = 1UL << 32;
                ulong limit = range - range % (uint)count;
                for (int nonce = 0; ; nonce++)
                {
                    byte[] bytes = hash.ComputeHash(Encoding.UTF8.GetBytes("AshenVeil.imprint.relic.v1|" + scope + "|" + nonce));
                    uint value = (uint)bytes[0] | ((uint)bytes[1] << 8) | ((uint)bytes[2] << 16) | ((uint)bytes[3] << 24);
                    if (value < limit) return (int)(value % (uint)count);
                }
            }
        }
    }
}
