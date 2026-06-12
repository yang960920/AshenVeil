using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// Worn-equipment panel: one labeled ItemSlotUI per EquipmentSlot value.
    /// Right-click moves the worn item back into the bag (when there is room).
    /// Attach to: the CharacterPanel object under the HUD canvas, next to InventoryPanelUI
    /// (created by AshenVeil > Setup > Build Gameplay HUD). InventoryPanelUI owns the window toggle.
    /// </summary>
    public class EquipmentPanelUI : MonoBehaviour
    {
        [Tooltip("Player's Equipment. Drag the Player scene instance here.")]
        [SerializeField] private Inventory.Equipment equipment;

        [Tooltip("Player's EquipmentService, executes the right-click unequip. Drag the Player scene instance here.")]
        [SerializeField] private Inventory.EquipmentService equipmentService;

        [Tooltip("Slot widget prefab instantiated once per equipment slot. Assign ItemSlot.prefab.")]
        [SerializeField] private ItemSlotUI slotPrefab;

        [Tooltip("Parent with the GridLayoutGroup that arranges the equipment slots.")]
        [SerializeField] private Transform slotParent;

        [Tooltip("Panel title. Filled from UiTextSource at Start so the string stays extractable for localization.")]
        [SerializeField] private TMP_Text titleText;

        private readonly Dictionary<EquipmentSlot, ItemSlotUI> slots = new Dictionary<EquipmentSlot, ItemSlotUI>();

        private void Start()
        {
            BuildSlots();
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (equipment != null)
            {
                equipment.OnChanged += Refresh;
            }
            Refresh();
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
            if (equipment != null)
            {
                equipment.OnChanged -= Refresh;
            }
        }

        /// <summary>
        /// (Re)applies the static title and the per-slot labels. Called at Start and again
        /// whenever localization finishes initializing or the selected locale changes.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.equipment.title");
            }
            foreach (KeyValuePair<EquipmentSlot, ItemSlotUI> pair in slots)
            {
                pair.Value.SetLabel(UiTextSource.GetSlotName(pair.Key));
            }
        }

        private void BuildSlots()
        {
            if (slotPrefab == null || slotParent == null)
            {
                Debug.LogError("EquipmentPanelUI is missing slotPrefab/slotParent; the equipment slots cannot be built.", this);
                return;
            }

            foreach (EquipmentSlot slotValue in (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot)))
            {
                ItemSlotUI widget = Instantiate(slotPrefab, slotParent);
                widget.SetLabel(UiTextSource.GetSlotName(slotValue));
                // The foreach variable is captured per iteration (C# 5+), so each closure keeps its own slot.
                widget.Bind(
                    _ => HandleRightClick(slotValue),
                    HandleHoverEnter,
                    HandleHoverExit);
                slots[slotValue] = widget;
            }
        }

        private void Refresh()
        {
            if (equipment == null)
            {
                return;
            }

            foreach (KeyValuePair<EquipmentSlot, ItemSlotUI> pair in slots)
            {
                pair.Value.SetItem(equipment.Get(pair.Key));
            }
        }

        private void HandleRightClick(EquipmentSlot slot)
        {
            if (equipmentService == null)
            {
                return;
            }

            if (equipmentService.UnequipToInventory(slot))
            {
                ItemTooltipUI.Hide();
            }
        }

        private void HandleHoverEnter(ItemSlotUI widget)
        {
            if (widget.Item == null)
            {
                return;
            }

            // No comparison section: the hovered item IS the equipped one.
            ItemTooltipUI.Show(widget.Item, null);
        }

        private void HandleHoverExit(ItemSlotUI widget)
        {
            ItemTooltipUI.Hide();
        }
    }
}
