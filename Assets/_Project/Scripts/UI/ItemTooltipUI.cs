using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// Hover tooltip for items: name (rarity colored), slot name, stat modifiers, and a comparison
    /// section showing what is currently equipped in the same slot (Docs/07 "Compare equipped item").
    /// Scene singleton with a static API, matching the DamageTextPool pattern.
    /// Attach to: the ItemTooltip object under the HUD canvas (created by AshenVeil > Setup > Build Gameplay HUD).
    /// The component's own GameObject must stay active; only the content child is toggled.
    /// </summary>
    public class ItemTooltipUI : MonoBehaviour
    {
        [Tooltip("Root of the visible tooltip content. Toggled by Show/Hide while this GameObject stays active.")]
        [SerializeField] private GameObject content;

        [Tooltip("Item name text. Colored with the item's rarity color.")]
        [SerializeField] private TMP_Text nameText;

        [Tooltip("Body text: slot name, stat modifiers, and the equipped-item comparison.")]
        [SerializeField] private TMP_Text bodyText;

        [Tooltip("Screen-space pixel offset from the mouse cursor.")]
        [SerializeField] private Vector2 cursorOffset = new Vector2(18f, -18f);

        private static ItemTooltipUI instance;
        private RectTransform rect;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate ItemTooltipUI detected; disabling extra instance.", this);
                enabled = false;
                return;
            }

            instance = this;
            rect = GetComponent<RectTransform>();

            if (content != null)
            {
                content.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void Update()
        {
            if (content != null && content.activeSelf)
            {
                FollowMouse();
            }
        }

        /// <summary>Shows the tooltip for an item. Safe to call when no tooltip exists in the scene (does nothing).</summary>
        /// <param name="item">Hovered item; null hides nothing and shows nothing.</param>
        /// <param name="equippedInSameSlot">Item currently worn in the same slot, for comparison. May be null.</param>
        public static void Show(ItemData item, ItemData equippedInSameSlot)
        {
            if (instance == null || item == null)
            {
                return;
            }
            instance.Render(item, equippedInSameSlot);
        }

        /// <summary>Hides the tooltip. Safe to call when no tooltip exists in the scene.</summary>
        public static void Hide()
        {
            if (instance == null || instance.content == null)
            {
                return;
            }
            instance.content.SetActive(false);
        }

        private void Render(ItemData item, ItemData equipped)
        {
            if (content == null)
            {
                return;
            }

            content.SetActive(true);
            FollowMouse();

            if (nameText != null)
            {
                nameText.text = UiTextSource.Get(item.DisplayNameKey);
                nameText.color = RarityColors.Get(item.Rarity);
            }

            if (bodyText != null)
            {
                bodyText.text = BuildBody(item, equipped);
            }
        }

        private void FollowMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || rect == null)
            {
                return;
            }
            rect.position = mouse.position.ReadValue() + cursorOffset;
        }

        private static string BuildBody(ItemData item, ItemData equipped)
        {
            var sb = new StringBuilder();
            sb.AppendLine(UiTextSource.GetSlotName(item.EquipmentSlot));
            AppendModifiers(sb, item);

            if (equipped != null && equipped != item)
            {
                sb.AppendLine();
                sb.AppendLine(UiTextSource.Get("ui.tooltip.equipped_heading"));
                sb.AppendLine(UiTextSource.Get(equipped.DisplayNameKey));
                AppendModifiers(sb, equipped);
            }

            return sb.ToString().TrimEnd();
        }

        private static void AppendModifiers(StringBuilder sb, ItemData item)
        {
            var modifiers = item.StatModifiers;
            for (int i = 0; i < modifiers.Count; i++)
            {
                float value = modifiers[i].Value;
                string sign = value >= 0f ? "+" : string.Empty;
                sb.AppendLine($"{sign}{value:0.#} {UiTextSource.GetStatName(modifiers[i].StatType)}");
            }
        }
    }
}
