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

        /// <summary>
        /// Generic hover card sharing the item tooltip's frame and follow/clamp behavior - used
        /// by the skill tree node hover (design system 2026-08-08). Both texts must already be
        /// localized by the caller.
        /// </summary>
        public static void ShowText(string title, Color titleColor, string body)
        {
            if (instance == null || instance.content == null || string.IsNullOrEmpty(title))
            {
                return;
            }
            instance.content.SetActive(true);
            instance.FollowMouse();
            if (instance.nameText != null)
            {
                instance.nameText.text = title;
                instance.nameText.color = titleColor;
            }
            if (instance.bodyText != null)
            {
                instance.bodyText.text = body ?? string.Empty;
            }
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
                // Rarity tag rides the name line (design: name + marker/rarity tag). The marker
                // glyph keeps rarity readable without color; Common has no marker or tag suffix.
                string marker = RarityColors.GetMarker(item.Rarity);
                string rarityName = UiTextSource.Get(RarityNameKey(item.Rarity));
                string tag = string.IsNullOrEmpty(marker) ? rarityName : $"{marker} {rarityName}";
                nameText.text = $"{UiTextSource.Get(item.DisplayNameKey)}  <size=60%>{tag}</size>";
                nameText.color = RarityColors.Get(item.Rarity);
            }

            if (bodyText != null)
            {
                bodyText.text = BuildBody(item, equipped);
            }
        }

        private static string RarityNameKey(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return "ui.rarity.magic";
                case ItemRarity.Rare: return "ui.rarity.rare";
                case ItemRarity.Relic: return "ui.rarity.relic";
                default: return "ui.rarity.common";
            }
        }

        /// <summary>
        /// Follows the cursor and flips to the opposite side of it when the content would leave
        /// the screen (design: tooltip flips at screen edge instead of clipping).
        /// </summary>
        private void FollowMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || rect == null)
            {
                return;
            }

            Vector2 position = mouse.position.ReadValue() + cursorOffset;

            var contentRect = content != null ? content.transform as RectTransform : null;
            if (contentRect != null)
            {
                // lossyScale carries the CanvasScaler factor, turning the 280x200 layout box
                // into actual screen pixels.
                float width = contentRect.rect.width * contentRect.lossyScale.x;
                float height = contentRect.rect.height * contentRect.lossyScale.y;
                if (position.x + width > Screen.width)
                {
                    position.x = mouse.position.ReadValue().x - cursorOffset.x - width;
                }
                if (position.y - height < 0f)
                {
                    position.y = mouse.position.ReadValue().y - cursorOffset.y + height;
                }
            }

            rect.position = position;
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
                AppendComparison(sb, item, equipped);
            }

            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Stat deltas versus the equipped item (design: ▲/▼ + sign + color, never color alone).
        /// A stat missing on one side counts as 0 there, so gaining or losing a whole stat still
        /// produces a row.
        /// </summary>
        private static void AppendComparison(StringBuilder sb, ItemData hovered, ItemData equipped)
        {
            var deltas = new System.Collections.Generic.Dictionary<Combat.StatType, float>();
            var hoveredMods = hovered.StatModifiers;
            for (int i = 0; i < hoveredMods.Count; i++)
            {
                deltas.TryGetValue(hoveredMods[i].StatType, out float current);
                deltas[hoveredMods[i].StatType] = current + hoveredMods[i].Value;
            }
            var equippedMods = equipped.StatModifiers;
            for (int i = 0; i < equippedMods.Count; i++)
            {
                deltas.TryGetValue(equippedMods[i].StatType, out float current);
                deltas[equippedMods[i].StatType] = current - equippedMods[i].Value;
            }

            foreach (var pair in deltas)
            {
                if (Mathf.Approximately(pair.Value, 0f))
                {
                    continue;
                }
                bool gain = pair.Value > 0f;
                string arrow = gain ? "▲ +" : "▼ -";
                string hex = gain ? "7FA36B" : "B25E52";
                sb.AppendLine($"<color=#{hex}>{arrow}{Mathf.Abs(pair.Value):0.#} {UiTextSource.GetStatName(pair.Key)}</color>");
            }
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
