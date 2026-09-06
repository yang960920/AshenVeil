using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.Skills;

namespace AshenVeil.UI
{
    /// <summary>
    /// Hidden-drop rune inventory and Q/E/R three-family loadout. The first implementation uses
    /// click-to-select + click-to-equip and right-click-to-unequip; the model remains the single
    /// source of truth for compatibility, ownership, duplicate, and level-lock rules.
    /// </summary>
    public sealed class RunePanelUI : MonoBehaviour
    {
        [SerializeField] private PlayerRunes playerRunes;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private PlayerSkillTree playerSkillTree;
        [SerializeField] private GameObject windowRoot;
        [SerializeField] private RectTransform inventoryRoot;
        [SerializeField] private RectTransform loadoutRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text inventoryTitleText;
        [SerializeField] private TMP_Text countText;
        [SerializeField] private TMP_Text hintsText;
        [SerializeField] private TMP_Text detailText;
        [SerializeField] private Button closeButton;
        [SerializeField] private SkillRuneData[] allRunes;

        private readonly List<SkillRuneData> currentRunes = new List<SkillRuneData>(3);
        private readonly List<SkillRuneData> previewRunes = new List<SkillRuneData>(3);
        private SkillRuneData selectedRune;
        private string statusMessage;

        public bool IsOpen => windowRoot != null && windowRoot.activeSelf;

        private void Start()
        {
            if (playerRunes != null)
            {
                playerRunes.OnChanged += Refresh;
            }
            if (progression != null)
            {
                progression.OnChanged += Refresh;
            }
            UiTextSource.LocaleTextsChanged += HandleLocaleChanged;
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }
            ApplyTexts();
            if (windowRoot != null)
            {
                windowRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= HandleLocaleChanged;
            if (playerRunes != null)
            {
                playerRunes.OnChanged -= Refresh;
            }
            if (progression != null)
            {
                progression.OnChanged -= Refresh;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.uKey.wasPressedThisFrame || Time.timeScale == 0f)
            {
                return;
            }
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            FindFirstObjectByType<AshenImprintPanelUI>(FindObjectsInactive.Include)?.Close();
            if (windowRoot == null)
            {
                return;
            }
            InventoryPanelUI inventory = FindFirstObjectByType<InventoryPanelUI>(FindObjectsInactive.Include);
            if (inventory != null && inventory.IsOpen) inventory.Close();
            PassiveTreeUI passives = FindFirstObjectByType<PassiveTreeUI>(FindObjectsInactive.Include);
            if (passives != null && passives.IsOpen) passives.Close();
            Refresh();
            windowRoot.SetActive(true);
        }

        public void Close()
        {
            if (windowRoot != null) windowRoot.SetActive(false);
            ItemTooltipUI.Hide();
        }

        private void HandleLocaleChanged()
        {
            ApplyTexts();
            Refresh();
        }

        private void ApplyTexts()
        {
            if (titleText != null) titleText.text = UiTextSource.Get("ui.rune.title");
            if (inventoryTitleText != null) inventoryTitleText.text = UiTextSource.Get("ui.rune.inventory");
            if (hintsText != null) hintsText.text = UiTextSource.Get("ui.rune.hints");
        }

        private void Refresh()
        {
            if (inventoryRoot == null || loadoutRoot == null || playerRunes == null)
            {
                return;
            }
            ClearChildren(inventoryRoot);
            ClearChildren(loadoutRoot);
            BuildInventory();
            BuildLoadout();
            UpdateDetail();
            if (countText != null)
            {
                countText.text = string.Format(UiTextSource.Get("ui.rune.owned"),
                    playerRunes.Inventory.TotalCount);
            }
        }

