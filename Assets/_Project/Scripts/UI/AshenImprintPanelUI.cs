using System;
using System.Collections.Generic;
using AshenVeil.Items;
using AshenVeil.Player;
using AshenVeil.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AshenVeil.UI
{
    /// <summary>Small, event-driven extension of the existing inventory window.</summary>
    public sealed class AshenImprintPanelUI : MonoBehaviour
    {
        private PlayerAshenImprints player;
        private Inventory.Inventory bag;
        private Inventory.Equipment equipment;
        private InventoryPanelUI inventoryWindow;
        private GameObject window;
        private TMP_FontAsset font;
        private TMP_Text entryLabel, title, closeLabel, milestone, progress, reward, claimLabel, status;
        private Button claimButton;
        private ItemSlotUI rewardSlot;
        private string statusKey;
        private readonly List<TMP_Text[]> rows = new List<TMP_Text[]>();
        private readonly Dictionary<string, Button> individualClaims = new Dictionary<string, Button>();
        public bool IsOpen => window != null && window.activeSelf;

        public static AshenImprintPanelUI Install(InventoryPanelUI owner, Inventory.Inventory inventory,
            GameObject inventoryRoot, TMP_FontAsset font, ItemSlotUI slotPrefab)
        {
            if (inventory == null || inventoryRoot == null) return null;
            var ui = owner.GetComponent<AshenImprintPanelUI>();
            if (ui != null) return ui;
            ui = owner.gameObject.AddComponent<AshenImprintPanelUI>();
            ui.inventoryWindow = owner; ui.bag = inventory;
            ui.equipment = inventory.GetComponent<Inventory.Equipment>();
            ui.player = inventory.GetComponent<PlayerAshenImprints>();
            if (ui.player == null) ui.player = inventory.gameObject.AddComponent<PlayerAshenImprints>();
            ui.font = font;
            ui.Build(inventoryRoot.transform, slotPrefab);
            ui.player.OnChanged += ui.Refresh;
            inventory.OnChanged += ui.Refresh;
            UiTextSource.LocaleTextsChanged += ui.Refresh;
            ui.Refresh();
            ui.Close();
            return ui;
        }

        private void Build(Transform inventoryRoot, ItemSlotUI slotPrefab)
        {
            // The existing header leaves its right-hand area free before the close control.
            var entry = MakeButton(inventoryRoot, "AshenImprintsEntry", 394, 24, 180, 36, out entryLabel);
            entry.onClick.AddListener(Open);
            window = new GameObject("AshenImprintsWindow", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(inventoryWindow.transform.parent, false);
            var rect = (RectTransform)window.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            window.GetComponent<Image>().color = new Color32(24, 20, 16, 252);
            var outline = window.AddComponent<Outline>();
            outline.effectColor = new Color32(99, 78, 48, 255);
            title = Label(window.transform, "Title", 28, 22, 545, 40, 27);
            var close = MakeButton(window.transform, "Close", 635, 22, 135, 36, out closeLabel);
            close.onClick.AddListener(Close);
            float y = 80;
            var definitions = player.Catalog != null ? player.Catalog.Definitions : Array.Empty<AshenImprintDefinition>();
            for (int i = 0; i < definitions.Count; i++)
            {
                var definition = definitions[i];
                bool manual = definition.rewardKind != ImprintRewardKind.AutomaticPassive;
                var row = new GameObject("Imprint" + i, typeof(RectTransform), typeof(Image));
                row.transform.SetParent(window.transform, false);
                Place((RectTransform)row.transform, 24, y, 752, manual ? 140 : 68);
                row.GetComponent<Image>().color = new Color32(38, 31, 23, 255);
                rows.Add(new[] {
                    Label(row.transform, "Name", 12, 5, 330, 27, 19),
                    Label(row.transform, "Condition", 12, 34, 450, 26, 16),
                    Label(row.transform, "Progress", 480, 34, 100, 26, 17),
                    Label(row.transform, "Bonus", manual ? 12 : 360, manual ? 64 : 5, manual ? 720 : 255, 27, 17),
                    Label(row.transform, "State", 620, 5, 120, 27, 17),
                    manual ? Label(row.transform, "Description", 12, 94, 510, 40, 15) : null
                });
                if (manual)
                {
                    string id = definition.id;
                    var button = MakeButton(row.transform, "Claim", 536, 96, 200, 36, out _);
                    button.onClick.AddListener(() => ClaimIndividual(id));
                    individualClaims.Add(id, button);
                }
                y += manual ? 146 : 74;
            }
            rect.sizeDelta = new Vector2(800, y + 196);
            milestone = Label(window.transform, "Milestone", 28, y + 15, 490, 30, 22);
            progress = Label(window.transform, "MilestoneProgress", 650, y + 15, 122, 30, 22);
            reward = Label(window.transform, "Reward", 28, y + 51, 500, 28, 19);
            claimButton = MakeButton(window.transform, "Claim", 552, y + 54, 220, 42, out claimLabel);
            claimButton.onClick.AddListener(Claim);
            status = Label(window.transform, "Status", 106, y + 108, 660, 62, 17);
            status.enableWordWrapping = true;
            if (slotPrefab != null)
            {
                rewardSlot = Instantiate(slotPrefab, window.transform);
                rewardSlot.name = "RewardItem";
                Place((RectTransform)rewardSlot.transform, 28, y + 108, 60, 60);
                rewardSlot.Bind(null, slot => {
                    if (slot.Item != null) ItemTooltipUI.Show(slot.Item, equipment != null ? equipment.Get(slot.Item.EquipmentSlot) : null);
                }, slot => ItemTooltipUI.Hide());
            }
        }

        public void Open()
        {
            inventoryWindow.Close();
            FindFirstObjectByType<PassiveTreeUI>(FindObjectsInactive.Include)?.Close();
            FindFirstObjectByType<RunePanelUI>(FindObjectsInactive.Include)?.Close();
            window.SetActive(true);
            window.transform.SetAsLastSibling();
            statusKey = null;
            Refresh();
        }
        public void Close()
        {
            if (window != null) window.SetActive(false);
            ItemTooltipUI.Hide();
        }
        private void Claim()
        {
            var result = player != null ? player.Claim(out _) : ImprintClaimResult.NoSession;
            switch (result)
            {
                case ImprintClaimResult.BagFull: statusKey = "ui.imprint.bag_full"; break;
                case ImprintClaimResult.NoPool: statusKey = "ui.imprint.no_pool"; break;
                case ImprintClaimResult.SaveFailed:
                case ImprintClaimResult.NoSession: statusKey = "ui.imprint.save_failed"; break;
                default: statusKey = null; break;
            }
            Refresh();
        }
        private void ClaimIndividual(string id)
        {
            var result = player != null ? player.ClaimImprint(id) : ImprintClaimResult.NoSession;
            statusKey = result == ImprintClaimResult.SaveFailed || result == ImprintClaimResult.NoSession
                ? "ui.imprint.save_failed" : result == ImprintClaimResult.Success ? "ui.imprint.heir.unlocked" : null;
            Refresh();
        }
        private void Refresh()
        {
            if (window == null) return;
            entryLabel.text = title.text = UiTextSource.Get("ui.imprint.title");
            closeLabel.text = UiTextSource.Get("ui.imprint.close");
            var model = player != null && player.Ready ? player.Model : null;
            var definitions = player != null && player.Catalog != null ? player.Catalog.Definitions : null;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                if (definitions == null || i >= definitions.Count) continue;
                var d = definitions[i];
                row[0].text = UiTextSource.Get(d.nameKey);
                row[1].text = UiTextSource.Get(d.conditionKey);
                row[2].text = Format("ui.imprint.progress", model?.Progress(d) ?? 0, d.target);
                bool manual = d.rewardKind != ImprintRewardKind.AutomaticPassive;
                row[3].text = manual ? UiTextSource.Get("ui.imprint.heir.reward") : Format(d.bonusOperation == AshenVeil.Passives.PassiveModifierOperation.PercentAdd
                    ? "ui.imprint.bonus_percent" : "ui.imprint.bonus", UiTextSource.GetStatName(d.bonus.StatType), d.bonus.Value);
                bool complete = model != null && model.IsComplete(d.id);
                row[4].text = UiTextSource.Get(complete ? "ui.imprint.complete" : "ui.imprint.incomplete");
                row[4].color = complete ? new Color32(216, 177, 105, 255) : new Color32(165, 158, 145, 255);
                if (manual)
                {
                    row[5].text = Format("ui.imprint.heir.effect", d.shoutHealPercent);
                    var button = individualClaims[d.id];
                    button.interactable = model != null && model.CanClaimImprint(d.id);
                    button.GetComponentInChildren<TMP_Text>().text = UiTextSource.Get(model != null && model.IsRewardClaimed(d.id)
                        ? "ui.imprint.claimed" : "ui.imprint.claim");
                }
            }
            milestone.text = UiTextSource.Get("ui.imprint.milestone");
            progress.text = Format("ui.imprint.progress", Mathf.Min(3, model?.CompletedCount ?? 0), 3);
            reward.text = UiTextSource.Get("ui.imprint.reward");
            claimLabel.text = UiTextSource.Get(model != null && model.Claimed ? "ui.imprint.claimed" : "ui.imprint.claim");
            // Full bags keep the button usable so the existing action can explain the failure.
            claimButton.interactable = model != null && model.CanClaim;
            ItemData item = model != null && model.Claimed ? player.RewardItem : null;
            if (rewardSlot != null)
            {
                rewardSlot.SetItem(item);
                rewardSlot.gameObject.SetActive(item != null);
            }
            status.text = statusKey != null ? UiTextSource.Get(statusKey)
                : item != null ? Format("ui.imprint.received", UiTextSource.Get(item.DisplayNameKey)) : "";
        }
        private static string Format(string key, params object[] args) => string.Format(UiTextSource.Get(key), args);
        private TMP_Text Label(Transform parent, string name, float x, float y, float w, float h, float size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, x, y, w, h);
            var text = go.GetComponent<TextMeshProUGUI>();
            if (font != null) text.font = font;
            text.fontSize = size; text.enableAutoSizing = true; text.fontSizeMin = size - 3; text.fontSizeMax = size;
            text.color = new Color32(237, 227, 207, 255);
            text.alignment = TextAlignmentOptions.MidlineLeft; text.raycastTarget = false;
            return text;
        }
        private Button MakeButton(Transform parent, string name, float x, float y, float w, float h, out TMP_Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, x, y, w, h);
            go.GetComponent<Image>().color = new Color32(78, 59, 36, 255);
            label = Label(go.transform, "Label", 8, 0, w - 16, h, 18);
            label.alignment = TextAlignmentOptions.Center;
            return go.GetComponent<Button>();
        }
        private static void Place(RectTransform rect, float x, float y, float w, float h)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(w, h);
        }
        private void OnDestroy()
        {
            if (player != null) player.OnChanged -= Refresh;
            if (bag != null) bag.OnChanged -= Refresh;
            UiTextSource.LocaleTextsChanged -= Refresh;
            if (window != null) Destroy(window);
        }
    }
}
