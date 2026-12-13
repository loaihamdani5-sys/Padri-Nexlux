using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using LegacyRP.Configuration;
using LegacyRP.Core;
using LegacyRP.Localization;

namespace LegacyRP.UI {
    /// <summary>
    /// UI adapter for choosing a game server and a separate interface language.
    /// The selected server is only a client navigation choice; a backend must
    /// still validate availability and authorize the connection.
    /// </summary>
    public sealed class LegacyServerSelectionController : MonoBehaviour {
        [Header("Server selection")]
        [SerializeField] private TMP_Dropdown serverDropdown;
        [SerializeField] private Button confirmServerButton;
        [SerializeField] private TMP_Text serverStatusText;

        [Header("Interface language (independent of server)")]
        [SerializeField] private TMP_Dropdown languageDropdown;
        [SerializeField] private TMP_Text languageStatusText;

        private LegacySession session;
        private bool initialized;
        private readonly List<LegacyServer> serverOptions = new List<LegacyServer>();
        private readonly List<LegacyLanguage> languageOptions = new List<LegacyLanguage>();

        public event Action<LegacyServer> ServerConfirmed;
        public event Action<LegacyLanguage> InterfaceLanguageChanged;

        /// <summary>Call after account authentication, before showing this screen.</summary>
        public void Initialize(LegacySession activeSession) {
            if (activeSession == null) throw new ArgumentNullException(nameof(activeSession));
            session = activeSession;
            BuildServerOptions();
            BuildLanguageOptions();
            initialized = true;
            RefreshStatus();
        }

        private void Awake() {
            if (confirmServerButton != null)
                confirmServerButton.onClick.AddListener(ConfirmServerSelection);
            if (serverDropdown != null)
                serverDropdown.onValueChanged.AddListener(OnServerIndexChanged);
            if (languageDropdown != null)
                languageDropdown.onValueChanged.AddListener(OnLanguageIndexChanged);
        }

        private void OnDestroy() {
            if (confirmServerButton != null)
                confirmServerButton.onClick.RemoveListener(ConfirmServerSelection);
            if (serverDropdown != null)
                serverDropdown.onValueChanged.RemoveListener(OnServerIndexChanged);
            if (languageDropdown != null)
                languageDropdown.onValueChanged.RemoveListener(OnLanguageIndexChanged);
        }

        private void BuildServerOptions() {
            serverOptions.Clear();
            List<TMP_Dropdown.OptionData> labels = new List<TMP_Dropdown.OptionData>();
            foreach (LegacyServer server in LegacyServerCatalog.AvailableServers) {
                serverOptions.Add(server);
                labels.Add(new TMP_Dropdown.OptionData(LegacyServerCatalog.DisplayName(server)));
            }
            if (serverDropdown != null) {
                serverDropdown.ClearOptions();
                serverDropdown.AddOptions(labels);
                serverDropdown.SetValueWithoutNotify(0);
                serverDropdown.RefreshShownValue();
            }
        }

        private void BuildLanguageOptions() {
            languageOptions.Clear();
            List<TMP_Dropdown.OptionData> labels = new List<TMP_Dropdown.OptionData>();
            languageOptions.Add(LegacyLanguage.Arabic);
            labels.Add(new TMP_Dropdown.OptionData("العربية"));
            languageOptions.Add(LegacyLanguage.Turkish);
            labels.Add(new TMP_Dropdown.OptionData("Türkçe"));
            languageOptions.Add(LegacyLanguage.English);
            labels.Add(new TMP_Dropdown.OptionData("English"));

            LegacyLanguage current = LegacyLocalizationService.Instance != null
                ? LegacyLocalizationService.Instance.CurrentLanguage
                : LegacyLanguage.English;
            int selectedIndex = languageOptions.IndexOf(current);
            if (languageDropdown != null) {
                languageDropdown.ClearOptions();
                languageDropdown.AddOptions(labels);
                languageDropdown.SetValueWithoutNotify(Mathf.Max(0, selectedIndex));
                languageDropdown.RefreshShownValue();
            }
        }

        private void OnServerIndexChanged(int index) {
            RefreshStatus();
        }

        private void OnLanguageIndexChanged(int index) {
            if (!initialized || index < 0 || index >= languageOptions.Count) return;
            LegacyLanguage language = languageOptions[index];
            LegacyLocalizationService localization = LegacyLocalizationService.Instance;
            if (localization != null) localization.SetLanguage(language);
            InterfaceLanguageChanged?.Invoke(language);
            RefreshStatus();
        }

        public void ConfirmServerSelection() {
            if (!initialized || session == null) {
                SetServerStatus("Selection screen is not initialized.");
                return;
            }
            int index = serverDropdown != null ? serverDropdown.value : 0;
            if (index < 0 || index >= serverOptions.Count) {
                SetServerStatus("Choose a valid server.");
                return;
            }
            LegacyServer selected = serverOptions[index];
            if (!session.SelectServer(selected)) {
                SetServerStatus("Sign in before selecting a server.");
                return;
            }
            SetServerStatus("Selected: " + LegacyServerCatalog.DisplayName(selected));
            ServerConfirmed?.Invoke(selected);
        }

        private void RefreshStatus() {
            if (!initialized) return;
            int serverIndex = serverDropdown != null ? serverDropdown.value : 0;
            if (serverIndex >= 0 && serverIndex < serverOptions.Count)
                SetServerStatus("Selected: " + LegacyServerCatalog.DisplayName(serverOptions[serverIndex]));

            int languageIndex = languageDropdown != null ? languageDropdown.value : -1;
            if (languageIndex >= 0 && languageIndex < languageOptions.Count)
                SetLanguageStatus("Interface: " + LanguageDisplayName(languageOptions[languageIndex]));
        }

        private static string LanguageDisplayName(LegacyLanguage language) {
            switch (language) {
                case LegacyLanguage.Arabic: return "العربية";
                case LegacyLanguage.Turkish: return "Türkçe";
                default: return "English";
            }
        }

        private void SetServerStatus(string message) {
            if (serverStatusText != null) serverStatusText.text = message;
        }

        private void SetLanguageStatus(string message) {
            if (languageStatusText != null) languageStatusText.text = message;
        }
    }
}