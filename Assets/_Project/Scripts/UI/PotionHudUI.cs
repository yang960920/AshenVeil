using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Player;

namespace AshenVeil.UI
{
    /// <summary>
    /// HUD potion-flask widget: supports the legacy count/next-charge bar and the integrated
    /// full-flask liquid used by the dungeon HUD candidate. Polls PotionFlask each frame (matching
    /// the other HUD widgets); the charge string is only rebuilt when the count actually changes.
    /// Attach to: the PotionWidget object under the HUD canvas
    /// (created by AshenVeil > Setup > Build Potion HUD).
    /// </summary>
    public class PotionHudUI : MonoBehaviour
    {
        [Tooltip("Player's PotionFlask. Drag the Player scene instance here; falls back to the Player tag when empty.")]
        [SerializeField] private PotionFlask flask;

        [Tooltip("Charge count label.")]
        [SerializeField] private TMP_Text chargeText;

        [Tooltip("Recharge progress bar (value 0..1 toward the next charge).")]
        [SerializeField] private Slider rechargeSlider;

        [Tooltip("Optional vertical liquid image showing total flask fill across all charges (5/5 = full, each drink removes 1/5).")]
        [SerializeField] private Image potionLiquid;

        [Tooltip("Fill amount that reaches the first visible liquid pixel when the source PNG has transparent padding below the art.")]
        [Range(0f, 1f)]
        [SerializeField] private float potionLiquidEmptyFill;

        [Tooltip("Fill amount that reaches the last visible liquid pixel when the source PNG has transparent padding above the art.")]
        [Range(0f, 1f)]
        [SerializeField] private float potionLiquidFullFill = 1f;

        private int lastChargesShown = -1;

        private void Start()
        {
            if (flask == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    flask = player.GetComponent<PotionFlask>();
                }
            }
        }

        private void Update()
        {
            if (flask == null)
            {
                return;
            }

            if (chargeText != null && flask.Charges != lastChargesShown)
            {
                lastChargesShown = flask.Charges;
                chargeText.text = flask.Charges.ToString();
            }

            if (rechargeSlider != null)
            {
                rechargeSlider.value = flask.RechargeProgress;
            }

            if (potionLiquid != null)
            {
                float minimum = Mathf.Clamp01(potionLiquidEmptyFill);
                float maximum = Mathf.Clamp(potionLiquidFullFill, minimum, 1f);
                potionLiquid.fillAmount = Mathf.Lerp(minimum, maximum, flask.TotalFillNormalized);
            }
        }
    }
}
