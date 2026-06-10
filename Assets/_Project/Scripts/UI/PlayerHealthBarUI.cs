using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Combat;

namespace AshenVeil.UI
{
    /// <summary>
    /// HUD health bar for the player. Polls Health every frame instead of subscribing, because
    /// max-HP changes from equipment (Health.SetMaxHealth) and the initial Configure call do not
    /// raise events; polling two floats per frame is cheaper than adding event plumbing for them.
    /// Attach to: the HealthBar object under the HUD canvas (created by AshenVeil > Setup > Build Gameplay HUD).
    /// </summary>
    public class PlayerHealthBarUI : MonoBehaviour
    {
        [Tooltip("Health component of the player. Drag the Player scene instance here; falls back to the Player tag when empty.")]
        [SerializeField] private Health playerHealth;

        [Tooltip("Slider showing the current health fraction. Min 0, max 1, non-interactable.")]
        [SerializeField] private Slider slider;

        [Tooltip("Optional numeric label, e.g. '96 / 140'. May be left empty.")]
        [SerializeField] private TMP_Text valueText;

        private void Start()
        {
            if (playerHealth == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerHealth = player.GetComponent<Health>();
                }
            }

            if (playerHealth == null)
            {
                Debug.LogError("PlayerHealthBarUI could not find the player's Health; the bar will stay empty.", this);
            }
        }

        private void Update()
        {
            if (playerHealth == null || slider == null)
            {
                return;
            }

            float max = Mathf.Max(1f, playerHealth.MaxHealth);
            slider.value = playerHealth.CurrentHealth / max;

            if (valueText != null)
            {
                valueText.text = $"{Mathf.CeilToInt(playerHealth.CurrentHealth)} / {Mathf.CeilToInt(playerHealth.MaxHealth)}";
            }
        }
    }
}
