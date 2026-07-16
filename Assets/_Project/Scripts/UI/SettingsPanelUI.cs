using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Core;

namespace AshenVeil.UI
{
    /// <summary>
    /// Settings overlay (main-menu slice): master volume slider, UI/font size slider and a
    /// language row. Values read from and write to <see cref="GameSettings"/>, so they persist
    /// (PlayerPrefs) and apply live — volume through AudioListener, UI scale through the canvas
    /// scalers, language through Unity Localization. Only English and Korean are selectable for
    /// the demo; the ja/zh buttons are wired but non-interactable (grayed out) until those
    /// locales are translated (Docs/10: ja/zh tables exist but are empty).
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the SettingsPanel object under MainMenu_Canvas in 00_MainMenu
    /// (created by AshenVeil > Setup > Build Main Menu Scene).
    /// </summary>
    public class SettingsPanelUI : MonoBehaviour
    {
        [Serializable]
        public struct LanguageButton
        {
            [Tooltip("Locale code this button selects (\"en\", \"ko\", \"ja\", \"zh-Hans\", \"zh-Hant\").")]
            public string localeCode;

            [Tooltip("UiTextSource key for the button label (e.g. ui.settings.lang_en).")]
            public string labelKey;

            [Tooltip("The button. Non-selectable languages are built non-interactable.")]
            public Button button;

            [Tooltip("The button's label text.")]
            public TMP_Text label;
        }

        [Tooltip("Panel title, filled from ui.settings.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Master volume row label, filled from ui.settings.volume.")]
        [SerializeField] private TMP_Text volumeLabel;

        [Tooltip("Master volume slider (0..1). Applies live via GameSettings.")]
        [SerializeField] private Slider volumeSlider;

        [Tooltip("Master volume percentage readout (e.g. 80%).")]
        [SerializeField] private TMP_Text volumeValueText;

        [Tooltip("UI/font size row label, filled from ui.settings.ui_scale.")]
        [SerializeField] private TMP_Text uiScaleLabel;

        [Tooltip("UI/font size slider (GameSettings.MinUiScale..MaxUiScale). Applies live.")]
        [SerializeField] private Slider uiScaleSlider;

        [Tooltip("UI/font size percentage readout (e.g. 110%).")]
        [SerializeField] private TMP_Text uiScaleValueText;

        [Tooltip("Language row label, filled from ui.settings.language.")]
        [SerializeField] private TMP_Text languageLabel;

        [Tooltip("One entry per selectable language, in display order.")]
        [SerializeField] private LanguageButton[] languageButtons;

        [Tooltip("Close button; hides the panel.")]
        [SerializeField] private Button closeButton;

        [Tooltip("Close button label, filled from ui.settings.close.")]
        [SerializeField] private TMP_Text closeLabel;

        // Label tint for the currently selected language vs the other selectable ones.
        private static readonly Color SelectedLangColor = new Color(0.95f, 0.65f, 0.25f, 1f);
        private static readonly Color NormalLangColor = new Color(0.88f, 0.85f, 0.80f, 1f);

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
            if (uiScaleSlider != null)
            {
                uiScaleSlider.minValue = GameSettings.MinUiScale;
                uiScaleSlider.maxValue = GameSettings.MaxUiScale;
                uiScaleSlider.SetValueWithoutNotify(GameSettings.UiScale);
                uiScaleSlider.onValueChanged.AddListener(OnUiScaleChanged);
            }
            if (languageButtons != null)
            {
                foreach (LanguageButton lang in languageButtons)
                {
                    if (lang.button == null)
                    {
                        continue;
                    }
                    string code = lang.localeCode;
                    lang.button.onClick.AddListener(() => OnLanguagePicked(code));
                }
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            }

            RefreshValueReadouts();
            RefreshLanguageHighlight();
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        private void OnVolumeChanged(float value)
        {
            GameSettings.SetMasterVolume(value);
            RefreshValueReadouts();
        }

        private void OnUiScaleChanged(float value)
        {
            GameSettings.SetUiScale(value);
            RefreshValueReadouts();
        }

        private void OnLanguagePicked(string code)
        {
            GameSettings.SetLocale(code);
            RefreshLanguageHighlight();
        }

        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.settings.title");
            }
            if (volumeLabel != null)
            {
                volumeLabel.text = UiTextSource.Get("ui.settings.volume");
            }
            if (uiScaleLabel != null)
            {
                uiScaleLabel.text = UiTextSource.Get("ui.settings.ui_scale");
            }
            if (languageLabel != null)
            {
                languageLabel.text = UiTextSource.Get("ui.settings.language");
            }
            if (closeLabel != null)
            {
                closeLabel.text = UiTextSource.Get("ui.settings.close");
            }
            if (languageButtons != null)
            {
                foreach (LanguageButton lang in languageButtons)
                {
                    if (lang.label != null && !string.IsNullOrEmpty(lang.labelKey))
                    {
                        lang.label.text = UiTextSource.Get(lang.labelKey);
                    }
                }
            }
            RefreshLanguageHighlight();
        }

        private void RefreshValueReadouts()
        {
            if (volumeValueText != null)
            {
                volumeValueText.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";
            }
            if (uiScaleValueText != null)
            {
                uiScaleValueText.text = Mathf.RoundToInt(GameSettings.UiScale * 100f) + "%";
            }
        }

        private void RefreshLanguageHighlight()
        {
            if (languageButtons == null)
            {
                return;
            }
            // Empty saved code = system locale; highlight nothing rather than guessing.
            string selected = GameSettings.LocaleCode;
            foreach (LanguageButton lang in languageButtons)
            {
                if (lang.label == null)
                {
                    continue;
                }
                bool isSelected = !string.IsNullOrEmpty(selected) && lang.localeCode == selected;
                bool selectable = lang.button != null && lang.button.interactable;
                Color color = isSelected ? SelectedLangColor : NormalLangColor;
                if (!selectable)
                {
                    color.a = 0.35f;
                }
                lang.label.color = color;
            }
        }
    }
}