        private void BuildInventory()
        {
            int visibleIndex = 0;
            if (allRunes != null)
            {
                foreach (SkillRuneData rune in allRunes)
                {
                    if (rune == null || playerRunes.Inventory.GetCount(rune.RuneId) <= 0)
                    {
                        continue;
                    }
                    CreateRuneTile(rune, visibleIndex++);
                }
            }
            if (visibleIndex == 0)
            {
                TMP_Text empty = CreateText(inventoryRoot, "Empty", 17f, TextAlignmentOptions.Center,
                    UiTheme.TextMuted);
                Stretch(empty.rectTransform);
                empty.text = UiTextSource.Get("ui.rune.empty");
            }
        }

        private void CreateRuneTile(SkillRuneData rune, int index)
        {
            int column = index % 4;
            int row = index / 4;
            GameObject tile = CreatePanel(inventoryRoot, "Rune_" + rune.RuneId,
                new Color32(0x12, 0x13, 0x17, 0xF2));
            RectTransform rt = (RectTransform)tile.transform;
            SetTopLeft(rt, column * 112f, -row * 112f, 102f, 102f);
            var outline = tile.AddComponent<Outline>();
            bool selected = selectedRune == rune;
            outline.effectColor = selected ? new Color32(0xE0, 0x80, 0x33, 0xFF)
                : new Color32(0x3A, 0x3B, 0x40, 0xFF);
            outline.effectDistance = selected ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
            Button button = tile.AddComponent<Button>();
            button.targetGraphic = tile.GetComponent<Image>();
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(() => SelectRune(rune));

            Image icon = CreateImage(tile.transform, "Icon");
            SetTopLeft(icon.rectTransform, 23f, -8f, 56f, 56f);
            icon.sprite = rune.Icon;
            icon.enabled = rune.Icon != null;
            icon.preserveAspect = true;

            TMP_Text name = CreateText(tile.transform, "Name", 11f,
                TextAlignmentOptions.Center, UiTheme.TextPrimary);
            SetTopLeft(name.rectTransform, 5f, -66f, 92f, 30f);
            name.text = UiTextSource.Get(rune.NameKey);

            TMP_Text count = CreateText(tile.transform, "Count", 10f,
                TextAlignmentOptions.TopRight, new Color32(0xFF, 0xCE, 0x8F, 0xFF));
            SetTopLeft(count.rectTransform, 72f, -4f, 25f, 18f);
            count.text = "×" + playerRunes.Inventory.GetCount(rune.RuneId);

            if (playerRunes.Loadout.IsRuneEquippedAnywhere(rune.RuneId))
            {
                tile.GetComponent<Image>().color = new Color32(0x1C, 0x18, 0x12, 0xF2);
            }
            AddHover(tile, () => ShowRuneTooltip(rune));
        }

        private void SelectRune(SkillRuneData rune)
        {
            selectedRune = selectedRune == rune ? null : rune;
            statusMessage = null;
            Refresh();
        }

        private void BuildLoadout()
        {
            for (int skillIndex = 0; skillIndex < RuneLoadoutModel.SkillSlotCount; skillIndex++)
            {
                CreateSkillRow(skillIndex);
            }
        }

        private void CreateSkillRow(int skillIndex)
        {
            SkillData skill = playerRunes.Loadout.GetSkillAt(skillIndex);
            GameObject row = CreatePanel(loadoutRoot, "SkillRow_" + skillIndex,
                new Color32(0x0D, 0x0E, 0x12, 0xF5));
            RectTransform rowRt = (RectTransform)row.transform;
            SetTopLeft(rowRt, 0f, -skillIndex * 174f, 900f, 158f);
            var rowOutline = row.AddComponent<Outline>();
            rowOutline.effectColor = SkillColor(skillIndex);
            rowOutline.effectDistance = new Vector2(1f, -1f);

            TMP_Text key = CreateText(row.transform, "Key", 25f, TextAlignmentOptions.Center,
                SkillColor(skillIndex));
            SetTopLeft(key.rectTransform, 16f, -20f, 48f, 48f);
            key.text = skillIndex == 0 ? "Q" : skillIndex == 1 ? "E" : "R";

            Image skillIcon = CreateImage(row.transform, "SkillIcon");
            SetTopLeft(skillIcon.rectTransform, 74f, -14f, 56f, 56f);
            skillIcon.sprite = skill != null ? skill.Icon : null;
            skillIcon.enabled = skillIcon.sprite != null;
            skillIcon.preserveAspect = true;

            TMP_Text skillName = CreateText(row.transform, "SkillName", 18f,
                TextAlignmentOptions.TopLeft, UiTheme.TextPrimary);
            SetTopLeft(skillName.rectTransform, 142f, -20f, 190f, 54f);
            skillName.text = skill != null ? UiTextSource.Get(skill.SkillNameKey) : "—";

            for (int familyIndex = 0; familyIndex < RuneLoadoutModel.FamilyCount; familyIndex++)
            {
                CreateSlot(row.transform, skillIndex, (RuneSlotFamily)familyIndex, 350f + familyIndex * 178f);
            }
        }

