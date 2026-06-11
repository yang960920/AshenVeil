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
        [Tooltip("Slot background image. Tinted with the item's rarity color, or the empty color when vacant.")]
        [SerializeField] private Image background;

        [Tooltip("Icon image shown when the item has icon art. Hidden for items without an icon (early dev assets).")]
        [SerializeField] private Image icon;

        [Tooltip("Optional small label (used for equipment slot names). May be left empty for bag slots.")]
        [SerializeField] private TMP_Text label;

        [Tooltip("Background tint for an empty slot.")]
        [SerializeField] private Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        private ItemData item;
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
                background.color = item != null ? RarityColors.Get(item.Rarity) : emptyColor;
            }

            if (icon != null)
            {
                icon.sprite = item != null ? item.Icon : null;
                icon.enabled = item != null && item.Icon != null;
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
            onHoverEnter?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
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
