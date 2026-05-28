using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="EquipmentSet"/>.
    /// Attach to: Player.prefab (wired up once equipment UI is implemented).
    /// The runtime equipped dictionary lives in plain C# so it stays out of scene/prefab serialization,
    /// matching the approach used for Health runtime fields.
    /// </summary>
    public class Equipment : MonoBehaviour
    {
        private EquipmentSet set;

        /// <summary>Underlying equipment set. Created lazily on first access.</summary>
        public EquipmentSet Set
        {
            get
            {
                if (set == null)
                {
                    set = new EquipmentSet();
                }
                return set;
            }
        }

        public ItemData Equip(ItemData item) => Set.Equip(item);
        public ItemData Unequip(EquipmentSlot slot) => Set.Unequip(slot);
        public ItemData Get(EquipmentSlot slot) => Set.Get(slot);

        /// <summary>Returns effective stats: a clone of <paramref name="baseStats"/> with every equipped item's modifiers applied.</summary>
        public CombatStats BuildEffectiveStats(CombatStats baseStats) => Set.BuildEffectiveStats(baseStats);
    }
}
