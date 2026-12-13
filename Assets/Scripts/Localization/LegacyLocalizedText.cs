using TMPro;
using UnityEngine;

namespace LegacyRP.Localization {
    /// <summary>Updates one TMP label whenever the selected UI language changes.</summary>
    [DisallowMultipleComponent]
    public sealed class LegacyLocalizedText : MonoBehaviour {
        [SerializeField] private TMP_Text target;
        [SerializeField] private LegacyTextKey textKey;

        private void Reset() {
            target = GetComponent<TMP_Text>();
        }

        private void OnEnable() {
            if (target == null) target = GetComponent<TMP_Text>();
            if (LegacyLocalizationService.Instance != null)
                LegacyLocalizationService.Instance.LanguageChanged += Refresh;
            Refresh(LegacyLocalizationService.Instance != null
                ? LegacyLocalizationService.Instance.CurrentLanguage
                : LegacyLanguage.English);
        }

        private void OnDisable() {
            if (LegacyLocalizationService.Instance != null)
                LegacyLocalizationService.Instance.LanguageChanged -= Refresh;
        }

        public void SetKey(LegacyTextKey key) {
            textKey = key;
            Refresh(LegacyLocalizationService.Instance != null
                ? LegacyLocalizationService.Instance.CurrentLanguage
                : LegacyLanguage.English);
        }

        private void Refresh(LegacyLanguage language) {
            if (target == null) return;
            LegacyLocalizationService service = LegacyLocalizationService.Instance;
            if (service != null) target.text = service.Get(textKey);
        }
    }
}
