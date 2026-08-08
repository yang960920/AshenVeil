using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// One clickable slot in the inventory grid or the equipment panel.
    /// Attach to: ItemSlot.prefab under Assets/_Project/Prefabs/UI/ (created by AshenVeil > Setup > Build Gameplay HUD).
    /// Panels instantiate this prefab at runtime, call Bind once, then SetItem on every refresh.
    /// </summary>
    public class ItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Tooltip("Slot background image. Stays the dark well fill; rarity is shown by the border outline (design system 2026-08-08), not by tinting the whole slot.")]
        [SerializeField] private Image background;

        [Tooltip("Icon image shown when the item has icon art. Hidden for items without an icon (early dev assets).")]
        [SerializeField] private Image icon;

        [Tooltip("Optional small label (used for equipment slot names). May be left empty for bag slots.")]
        [SerializeField] private TMP_Text label;

        [Tooltip("Background fill for the slot (design well fill). Kept for both empty and filled slots.")]
        [SerializeField] private Color emptyColor = new Color32(0x14, 0x12, 0x10, 0xFF);

        [Tooltip("Border outline on the background. Colored by rarity (or the soft frame line when empty) and brightened on hover. Auto-found on the background when left empty (wired by Apply UI Theme).")]
        [SerializeField] private Outline rarityOutline;

        private ItemData item;
        private bool hovered;
        private Action<ItemSlotUI> onRightClick;
        private Action<ItemSlotUI> onShiftRightClick;
        private Action<ItemSlotUI> onHoverEnter;
        private Action<ItemSlotUI> onHoverExit;

        /// <summary>Item currently shown, or null for an empty slot.</summary>
        public ItemData Item => item;

        /// <summary>
        /// Wires the owning panel's callbacks. Call once right after Instantiate.
        /// When shiftRightClick is null (equipment panel), Shift+Right-click falls back to rightClick.
        /// </summary>
        public void Bind(Action<ItemSlotUI> rightClick, Action<ItemSlotUI> hoverEnter, Action<ItemSlotUI> hoverExit,
            Action<ItemSlotUI> shiftRightClick = null)
        {
            onRightClick = rightClick;
            onShiftRightClick = shiftRightClick;
            onHoverEnter = hoverEnter;
            onHoverExit = hoverExit;
        }

        /// <summary>Shows the item, or empties the slot when null. The label is left untouched.</summary>
        public void SetItem(ItemData newItem)
        {
            item = newItem;

            if (background != null)
            {
                background.color = emptyColor;
            }

            if (icon != null)
            {
                icon.sprite = item != null ? item.Icon : null;
                icon.enabled = item != null && item.Icon != null;
            }

            RefreshBorder();
        }

        /// <summary>
        /// Rarity border (design rule: border color + marker, never whole-slot tint). Hover
        /// brightens the border to the rarity's text color so the pointed slot always reads.
        /// </summary>
        private void RefreshBorder()
        {
            if (rarityOutline == null)
            {
                rarityOutline = background != null ? background.GetComponent<Outline>() : GetComponent<Outline>();
                if (rarityOutline == null)
                {
                    return;
                }
            }

            if (item != null)
            {
                rarityOutline.effectColor = hovered ? RarityColors.Get(item.Rarity) : RarityColors.GetBorder(item.Rarity);
            }
            else
            {
                rarityOutline.effectColor = hovered
                    ? (Color)new Color32(0x6E, 0x66, 0x5C, 0xFF)
                    : (Color)new Color32(0x37, 0x30, 0x2A, 0xFF);
            }
        }

        /// <summary>Sets the optional label (e.g. the equipment slot name).</summary>
        public void SetLabel(string text)
        {
            if (label != null)
            {
                label.text = text;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            RefreshBorder();
            onHoverEnter?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            RefreshBorder();
            onHoverExit?.Invoke(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            bool shiftHeld = keyboard != null && keyboard.shiftKey.isPressed;
            if (shiftHeld && onShiftRightClick != null)
            {
                onShiftRightClick.Invoke(this);
            }
            else
            {
                onRightClick?.Invoke(this);
            }
        }
    }
}
