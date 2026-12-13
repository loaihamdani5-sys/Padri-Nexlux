using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace LegacyRP.UI {
    public enum LegacyPhoneApp {
        Home, Contacts, Messages, Calls, Bank, Wallet, Map, Garage,
        Jobs, Services, Market, News, Camera, Gallery, Settings
    }

    [Serializable]
    public sealed class LegacyPhoneAppPanel {
        public LegacyPhoneApp app;
        public GameObject panel;
    }

    /// <summary>
    /// Client-side phone shell and navigation. App panels are presentation only;
    /// calls, banking, GPS, garage and other data must be connected to trusted services.
    /// </summary>
    public sealed class LegacyMobilePhoneController : MonoBehaviour {
        [Header("LEGACY phone shell")]
        [SerializeField] private GameObject phoneRoot;
        [SerializeField] private GameObject homePanel;
        [SerializeField] private TMP_Text appTitle;
        [SerializeField] private LegacyPhoneAppPanel[] appPanels;
        [Header("Gameplay input")]
        [SerializeField] private MobilePlayerInputBridge inputBridge;
        [SerializeField] private bool closeWithEscape = true;

        private readonly Dictionary<LegacyPhoneApp, GameObject> panelLookup =
            new Dictionary<LegacyPhoneApp, GameObject>();
        private LegacyPhoneApp currentApp = LegacyPhoneApp.Home;
        private bool isOpen;

        public bool IsOpen => isOpen;
        public LegacyPhoneApp CurrentApp => currentApp;
        public event Action<LegacyPhoneApp> AppOpened;
        public event Action PhoneClosed;

        private void Awake() {
            panelLookup.Clear();
            if (appPanels != null) {
                foreach (LegacyPhoneAppPanel item in appPanels) {
                    if (item == null || item.panel == null || item.app == LegacyPhoneApp.Home)
                        continue;
                    panelLookup[item.app] = item.panel;
                    item.panel.SetActive(false);
                }
            }
            if (homePanel != null) homePanel.SetActive(true);
            if (phoneRoot != null) phoneRoot.SetActive(false);
            isOpen = false;
        }

        private void Update() {
            if (closeWithEscape && isOpen && Input.GetKeyDown(KeyCode.Escape))
                Back();
        }

        public void TogglePhone() {
            if (isOpen) ClosePhone();
            else OpenPhone();
        }

        public void OpenPhone() {
            if (isOpen) return;
            isOpen = true;
            if (phoneRoot != null) phoneRoot.SetActive(true);
            if (inputBridge != null) inputBridge.SetGameplayInputEnabled(false);
            ShowHome();
        }

        public void ClosePhone() {
            if (!isOpen) return;
            isOpen = false;
            if (phoneRoot != null) phoneRoot.SetActive(false);
            if (inputBridge != null) inputBridge.SetGameplayInputEnabled(true);
            PhoneClosed?.Invoke();
        }

        public void Back() {
            if (!isOpen) return;
            if (currentApp != LegacyPhoneApp.Home) ShowHome();
            else ClosePhone();
        }

        public void ShowHome() {
            if (!isOpen) return;
            SetAllAppPanels(false);
            if (homePanel != null) homePanel.SetActive(true);
            currentApp = LegacyPhoneApp.Home;
            SetTitle("LEGACY");
            AppOpened?.Invoke(currentApp);
        }

        public void OpenApp(LegacyPhoneApp app) {
            if (!isOpen || app == LegacyPhoneApp.Home) return;
            if (!panelLookup.TryGetValue(app, out GameObject target) || target == null)
                return;
            SetAllAppPanels(false);
            if (homePanel != null) homePanel.SetActive(false);
            target.SetActive(true);
            currentApp = app;
            SetTitle(app.ToString());
            AppOpened?.Invoke(app);
        }

        public void OpenContacts() => OpenApp(LegacyPhoneApp.Contacts);
        public void OpenMessages() => OpenApp(LegacyPhoneApp.Messages);
        public void OpenCalls() => OpenApp(LegacyPhoneApp.Calls);
        public void OpenBank() => OpenApp(LegacyPhoneApp.Bank);
        public void OpenWallet() => OpenApp(LegacyPhoneApp.Wallet);
        public void OpenMap() => OpenApp(LegacyPhoneApp.Map);
        public void OpenGarage() => OpenApp(LegacyPhoneApp.Garage);
        public void OpenJobs() => OpenApp(LegacyPhoneApp.Jobs);
        public void OpenServices() => OpenApp(LegacyPhoneApp.Services);
        public void OpenMarket() => OpenApp(LegacyPhoneApp.Market);
        public void OpenNews() => OpenApp(LegacyPhoneApp.News);
        public void OpenCamera() => OpenApp(LegacyPhoneApp.Camera);
        public void OpenGallery() => OpenApp(LegacyPhoneApp.Gallery);
        public void OpenSettings() => OpenApp(LegacyPhoneApp.Settings);

        private void SetAllAppPanels(bool active) {
            foreach (GameObject panel in panelLookup.Values)
                if (panel != null) panel.SetActive(active);
        }

        private void SetTitle(string value) {
            if (appTitle != null) appTitle.text = value;
        }

        private void OnDisable() {
            if (isOpen) {
                isOpen = false;
                if (inputBridge != null) inputBridge.SetGameplayInputEnabled(true);
            }
        }
    }
}