        private void CreateSlot(Transform parent, int skillIndex, RuneSlotFamily family, float x)
        {
            int level = progression != null ? progression.Level : 1;
            bool unlocked = RuneLoadoutModel.IsSlotUnlocked(family, level);
            SkillRuneData equipped = playerRunes.Loadout.GetEquipped(skillIndex, family);
            bool compatible = selectedRune != null && selectedRune.Family == family
                && selectedRune.CompatibleSkill == playerRunes.Loadout.GetSkillAt(skillIndex);

            Color fill = !unlocked ? new Color32(0x14, 0x14, 0x18, 0xFF)
                : equipped != null ? new Color32(0x20, 0x18, 0x0E, 0xFF)
                : compatible ? new Color32(0x2B, 0x1B, 0x10, 0xFF)
                : new Color32(0x17, 0x18, 0x1D, 0xFF);
            GameObject slot = CreatePanel(parent, "Slot_" + family, fill);
            RectTransform rt = (RectTransform)slot.transform;
            SetTopLeft(rt, x, -16f, 156f, 126f);
            var outline = slot.AddComponent<Outline>();
            outline.effectColor = !unlocked ? new Color32(0x3A, 0x38, 0x35, 0xFF)
                : compatible ? new Color32(0xE0, 0x80, 0x33, 0xFF)
                : new Color32(0x72, 0x60, 0x42, 0xFF);
            outline.effectDistance = new Vector2(2f, -2f);

            TMP_Text familyText = CreateText(slot.transform, "Family", 13f,
                TextAlignmentOptions.Top, unlocked ? new Color32(0xB8, 0xA3, 0x77, 0xFF) : UiTheme.TextDisabled);
            SetTopLeft(familyText.rectTransform, 6f, -6f, 144f, 24f);
            familyText.text = FamilyLabel(family);

            Image icon = CreateImage(slot.transform, "Icon");
            SetTopLeft(icon.rectTransform, 50f, -32f, 56f, 56f);
            icon.sprite = equipped != null ? equipped.Icon : null;
            icon.enabled = icon.sprite != null;
            icon.preserveAspect = true;

            TMP_Text state = CreateText(slot.transform, "State", 11f,
                TextAlignmentOptions.Bottom, unlocked ? UiTheme.TextMuted : UiTheme.TextDisabled);
            SetTopLeft(state.rectTransform, 6f, -92f, 144f, 26f);
            state.text = !unlocked
                ? string.Format(UiTextSource.Get("ui.rune.slot.locked"), RuneLoadoutModel.GetUnlockLevel(family))
                : equipped != null ? UiTextSource.Get(equipped.NameKey) : UiTextSource.Get("ui.rune.slot.empty");

            AddClick(slot, eventData => HandleSlotClick(skillIndex, family, eventData));
            AddHover(slot, () => ShowSlotTooltip(skillIndex, family, equipped, unlocked));
        }

        private void HandleSlotClick(int skillIndex, RuneSlotFamily family, PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                if (playerRunes.TryUnequip(skillIndex, family))
                {
                    statusMessage = UiTextSource.Get("ui.rune.status.unequipped");
                    selectedRune = null;
                    Refresh();
                }
                return;
            }
            if (eventData.button != PointerEventData.InputButton.Left || selectedRune == null)
            {
                return;
            }

