using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Combat;

namespace AshenVeil.UI
{
    /// <summary>
    /// Screen-top boss health bar (Docs/08 boss fight requirement). Hidden until a boss calls
    /// the static Show; polls the bound Health every frame like PlayerHealthBarUI and hides
    /// itself when the boss dies.
    /// Attach to: the BossBar object under HUD_Canvas (created by AshenVeil > Setup > Build Boss UI).
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [Tooltip("Bar container toggled when a fight starts/ends. Stays inactive while no boss is engaged.")]
        [SerializeField] private GameObject barRoot;

        [Tooltip("Display-only slider filled with boss health.")]
        [SerializeField] private Slider slider;

        [Tooltip("Boss display name, set from a localization key by the caller.")]
        [SerializeField] private TMP_Text nameText;

        private static BossHealthBarUI instance;

        private Health bossHealth;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate BossHealthBarUI detected; disabling extra instance.", this);
                enabled = false;
                return;
            }
            instance = this;

            if (barRoot != null)
            {
                barRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>Binds the bar to a boss and shows it. Safe to call when no bar exists in the scene.</summary>
        public static void Show(Health health, string displayName)
        {
            if (instance == null || health == null)
            {
                return;
            }

            instance.bossHealth = health;
            if (instance.nameText != null)
            {
                instance.nameText.text = displayName;
            }
            if (instance.barRoot != null)
            {
                instance.barRoot.SetActive(true);
            }
        }

        /// <summary>Unbinds and hides the bar. Safe to call when no bar exists in the scene.</summary>
        public static void HideBar()
        {
            if (instance == null)
            {
                return;
            }

            instance.bossHealth = null;
            if (instance.barRoot != null)
            {
                instance.barRoot.SetActive(false);
            }
        }

        private void Update()
        {
            if (bossHealth == null)
            {
                return;
            }

            if (slider != null && bossHealth.MaxHealth > 0f)
            {
                slider.value = bossHealth.CurrentHealth / bossHealth.MaxHealth;
            }

            if (bossHealth.IsDead)
            {
                HideBar();
            }
        }
    }
}
