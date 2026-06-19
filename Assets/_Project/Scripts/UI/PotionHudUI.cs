using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Player;

namespace AshenVeil.UI
{
    /// <summary>
    /// HUD potion-flask widget: shows the flask icon, the remaining charge count, and a fill bar
    /// for progress toward the next charge. Polls PotionFlask each frame (matching the other HUD
    /// widgets); the charge string is only rebuilt when the count actually changes.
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
        }
    }
}