            RuneEquipResult result = playerRunes.TryEquip(skillIndex, family, selectedRune);
            if (result == RuneEquipResult.Success)
            {
                statusMessage = UiTextSource.Get("ui.rune.status.equipped");
                selectedRune = null;
            }
            else
            {
                statusMessage = RejectionText(result);
            }
            Refresh();
        }

        private void UpdateDetail()
        {
            if (detailText == null)
            {
                return;
            }
            if (!string.IsNullOrEmpty(statusMessage))
            {
                detailText.text = statusMessage;
                return;
            }
            if (selectedRune == null)
            {
                detailText.text = UiTextSource.Get("ui.rune.select");
                return;
            }

            var sb = new StringBuilder();
            sb.Append("<b>").Append(UiTextSource.Get(selectedRune.NameKey)).Append("</b>  ·  ")
                .Append(FamilyLabel(selectedRune.Family)).Append('\n')
                .Append(UiTextSource.Get(selectedRune.DescKey)).Append("\n\n")
                .Append("<color=#B8A377>").Append(UiTextSource.Get("ui.rune.compare")).Append("</color>\n")
                .Append(BuildComparison(selectedRune));
            detailText.text = sb.ToString();
        }

        private string BuildComparison(SkillRuneData rune)
        {
            int skillIndex = FindSkillIndex(rune.CompatibleSkill);
            if (skillIndex < 0 || rune.CompatibleSkill == null)
            {
                return "—";
            }
            ResolvedSkill baseSkill = playerSkillTree != null
                ? playerSkillTree.Resolve(rune.CompatibleSkill)
                : ResolvedSkill.From(rune.CompatibleSkill);

            currentRunes.Clear();
            previewRunes.Clear();
            for (int i = 0; i < RuneLoadoutModel.FamilyCount; i++)
            {
                SkillRuneData equipped = playerRunes.Loadout.GetEquipped(skillIndex, (RuneSlotFamily)i);
                if (equipped != null)
                {
                    currentRunes.Add(equipped);
                    if ((RuneSlotFamily)i != rune.Family) previewRunes.Add(equipped);
                }
            }
            previewRunes.Add(rune);
            RuneResolvedSkill before = RuneEffectResolver.Resolve(baseSkill, currentRunes);
            RuneResolvedSkill after = RuneEffectResolver.Resolve(baseSkill, previewRunes);

            var sb = new StringBuilder();
            AppendCompare(sb, "DMG", before.Skill.Damage * before.FinalDamageMultiplier,
                after.Skill.Damage * after.FinalDamageMultiplier);
            AppendCompare(sb, "CD", before.Skill.Cooldown, after.Skill.Cooldown, "s");
            if (rune.CompatibleSkill.Kind == SkillKind.Dash)
            {
                AppendCompare(sb, "RADIUS", before.Skill.Radius, after.Skill.Radius);
                AppendCompare(sb, "LEAP", before.Skill.DashDistance, after.Skill.DashDistance);
            }
            else if (rune.CompatibleSkill.Kind == SkillKind.SelfBuff)
            {
                AppendCompare(sb, "BUFF", before.Skill.BuffAttackPower, after.Skill.BuffAttackPower);
                AppendCompare(sb, "DURATION", before.Skill.BuffDuration, after.Skill.BuffDuration, "s");
            }
            else
            {
                AppendCompare(sb, "RADIUS", before.Skill.Radius, after.Skill.Radius);
            }
            if (rune.HasBehavioralEffects)
            {
                sb.Append("<color=#8F96A3>※ Additional behavior is described above.</color>");
            }
            return sb.ToString();
        }

        private static void AppendCompare(StringBuilder sb, string label, float before, float after,
            string suffix = "")
        {
            string color = after > before ? "#E0C48C" : after < before ? "#C25A63" : "#8F96A3";
            sb.Append(label).Append("  ").Append(before.ToString("0.##")).Append(suffix)
                .Append("  →  <color=").Append(color).Append('>')
                .Append(after.ToString("0.##")).Append(suffix).Append("</color>\n");
        }

