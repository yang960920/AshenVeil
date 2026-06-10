using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Progression;

namespace AshenVeil.UI
{
    /// <summary>
    /// HUD level + XP bar + unspent skill point indicator. Polls PlayerProgression every frame,
    /// matching the PlayerHealthBarUI approach.
    /// Attach to: the XpBar object under the HUD canvas (created by AshenVeil > Setup > Build Progression UI).
    /// </summary>
    public class LevelXpUI : MonoBehaviour
    {
        [Tooltip("Player's PlayerProgression. Drag the Player scene instance here; falls back to the Player tag when empty.")]
        [SerializeField] private PlayerProgression progression;

        [Tooltip("Slider showing XP progress inside the current level (0..1). Reads full at max level.")]
        [SerializeField] private Slider slider;

        [Tooltip("Level label, e.g. 'Lv. 3'.")]
        [SerializeField] private TMP_Text levelText;

        [Tooltip("Unspent skill point label. Hidden while there is nothing to spend.")]
        [SerializeField] private TMP_Text pointsText;

        private void Start()
        {
            if (progression == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    progression = player.GetComponent<PlayerProgression>();
                }
            }

            if (progression == null)
            {
                Debug.LogError("LevelXpUI could not find the player's PlayerProgression; the XP bar will stay empty.", this);
            }
        }

        private void Update()
        {
            if (progression == null)
            {
                return;
            }

            var model = progression.Model;

            if (slider != null)
            {
                slider.value = model.IsMaxLevel
                    ? 1f
                    : Mathf.Clamp01(model.XpIntoLevel / (float)model.XpToNext(model.Level));
            }

            if (levelText != null)
            {
                levelText.text = UiTextSource.Get("ui.hud.level_prefix") + model.Level;
            }

            if (pointsText != null)
            {
                pointsText.text = model.SkillPoints > 0
                    ? UiTextSource.Get("ui.skilltree.points_prefix") + model.SkillPoints
                    : string.Empty;
            }
        }
    }
}
