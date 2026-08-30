using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Player;
using AshenVeil.Skills;

namespace AshenVeil.UI
{
    /// <summary>
    /// Minimal HUD skill bar: one text per Q/E/R slot showing the bound skill name, lock state,
    /// and remaining cooldown. Polls SkillCaster every frame; a proper icon bar replaces this in
    /// the art pass.
    /// Attach to: the SkillBar object under the HUD canvas (created by AshenVeil > Setup > Build Progression UI).
    /// </summary>
    public class SkillBarUI : MonoBehaviour
    {
        private static readonly string[] SlotKeys = { "Q", "E", "R" };

        [Tooltip("Player's SkillCaster. Drag the Player scene instance here; falls back to the Player tag when empty.")]
        [SerializeField] private SkillCaster caster;

        [Tooltip("Player's PlayerSkillTree. Drag the Player scene instance here; falls back to the Player tag when empty.")]
        [SerializeField] private PlayerSkillTree skillTree;

        [Tooltip("One label per slot, in Q / E / R order.")]
        [SerializeField] private TMP_Text[] slotTexts = new TMP_Text[3];

        [Tooltip("One borderless skill icon per slot, in Q / E / R order. Pending icons may stay empty.")]
        [SerializeField] private Image[] slotIcons = new Image[3];

        private readonly SkillData[] displayedSkills = new SkillData[3];
        private readonly bool[] displayedUnlocked = new bool[3];
        private readonly int[] displayedCooldownTenths = { -1, -1, -1 };

        private void OnEnable()
        {
            UiTextSource.LocaleTextsChanged += InvalidateLabels;
        }

        private void OnDisable()
        {
            UiTextSource.LocaleTextsChanged -= InvalidateLabels;
        }

        private void Start()
        {
            if (caster == null || skillTree == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    if (caster == null) caster = player.GetComponent<SkillCaster>();
                    if (skillTree == null) skillTree = player.GetComponent<PlayerSkillTree>();
                }
            }
        }

        private void Update()
        {
            if (caster == null || slotTexts == null)
            {
                return;
            }

            for (int i = 0; i < slotTexts.Length && i < SlotKeys.Length; i++)
            {
                if (slotTexts[i] == null)
                {
                    continue;
                }
                SkillData skill = caster.GetSkillForSlot(i + 1);
                bool unlocked = skill != null && skillTree != null && skillTree.IsUnlocked(skill);
                float cooldown = skill != null ? caster.GetCooldownRemaining(skill) : 0f;
                int cooldownTenths = cooldown > 0f ? Mathf.CeilToInt(cooldown * 10f) : 0;

                if (displayedSkills[i] != skill || displayedUnlocked[i] != unlocked)
                {
                    displayedSkills[i] = skill;
                    displayedUnlocked[i] = unlocked;
                    RefreshIcon(i, skill, unlocked);
                    displayedCooldownTenths[i] = -1;
                }

                if (displayedCooldownTenths[i] != cooldownTenths)
                {
                    displayedCooldownTenths[i] = cooldownTenths;
                    slotTexts[i].text = BuildSlotText(i, skill, unlocked, cooldownTenths);
                }
            }
        }

        private void RefreshIcon(int index, SkillData skill, bool unlocked)
        {
            if (slotIcons == null || index >= slotIcons.Length || slotIcons[index] == null)
            {
                return;
            }

            Image icon = slotIcons[index];
            icon.sprite = skill != null ? skill.Icon : null;
            icon.enabled = icon.sprite != null;
            icon.color = unlocked
                ? Color.white
                : new Color(0.28f, 0.25f, 0.23f, 0.78f);
        }

        private void InvalidateLabels()
        {
            for (int i = 0; i < displayedCooldownTenths.Length; i++)
            {
                displayedCooldownTenths[i] = -1;
            }
        }

        private string BuildSlotText(int index, SkillData skill, bool unlocked, int cooldownTenths)
        {
            if (skill == null)
            {
                return string.Empty;
            }

            float cooldown = cooldownTenths / 10f;

            // While a class is still waiting for icon art, retain the old localized text fallback
            // so switching classes never leaves an unreadable blank HUD slot.
            if (skill.Icon == null)
            {
                string name = UiTextSource.Get(skill.SkillNameKey);
                if (!unlocked)
                {
                    return $"{SlotKeys[index]}  <color=#6E665C>{name}</color>";
                }

                return cooldownTenths > 0
                    ? $"{SlotKeys[index]}  {name} <color=#E0A04B>{cooldown:0.0}s</color>"
                    : $"{SlotKeys[index]}  {name}";
            }

            // Icon slots need only the input key and cooldown. Skill names belong in tooltips and
            // would obscure the 72px art at the HUD's final display size.
            if (!unlocked)
            {
                return SlotKeys[index];
            }

            return cooldownTenths > 0
                ? $"{SlotKeys[index]}\n<color=#E0A04B>{cooldown:0.0}</color>"
                : SlotKeys[index];
        }
    }
}
