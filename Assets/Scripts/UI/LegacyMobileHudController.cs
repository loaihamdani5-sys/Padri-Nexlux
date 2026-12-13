using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LegacyRP.UI {
    /// <summary>
    /// Binds local HUD data to Unity UI. Gameplay/network systems should update this
    /// controller only after validating server snapshots; this component is not an authority.
    /// </summary>
    public sealed class LegacyMobileHudController : MonoBehaviour {
        [Header("Identity")]
        [SerializeField] private TMP_Text playerNameText;
        [SerializeField] private TMP_Text serverNameText;
        [SerializeField] private TMP_Text cashText;
        [Header("Vitals")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private Slider armorBar;
        [SerializeField] private Slider staminaBar;
        [SerializeField] private TMP_Text healthValueText;
        [SerializeField] private TMP_Text armorValueText;
        [Header("Optional status")]
        [SerializeField] private GameObject lowHealthWarning;
        public event Action PhonePressed;
        public event Action InventoryPressed;
        public event Action InteractionPressed;
        public event Action VehiclePressed;
        public event Action MapPressed;
        private readonly LegacyPlayerHudState state = new LegacyPlayerHudState();
        private void Awake() {
            ConfigureSlider(healthBar);
            ConfigureSlider(armorBar);
            ConfigureSlider(staminaBar);
            Refresh();
        }
        public void ApplySnapshot(LegacyPlayerHudSnapshot snapshot) {
            state.SetVitals(snapshot.Health, snapshot.Armor, snapshot.Stamina);
            state.SetCash(snapshot.Cash);
            state.SetIdentity(snapshot.PlayerName, snapshot.ServerName);
            Refresh();
        }

        [Obsolete("Use ApplySnapshot(LegacyPlayerHudSnapshot) after validating a server snapshot.")]
        public void ApplySnapshot(LegacyPlayerHudSnapshot snapshot) {
            state.SetVitals(snapshot.Health, snapshot.Armor, snapshot.Stamina);
            state.SetCash(snapshot.Cash);
            state.SetIdentity(snapshot.PlayerName, snapshot.ServerName);
            Refresh();
        }

        public void ApplySnapshot(float health, float armor, float stamina, int cash, string playerName, string serverName) {
            ApplySnapshot(new LegacyPlayerHudSnapshot(health, armor, stamina, cash, playerName, serverName));
        }
        public void SetVitals(float health, float armor, float stamina) {
            state.SetVitals(health, armor, stamina);
            Refresh();
        }
        public void OnPhoneButton() => PhonePressed?.Invoke();
        public void OnInventoryButton() => InventoryPressed?.Invoke();
        public void OnInteractionButton() => InteractionPressed?.Invoke();
        public void OnVehicleButton() => VehiclePressed?.Invoke();
        public void OnMapButton() => MapPressed?.Invoke();
        private static void ConfigureSlider(Slider slider) {
            if (!slider) return;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = false;
        }
        private void Refresh() {
            SetSlider(healthBar, state.Health);
            SetSlider(armorBar, state.Armor);
            SetSlider(staminaBar, state.Stamina);
            if (playerNameText) playerNameText.text = state.PlayerName;
            if (serverNameText) serverNameText.text = state.ServerName;
            if (cashText) cashText.text = "$" + state.Cash.ToString("N0");
            if (healthValueText) healthValueText.text = Mathf.RoundToInt(state.Health).ToString();
            if (armorValueText) armorValueText.text = Mathf.RoundToInt(state.Armor).ToString();
            if (lowHealthWarning) lowHealthWarning.SetActive(state.Health <= 20f);
        }
        private static void SetSlider(Slider slider, float value) {
            if (slider) slider.SetValueWithoutNotify(value);
        }
    }
}