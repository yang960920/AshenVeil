using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// Bag grid: builds one ItemSlotUI per inventory capacity slot, refreshes on inventory changes,
    /// and toggles the character window with the I key. Right-click equips via EquipmentService;
    /// Shift+Right-click drops the item back to the ground via the Player's PlayerItemDropper
    /// (resolved from the Inventory's GameObject at Start, so no extra scene wiring is needed).
    /// Attach to: the CharacterPanel object under the HUD canvas (created by AshenVeil > Setup > Build Gameplay HUD).
    /// This component's GameObject stays active so the toggle key keeps working; only panelRoot is hidden.
    /// </summary>
    public class InventoryPanelUI : MonoBehaviour
    {
        [Tooltip("Player's Inventory. Drag the Player scene instance here.")]
        [SerializeField] private Inventory.Inventory inventory;

        [Tooltip("Player's Equipment, used for the tooltip's equipped-item comparison. Drag the Player scene instance here.")]
        [SerializeField] private Inventory.Equipment equipment;

        [Tooltip("Player's EquipmentService, executes the right-click equip. Drag the Player scene instance here.")]
        [SerializeField] private Inventory.EquipmentService equipmentService;

        [Tooltip("Slot widget prefab instantiated once per bag slot. Assign ItemSlot.prefab.")]
        [SerializeField] private ItemSlotUI slotPrefab;

        [Tooltip("Parent with the GridLayoutGroup that arranges the bag slots.")]
        [SerializeField] private Transform gridParent;

        [Tooltip("Window root shown/hidden by the toggle key. Contains both the bag grid and the equipment panel.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Panel title. Filled from UiTextSource at Start so the string stays extractable for localization.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Ghost close button in the window corner (design layout 2026-08-08). Optional - the I key still closes. Wired by Build Inventory Window Layout.")]
        [SerializeField] private Button closeButton;

        [Tooltip("BAG section heading. Optional; filled from UiTextSource. Wired by Build Inventory Window Layout.")]
        [SerializeField] private TMP_Text bagTitleText;

        [Tooltip("Bag usage counter next to the BAG heading (e.g. 9 / 24). Optional. Wired by Build Inventory Window Layout.")]
        [SerializeField] private TMP_Text bagCounterText;

        [Tooltip("Footer input hints line. Optional; filled from UiTextSource. Wired by Build Inventory Window Layout.")]
        [SerializeField] private TMP_Text hintsText;

        private readonly List<ItemSlotUI> slots = new List<ItemSlotUI>();
        private Loot.PlayerItemDropper itemDropper;
        private AshenImprintPanelUI imprints;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }

            // Lives on the same GameObject as the Inventory (Player), so no inspector field is needed.
            if (inventory != null)
            {
                itemDropper = inventory.GetComponent<Loot.PlayerItemDropper>();
            }

            BuildSlots();

            if (inventory != null)
            {
                inventory.OnChanged += Refresh;
            }
            Refresh();

            imprints = AshenImprintPanelUI.Install(this, inventory, panelRoot, titleText != null ? titleText.font : null, slotPrefab);

            // The window starts closed; the I key opens it.
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
            if (inventory != null)
            {
                inventory.OnChanged -= Refresh;
            }
        }

        /// <summary>
        /// (Re)applies the static title. Called at Start and again whenever localization
        /// finishes initializing or the selected locale changes.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.inventory.title");
            }
            if (bagTitleText != null)
            {
                bagTitleText.text = UiTextSource.Get("ui.inventory.bag_heading");
            }
            if (hintsText != null)
            {
                hintsText.text = UiTextSource.Get("ui.inventory.hints");
            }
        }

        /// <summary>True while the bag/equipment window is visible (PauseMenuUI's ESC close-first pass).</summary>
        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        /// <summary>Closes the window and hides any hovering tooltip (same path as the I-key toggle).</summary>
        public void Close()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            ItemTooltipUI.Hide();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.iKey.wasPressedThisFrame && panelRoot != null)
            {
                if (panelRoot.activeSelf)
                {
                    Close();
                }
                else
                {
                    imprints?.Close();
                    panelRoot.SetActive(true);
                }
            }
        }

        private void BuildSlots()
        {
            if (slotPrefab == null || gridParent == null || inventory == null)
            {
                Debug.LogError("InventoryPanelUI is missing slotPrefab/gridParent/inventory; the bag grid cannot be built.", this);
                return;
            }

            for (int i = 0; i < inventory.Capacity; i++)
            {
                ItemSlotUI slot = Instantiate(slotPrefab, gridParent);
                slot.Bind(HandleRightClick, HandleHoverEnter, HandleHoverExit, HandleShiftRightClick);
                slots.Add(slot);
            }
        }

        private void Refresh()
        {
            if (inventory == null)
            {
                return;
            }

            IReadOnlyList<ItemData> items = inventory.Items;
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].SetItem(i < items.Count ? items[i] : null);
            }

            // Design layout: bag usage counter next to the BAG heading (numbers only, no prose).
            if (bagCounterText != null)
            {
                bagCounterText.text = $"{items.Count} / {inventory.Capacity}";
            }
        }

        private void HandleRightClick(ItemSlotUI slot)
        {
            if (slot.Item == null || equipmentService == null)
            {
                return;
            }

            if (equipmentService.EquipFromInventory(slot.Item))
            {
                // Bag contents shifted, so the hovered slot now shows a different (or no) item.
                ItemTooltipUI.Hide();
            }
        }

        private void HandleShiftRightClick(ItemSlotUI slot)
        {
            if (slot.Item == null || itemDropper == null)
            {
                return;
            }

            if (itemDropper.DropFromBag(slot.Item))
            {
                // Bag contents shifted, so the hovered slot now shows a different (or no) item.
                ItemTooltipUI.Hide();
            }
        }

        private void HandleHoverEnter(ItemSlotUI slot)
        {
            if (slot.Item == null)
            {
                return;
            }

            ItemData equipped = equipment != null ? equipment.Get(slot.Item.EquipmentSlot) : null;
            ItemTooltipUI.Show(slot.Item, equipped);
        }

        private void HandleHoverExit(ItemSlotUI slot)
        {
            ItemTooltipUI.Hide();
        }
    }
}
