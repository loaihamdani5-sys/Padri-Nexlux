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
            LegacyLocalizationService.ServiceReady += HandleServiceReady;
            SubscribeToService(LegacyLocalizationService.Instance);
            Refresh();
        }

        private void Start() {
            SubscribeToService(LegacyLocalizationService.Instance);
            Refresh();
        }

        private void OnDisable() {
            LegacyLocalizationService.ServiceReady -= HandleServiceReady;
            UnsubscribeFromService();
        }

        public void SetKey(LegacyTextKey key) {
            textKey = key;
            Refresh();
        }

        private void HandleServiceReady(LegacyLocalizationService service) {
            SubscribeToService(service);
            Refresh();
        }

        private void SubscribeToService(LegacyLocalizationService service) {
            if (service == null || subscribedService == service) return;
            UnsubscribeFromService();
            subscribedService = service;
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