        private int FindSkillIndex(SkillData skill)
        {
            for (int i = 0; i < RuneLoadoutModel.SkillSlotCount; i++)
            {
                if (playerRunes.Loadout.GetSkillAt(i) == skill) return i;
            }
            return -1;
        }

        private void ShowRuneTooltip(SkillRuneData rune)
        {
            ItemTooltipUI.ShowText(UiTextSource.Get(rune.NameKey), new Color32(0xFF, 0xCE, 0x8F, 0xFF),
                FamilyLabel(rune.Family) + "\n" + UiTextSource.Get(rune.DescKey));
        }

        private void ShowSlotTooltip(int skillIndex, RuneSlotFamily family, SkillRuneData equipped, bool unlocked)
        {
            SkillData skill = playerRunes.Loadout.GetSkillAt(skillIndex);
            string title = equipped != null ? UiTextSource.Get(equipped.NameKey) : FamilyLabel(family);
            string body = !unlocked
                ? string.Format(UiTextSource.Get("ui.rune.slot.locked"), RuneLoadoutModel.GetUnlockLevel(family))
                : equipped != null ? UiTextSource.Get(equipped.DescKey)
                : (skill != null ? UiTextSource.Get(skill.SkillNameKey) + " · " : string.Empty)
                    + UiTextSource.Get("ui.rune.slot.empty");
            ItemTooltipUI.ShowText(title, SkillColor(skillIndex), body);
        }

        private static string RejectionText(RuneEquipResult result)
        {
            switch (result)
            {
                case RuneEquipResult.SlotLocked: return UiTextSource.Get("ui.rune.reject.locked");
                case RuneEquipResult.FamilyMismatch: return UiTextSource.Get("ui.rune.reject.family");
                case RuneEquipResult.SkillMismatch: return UiTextSource.Get("ui.rune.reject.skill");
                case RuneEquipResult.NotOwned: return UiTextSource.Get("ui.rune.reject.not_owned");
                case RuneEquipResult.AlreadyEquipped: return UiTextSource.Get("ui.rune.reject.duplicate");
                default: return result.ToString();
            }
        }

        private static string FamilyLabel(RuneSlotFamily family)
        {
            switch (family)
            {
                case RuneSlotFamily.Transform: return "△ " + UiTextSource.Get("ui.rune.family.transform");
                case RuneSlotFamily.Operation: return "◇ " + UiTextSource.Get("ui.rune.family.operation");
                default: return "◎ " + UiTextSource.Get("ui.rune.family.amplify");
            }
        }

        private static Color SkillColor(int skillIndex)
        {
            if (skillIndex == 0) return new Color32(0xE0, 0x80, 0x33, 0xFF);
            if (skillIndex == 1) return new Color32(0x8F, 0xA3, 0xAD, 0xFF);
            return new Color32(0xD9, 0xA4, 0x41, 0xFF);
        }

        private static void AddClick(GameObject go, System.Action<PointerEventData> callback)
        {
            EventTrigger trigger = go.GetComponent<EventTrigger>() ?? go.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            entry.callback.AddListener(data => callback((PointerEventData)data));
            trigger.triggers.Add(entry);
        }

        private static void AddHover(GameObject go, System.Action enter)
        {
            EventTrigger trigger = go.GetComponent<EventTrigger>() ?? go.AddComponent<EventTrigger>();
            var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener(_ => enter());
            trigger.triggers.Add(enterEntry);
            var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exitEntry.callback.AddListener(_ => ItemTooltipUI.Hide());
            trigger.triggers.Add(exitEntry);
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Image CreateImage(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text CreateText(Transform parent, string name, float size,
            TextAlignmentOptions alignment, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            if (TMP_Settings.defaultFontAsset != null) text.font = TMP_Settings.defaultFontAsset;
            return text;
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(10f, 10f);
            rt.offsetMax = new Vector2(-10f, -10f);
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}
