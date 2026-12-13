using TMPro;
using UnityEngine;

namespace LegacyRP.Localization {
    /// <summary>Updates one TMP label whenever the selected UI language changes.</summary>
    [DisallowMultipleComponent]
    public sealed class LegacyLocalizedText : MonoBehaviour {
        [SerializeField] private TMP_Text target;
        [SerializeField] private LegacyTextKey textKey;
        private LegacyLocalizationService subscribedService;

        private void Reset() {
            target = GetComponent<TMP_Text>();
        }

        private void Awake() {
            if (target == null) target = GetComponent<TMP_Text>();
        }

        private void OnEnable() {
            SubscribeToService();
            Refresh();
        }

        private void Start() {
            // Start runs after scene Awake calls, so this also handles a service
            // whose execution order placed its Awake after this label's OnEnable.
            SubscribeToService();
            Refresh();
        }

        private void OnDisable() {
            UnsubscribeFromService();
        }

        public void SetKey(LegacyTextKey key) {
            textKey = key;
            Refresh();
        }

        private void SubscribeToService() {
            LegacyLocalizationService current = LegacyLocalizationService.Instance;
            if (current == null || subscribedService == current) return;
            UnsubscribeFromService();
            subscribedService = current;
            subscribedService.LanguageChanged += HandleLanguageChanged;
        }

        private void UnsubscribeFromService() {
            if (subscribedService == null) return;
            subscribedService.LanguageChanged -= HandleLanguageChanged;
            subscribedService = null;
        }

        private void HandleLanguageChanged(LegacyLanguage language) {
            Refresh();
        }

        private void Refresh() {
            if (target == null) return;
            LegacyLocalizationService service = LegacyLocalizationService.Instance;
            if (service != null) target.text = service.Get(textKey);
        }
    }
}
