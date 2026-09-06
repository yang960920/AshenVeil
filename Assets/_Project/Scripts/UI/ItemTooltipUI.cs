using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// Cursor-following item tooltip. Bag items are rendered as two independent cards when an
    /// item is already worn in the same slot: the equipped item on the left and the hovered bag
    /// item on the right. The second card is cloned once in Awake so hovering never allocates UI.
    /// The original single-card API remains available for skill-tree hover text.
    /// </summary>
    public class ItemTooltipUI : MonoBehaviour
    {
        private const float CardWidth = 320f;
        private const float ItemCardMinimumHeight = 196f;
        private const float TextCardMinimumHeight = 112f;
        private const float CardGap = 8f;
        private const float CardPadding = 16f;
        private const float ItemBodyTop = 68f;
        private const float TextBodyTop = 46f;
        private const float ScreenPadding = 8f;
        private const int TooltipSortingOrder = 1000;

        private static readonly StatType[] AllStatTypes =
            (StatType[])Enum.GetValues(typeof(StatType));

        [Tooltip("Root of the visible tooltip content. Toggled by Show/Hide while this GameObject stays active.")]
        [SerializeField] private GameObject content;

        [Tooltip("Item name text. Colored with the item's rarity color.")]
        [SerializeField] private TMP_Text nameText;

        [Tooltip("Body text for item details or generic hover-card content.")]
        [SerializeField] private TMP_Text bodyText;

        [Tooltip("Screen-space pixel offset from the mouse cursor.")]
        [SerializeField] private Vector2 cursorOffset = new Vector2(18f, -18f);

        private static ItemTooltipUI instance;
        private RectTransform rect;

        // Created from content once at Awake. Keeping this runtime-only avoids adding fragile
        // serialized references to every gameplay scene that already contains the old tooltip.
        private GameObject equippedContent;
        private TMP_Text equippedNameText;
        private TMP_Text equippedBodyText;
        private float visibleLayoutWidth = CardWidth;
        private float visibleLayoutHeight = ItemCardMinimumHeight;
        private AshenVeil.Inventory.Equipment playerEquipment;
        private ItemData visibleItem;
        private bool visibleEquipped;

        private void BindEquipment()
        {
            if (playerEquipment != null) return;
            var player = GameObject.FindGameObjectWithTag("Player");
            playerEquipment = player != null ? player.GetComponent<AshenVeil.Inventory.Equipment>() : null;
            if (playerEquipment != null) playerEquipment.OnChanged += RefreshVisibleItem;
        }

        private void RefreshVisibleItem()
        {
            if (visibleItem == null || content == null || !content.activeSelf) return;
            if (visibleEquipped) RenderEquippedItem(visibleItem);
            else RenderBagItem(visibleItem, playerEquipment != null ? playerEquipment.Get(visibleItem.EquipmentSlot) : null);
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate ItemTooltipUI detected; disabling extra instance.", this);
                enabled = false;
                return;
            }

            instance = this;
            UiTextSource.LocaleTextsChanged += RefreshVisibleItem;
            rect = GetComponent<RectTransform>();
            EnsureTopmostCanvas();

            if (content != null)
            {
                content.SetActive(false);
                CreateEquippedCard();
            }
        }

        /// <summary>
        /// Passive and rune windows use their own high-order overlay canvases. Keep the shared
        /// tooltip on a nested override canvas so its text is never dimmed behind those windows.
        /// Existing scenes are upgraded at runtime and newly built scenes need no extra wiring.
        /// </summary>
        private void EnsureTopmostCanvas()
        {
            Canvas tooltipCanvas = GetComponent<Canvas>();
            if (tooltipCanvas == null)
            {
                tooltipCanvas = gameObject.AddComponent<Canvas>();
            }

            tooltipCanvas.overrideSorting = true;
            tooltipCanvas.sortingOrder = Mathf.Max(tooltipCanvas.sortingOrder, TooltipSortingOrder);
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= RefreshVisibleItem;
            if (playerEquipment != null) playerEquipment.OnChanged -= RefreshVisibleItem;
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

        /// <summary>
        /// Shows a hovered bag item. When another item is equipped in the same slot, the equipped
        /// item appears in its own left-hand card and the hovered item appears on the right.
        /// </summary>
        public static void Show(ItemData item, ItemData equippedInSameSlot)
        {
            if (instance == null || item == null)
            {
                return;
            }
            instance.BindEquipment();
            instance.visibleItem = item;
            instance.visibleEquipped = false;
            instance.RenderBagItem(item, equippedInSameSlot);
        }

        /// <summary>Shows one card for an item hovered in the equipped-item panel.</summary>
        public static void ShowEquipped(ItemData item)
        {
            if (instance == null || item == null)
            {
                return;
            }
            instance.BindEquipment();
            instance.visibleItem = item;
            instance.visibleEquipped = true;
            instance.RenderEquippedItem(item);
        }

        /// <summary>Hides every tooltip card. Safe to call when no tooltip exists.</summary>
        public static void Hide()
        {
            if (instance == null)
            {
                return;
            }

            if (instance.content != null)
            {
                instance.visibleItem = null;
                instance.content.SetActive(false);
            }
            if (instance.equippedContent != null)
            {
                instance.equippedContent.SetActive(false);
            }
        }

        /// <summary>
        /// Generic single hover card sharing the item tooltip's frame and clamp behavior. Used by
        /// the skill tree; both strings must already be localized by the caller.
        /// </summary>
        public static void ShowText(string title, Color titleColor, string body)
        {
            if (instance == null || instance.content == null || string.IsNullOrEmpty(title))
            {
                return;
            }

            instance.visibleItem = null;
            instance.SetComparisonCardVisible(false);
            instance.content.SetActive(true);
            instance.ConfigureTextCard(instance.content, instance.nameText, instance.bodyText);

            if (instance.nameText != null)
            {
                instance.nameText.text = title;
                instance.nameText.color = titleColor;
            }
            if (instance.bodyText != null)
            {
                instance.bodyText.text = body ?? string.Empty;
            }

            float height = instance.MeasureAndResizeCard(
                instance.content, instance.bodyText, TextBodyTop, TextCardMinimumHeight);
            PositionCard(instance.content, 0f, height);
            instance.visibleLayoutWidth = CardWidth;
            instance.visibleLayoutHeight = height;
            instance.FollowMouse();
        }

        private void CreateEquippedCard()
        {
            Transform parent = content.transform.parent;
            equippedContent = Instantiate(content, parent, false);
            equippedContent.name = "EquippedContent";
            equippedNameText = FindClonedText(equippedContent.transform, nameText);
            equippedBodyText = FindClonedText(equippedContent.transform, bodyText);
            equippedContent.SetActive(false);
        }

        private static TMP_Text FindClonedText(Transform clonedRoot, TMP_Text original)
        {
            if (clonedRoot == null || original == null)
            {
                return null;
            }

            TMP_Text[] texts = clonedRoot.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i].name == original.name)
                {
                    return texts[i];
                }
            }
            return null;
        }

        private void RenderBagItem(ItemData hovered, ItemData equipped)
        {
            if (content == null)
            {
                return;
            }

            bool showComparison = equipped != null
                && equipped != hovered
                && equippedContent != null
                && equippedNameText != null
                && equippedBodyText != null;

            content.SetActive(true);
            ConfigureItemCard(content, nameText, bodyText);
            RenderItemCard(
                nameText,
                bodyText,
                hovered,
                "ui.tooltip.acquired_heading",
                showComparison ? equipped : null);
            float hoveredHeight = MeasureAndResizeCard(
                content, bodyText, ItemBodyTop, ItemCardMinimumHeight);

            if (!showComparison)
            {
                SetComparisonCardVisible(false);
                PositionCard(content, 0f, hoveredHeight);
                visibleLayoutWidth = CardWidth;
                visibleLayoutHeight = hoveredHeight;
                FollowMouse();
                return;
            }

            SetComparisonCardVisible(true);
            ConfigureItemCard(equippedContent, equippedNameText, equippedBodyText);
            RenderItemCard(
                equippedNameText,
                equippedBodyText,
                equipped,
                "ui.tooltip.equipped_heading",
                null);
            float equippedHeight = MeasureAndResizeCard(
                equippedContent, equippedBodyText, ItemBodyTop, ItemCardMinimumHeight);

            // Matching heights make the two independent cards read as one comparison unit.
            float pairedHeight = Mathf.Max(hoveredHeight, equippedHeight);
            PositionCard(equippedContent, 0f, pairedHeight);
            PositionCard(content, CardWidth + CardGap, pairedHeight);
            visibleLayoutWidth = CardWidth * 2f + CardGap;
            visibleLayoutHeight = pairedHeight;
            FollowMouse();
        }

        private void RenderEquippedItem(ItemData item)
        {
            if (content == null)
            {
                return;
            }

            SetComparisonCardVisible(false);
            content.SetActive(true);
            ConfigureItemCard(content, nameText, bodyText);
            RenderItemCard(nameText, bodyText, item, "ui.tooltip.equipped_heading", null);
            float height = MeasureAndResizeCard(content, bodyText, ItemBodyTop, ItemCardMinimumHeight);
            PositionCard(content, 0f, height);
            visibleLayoutWidth = CardWidth;
            visibleLayoutHeight = height;
            FollowMouse();
        }

        private static void RenderItemCard(
            TMP_Text cardNameText,
            TMP_Text cardBodyText,
            ItemData item,
            string headingKey,
            ItemData comparisonTarget)
        {
            if (cardNameText != null)
            {
                string marker = RarityColors.GetMarker(item.Rarity);
                string rarityName = UiTextSource.Get(item.ItemSet != null ? "ui.rarity.set" : RarityNameKey(item.Rarity));
                string tag = string.IsNullOrEmpty(marker) ? rarityName : $"{marker} {rarityName}";
                string heading = UiTextSource.Get(headingKey);
                cardNameText.text =
                    $"<size=65%><color=#B99A64>{heading}</color></size>\n"
                    + $"{UiTextSource.Get(item.DisplayNameKey)}  <size=60%>{tag}</size>";
                cardNameText.color = RarityColors.Get(item);
            }

            if (cardBodyText != null)
            {
                cardBodyText.text = BuildItemBody(item, comparisonTarget);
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
        /// Builds one card's complete details. For the acquired card, comparisonTarget adds an
        /// inline delta to every changed stat and explicitly shows stats that would be lost.
        /// </summary>
        private static string BuildItemBody(ItemData item, ItemData comparisonTarget)
        {
            var sb = new StringBuilder();
            sb.Append(UiTextSource.GetSlotName(item.EquipmentSlot));
            sb.Append("  ·  ");
            sb.Append(UiTextSource.Get("ui.hud.level_prefix"));
            sb.AppendLine(item.RequiredLevel.ToString());

            string description = UiTextSource.Get(item.DescriptionKey);
            if (!string.IsNullOrEmpty(description) && description != item.DescriptionKey)
            {
                sb.Append("<color=#A9A096><i>");
                sb.Append(description);
                sb.AppendLine("</i></color>");
            }

            sb.AppendLine();
            AppendModifiers(sb, item, comparisonTarget);
            sb.Append(ItemSetTooltip.Build(item.ItemSet, instance != null ? instance.playerEquipment?.Set : null));
            return sb.ToString().TrimEnd();
        }

        private static void AppendModifiers(StringBuilder sb, ItemData item, ItemData comparisonTarget)
        {
            Dictionary<StatType, float> itemValues = AggregateModifiers(item);
            Dictionary<StatType, float> comparisonValues = AggregateModifiers(comparisonTarget);

            for (int i = 0; i < AllStatTypes.Length; i++)
            {
                StatType stat = AllStatTypes[i];
                itemValues.TryGetValue(stat, out float itemValue);
                comparisonValues.TryGetValue(stat, out float equippedValue);

                bool itemHasStat = !Mathf.Approximately(itemValue, 0f);
                bool equippedHasStat = !Mathf.Approximately(equippedValue, 0f);
                if (!itemHasStat && (comparisonTarget == null || !equippedHasStat))
                {
                    continue;
                }

                string sign = itemValue > 0f ? "+" : string.Empty;
                sb.Append(sign);
                sb.Append(itemValue.ToString("0.#"));
                sb.Append(' ');
                sb.Append(UiTextSource.GetStatName(stat));

                if (comparisonTarget != null)
                {
                    AppendInlineDelta(sb, itemValue - equippedValue);
                }
                sb.AppendLine();
            }
        }

        private static Dictionary<StatType, float> AggregateModifiers(ItemData item)
        {
            var values = new Dictionary<StatType, float>();
            if (item == null)
            {
                return values;
            }

            var modifiers = item.StatModifiers;
            for (int i = 0; i < modifiers.Count; i++)
            {
                values.TryGetValue(modifiers[i].StatType, out float current);
                values[modifiers[i].StatType] = current + modifiers[i].Value;
            }
            return values;
        }

        private static void AppendInlineDelta(StringBuilder sb, float delta)
        {
            if (Mathf.Approximately(delta, 0f))
            {
                return;
            }

            bool gain = delta > 0f;
            string arrow = gain ? "▲ +" : "▼ -";
            string hex = gain ? "7FA36B" : "B25E52";
            sb.Append("  <color=#");
            sb.Append(hex);
            sb.Append('>');
            sb.Append(arrow);
            sb.Append(Mathf.Abs(delta).ToString("0.#"));
            sb.Append("</color>");
        }

        private void ConfigureItemCard(GameObject card, TMP_Text cardNameText, TMP_Text cardBodyText)
        {
            ConfigureCardBase(card);
            ConfigureTextRect(cardNameText, CardPadding, -12f, CardWidth - CardPadding * 2f, 48f, 18f);
            ConfigureTextRect(
                cardBodyText,
                CardPadding,
                -ItemBodyTop,
                CardWidth - CardPadding * 2f,
                ItemCardMinimumHeight - ItemBodyTop - CardPadding,
                14f);
        }

        private void ConfigureTextCard(GameObject card, TMP_Text cardNameText, TMP_Text cardBodyText)
        {
            ConfigureCardBase(card);
            ConfigureTextRect(cardNameText, CardPadding, -12f, CardWidth - CardPadding * 2f, 26f, 18f);
            ConfigureTextRect(
                cardBodyText,
                CardPadding,
                -TextBodyTop,
                CardWidth - CardPadding * 2f,
                TextCardMinimumHeight - TextBodyTop - CardPadding,
                14f);
        }

        private static void ConfigureCardBase(GameObject card)
        {
            var cardRect = card != null ? card.transform as RectTransform : null;
            if (cardRect == null)
            {
                return;
            }

            cardRect.anchorMin = new Vector2(0f, 1f);
            cardRect.anchorMax = new Vector2(0f, 1f);
            cardRect.pivot = new Vector2(0f, 1f);
            cardRect.localRotation = Quaternion.identity;
            cardRect.localScale = Vector3.one;
        }

        private static void ConfigureTextRect(
            TMP_Text text,
            float x,
            float y,
            float width,
            float height,
            float fontSize)
        {
            if (text == null)
            {
                return;
            }

            var textRect = text.transform as RectTransform;
            if (textRect != null)
            {
                textRect.anchorMin = new Vector2(0f, 1f);
                textRect.anchorMax = new Vector2(0f, 1f);
                textRect.pivot = new Vector2(0f, 1f);
                textRect.anchoredPosition = new Vector2(x, y);
                textRect.sizeDelta = new Vector2(width, height);
            }
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
        }

        private float MeasureAndResizeCard(
            GameObject card,
            TMP_Text cardBodyText,
            float bodyTop,
            float minimumHeight)
        {
            float bodyHeight = 0f;
            if (cardBodyText != null)
            {
                bodyHeight = cardBodyText.GetPreferredValues(
                    cardBodyText.text,
                    CardWidth - CardPadding * 2f,
                    0f).y;
            }

            float height = Mathf.Max(minimumHeight, bodyTop + bodyHeight + CardPadding);
            var cardRect = card != null ? card.transform as RectTransform : null;
            if (cardRect != null)
            {
                cardRect.sizeDelta = new Vector2(CardWidth, height);
            }
            if (cardBodyText != null)
            {
                var bodyRect = cardBodyText.transform as RectTransform;
                if (bodyRect != null)
                {
                    bodyRect.sizeDelta = new Vector2(
                        CardWidth - CardPadding * 2f,
                        height - bodyTop - CardPadding);
                }
            }
            return height;
        }

        private static void PositionCard(GameObject card, float x, float height)
        {
            var cardRect = card != null ? card.transform as RectTransform : null;
            if (cardRect == null)
            {
                return;
            }
            cardRect.anchoredPosition = new Vector2(x, 0f);
            cardRect.sizeDelta = new Vector2(CardWidth, height);
        }

        private void SetComparisonCardVisible(bool visible)
        {
            if (equippedContent != null)
            {
                equippedContent.SetActive(visible);
            }
        }

        /// <summary>
        /// Follows the cursor, flips the complete one- or two-card group at screen edges, and then
        /// clamps it inside the display. Both cards therefore stay readable near inventory edges.
        /// </summary>
        private void FollowMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || rect == null)
            {
                return;
            }

            Vector2 mousePosition = mouse.position.ReadValue();
            Vector2 position = mousePosition + cursorOffset;
            float scaleX = Mathf.Abs(rect.lossyScale.x);
            float scaleY = Mathf.Abs(rect.lossyScale.y);
            float width = visibleLayoutWidth * scaleX;
            float height = visibleLayoutHeight * scaleY;

            if (position.x + width > Screen.width - ScreenPadding)
            {
                position.x = mousePosition.x - cursorOffset.x - width;
            }
            if (position.y - height < ScreenPadding)
            {
                position.y = mousePosition.y - cursorOffset.y + height;
            }

            float maxX = Mathf.Max(ScreenPadding, Screen.width - width - ScreenPadding);
            float minY = Mathf.Min(Screen.height - ScreenPadding, height + ScreenPadding);
            position.x = Mathf.Clamp(position.x, ScreenPadding, maxX);
            position.y = Mathf.Clamp(position.y, minY, Screen.height - ScreenPadding);
            rect.position = position;
        }
    }
}
