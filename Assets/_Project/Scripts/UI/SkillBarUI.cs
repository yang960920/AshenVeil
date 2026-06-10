using UnityEngine;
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
                slotTexts[i].text = BuildSlotText(i);
            }
        }

        private string BuildSlotText(int index)
        {
            // HUD slot i maps to tree node i + 1 (node 0 is the basic attack on left click).
            SkillData skill = caster.GetSkillForSlot(index + 1);
            if (skill == null)
            {
                return string.Empty;
            }

            string name = UiTextSource.Get(skill.SkillNameKey);

            bool unlocked = skillTree != null && skillTree.IsUnlocked(skill);
            if (!unlocked)
            {
                return $"{SlotKeys[index]}  <color=#777777>{name}</color>";
            }

            float cooldown = caster.GetCooldownRemaining(skill);
            return cooldown > 0f
                ? $"{SlotKeys[index]}  {name} <color=#bbaa44>{cooldown:0.0}s</color>"
                : $"{SlotKeys[index]}  {name}";
        }
    }
}
