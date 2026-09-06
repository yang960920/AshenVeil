using System;
using System.Linq;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.Save;
using AshenVeil.World;
using UnityEngine;

namespace AshenVeil.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerAshenImprints : MonoBehaviour
    {
        [SerializeField] private AshenImprintCatalog catalog;
        private Inventory.Inventory bag;
        private Equipment equipment;
        private PlayerRunes runes;
        private PlayerStats stats;
        private PlayerProgression progression;
        private SaveRegistry registry;
        private SaveSystem save;
        private string owner;
        private bool active;
        public AshenImprintModel Model { get; private set; }
        public AshenImprintCatalog Catalog => catalog;
        public event Action OnChanged;
        public bool Ready => active && owner == (ActiveCharacter.CurrentId ?? "") && Model != null;
        public bool RoarHeirActive => Ready && GetActiveRoarHeir() != null;

        private AshenImprintDefinition GetActiveRoarHeir()
        {
            if (!Ready || !isActiveAndEnabled || equipment == null) return null;
            foreach (var d in catalog.Definitions)
                if (d.rewardKind == ImprintRewardKind.RoarHeir && Model.IsRewardClaimed(d.id)
                    && d.equipmentSet != null && d.equipmentSet.Members.Count == 6
                    && equipment.Set.CountSetPieces(d.equipmentSet) == 6) return d;
            return null;
        }
        public float GetShoutHealPercent(AshenVeil.Skills.SkillData skill)
        {
            var d = GetActiveRoarHeir();
            return d != null && skill != null && d.equipmentSet.ShoutSkill == skill
                ? Mathf.Clamp(d.shoutHealPercent, 0, 100) : 0;
        }

        private void Awake()
        {
            if (catalog == null) catalog = Resources.Load<AshenImprintCatalog>("AshenImprints");
            bag = GetComponent<Inventory.Inventory>(); equipment = GetComponent<Equipment>();
            runes = GetComponent<PlayerRunes>(); stats = GetComponent<PlayerStats>();
            progression = GetComponent<PlayerProgression>();
            if (GetComponent<RoarHeirVfx>() == null) gameObject.AddComponent<RoarHeirVfx>();
            if (GetComponent<AshenRoarHaloVfx>() == null) gameObject.AddComponent<AshenRoarHaloVfx>();
        }
        private void OnEnable()
        {
            if (active && owner != (ActiveCharacter.CurrentId ?? "")) Suspend();
            if (bag != null) bag.OnItemAdded += AcquiredEquipment;
            if (runes != null) runes.OnRuneAcquired += AcquiredRune;
            if (equipment != null) equipment.OnChanged += Changed;
            KillEvents.OnClassifiedEnemyKilled += Killed;
            DungeonProgress.OnBossFirstCleared += ClearedBoss;
            ActiveCharacter.OnChanged += Suspend;
            OnChanged?.Invoke();
        }
        private void OnDisable()
        {
            if (bag != null) bag.OnItemAdded -= AcquiredEquipment;
            if (runes != null) runes.OnRuneAcquired -= AcquiredRune;
            if (equipment != null) equipment.OnChanged -= Changed;
            KillEvents.OnClassifiedEnemyKilled -= Killed;
            DungeonProgress.OnBossFirstCleared -= ClearedBoss;
            ActiveCharacter.OnChanged -= Suspend;
            OnChanged?.Invoke(); // hide earned presentation if this owner component is disabled
        }
        public void Suspend()
        {
            active = false;
            if (Model != null)
            {
                Model.OnChanged -= Changed;
                Model.OnBonusesChanged -= RebuildBonuses;
            }
            Model = null;
            stats?.SetImprintSource(null);
            OnChanged?.Invoke();
        }
        public void Restore(AshenImprintState state, System.Collections.Generic.IEnumerable<string> clearedBosses,
            SaveRegistry registry, SaveSystem save)
        {
            Suspend();
            this.registry = registry; this.save = save;
            owner = ActiveCharacter.CurrentId ?? "";
            if (catalog == null || catalog.Definitions.Count == 0) return;
            Model = new AshenImprintModel(catalog.Definitions, state);
            var ownedItems = bag != null ? bag.Items.Where(i => i != null).Select(i => i.ItemId).ToList()
                : new System.Collections.Generic.List<string>();
            if (equipment != null)
                foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
                {
                    ItemData item = equipment.Get(slot);
                    if (item != null) ownedItems.Add(item.ItemId);
                }
            var runeIds = runes != null ? runes.OwnedForSave.Where(r => r.count > 0 && registry != null
                    && registry.FindRune(r.runeId) != null).Select(r => r.runeId)
                : Enumerable.Empty<string>();
            Model.Migrate(ownedItems, runeIds, clearedBosses);
            Model.OnChanged += Changed;
            Model.OnBonusesChanged += RebuildBonuses;
            active = true;
            RebuildBonuses();
            OnChanged?.Invoke();
        }
        private void Changed() => OnChanged?.Invoke();
        private void RebuildBonuses() => stats?.SetImprintSource(Ready ? Model.Bonuses() : null);
        private void Killed(EnemyData data, PlayerProgression receiver, ulong receipt)
        {
            if (Ready && receiver == progression) Model.RecordKill(data, receipt);
        }
        private void AcquiredEquipment(ItemData item)
        {
            if (Ready && item != null) Model.RecordEquipment(item.ItemId);
        }
        private void AcquiredRune(SkillRuneData rune)
        {
            if (Ready && rune != null) Model.RecordRune(rune.RuneId);
        }
        private void ClearedBoss(string id) { if (Ready) Model.RecordBoss(id); }
        public ItemData RewardItem => registry != null && Model != null ? registry.FindItem(Model.RewardItemId) : null;
        public ImprintClaimResult ClaimImprint(string id)
        {
            if (!Ready || save == null || !save.CanSaveCurrentSession) return ImprintClaimResult.NoSession;
            return Model.TryClaimImprint(id, save.TrySaveNow);
        }
        public ImprintClaimResult Claim(out ItemData received)
        {
            received = null;
            if (!Ready || save == null || !save.CanSaveCurrentSession) return ImprintClaimResult.NoSession;
            // Legacy QA uses its class key as a stable fallback; normal gameplay uses a random
            // 32-hex character id. No account-wide state is consulted or created.
            var player = GetComponent<PlayerController>();
            string scope = string.IsNullOrEmpty(owner) ? "legacy|" + player?.CurrentClass?.ClassNameKey : owner;
            return Model.TryClaim(bag?.Model, registry?.Items, scope, save.TrySaveNow, out received);
        }
    }
}
