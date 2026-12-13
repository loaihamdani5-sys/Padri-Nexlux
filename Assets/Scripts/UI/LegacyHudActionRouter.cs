using System;
using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>
    /// Routes HUD button events to installed gameplay panels.
    /// Assign real feature handlers in the Inspector; no feature is fabricated here.
    /// </summary>
    public sealed class LegacyHudActionRouter : MonoBehaviour {
        [SerializeField] private LegacyMobileHudController hud;
        [SerializeField] private LegacyRP.Player.LegacyPlayerLifeController lifeController;

        public event Action PhoneRequested;
        public event Action InventoryRequested;
        public event Action InteractionRequested;
        public event Action VehicleRequested;
        public event Action MapRequested;

        private void OnEnable() {
            if (hud == null) return;
            hud.PhonePressed += HandlePhone;
            hud.InventoryPressed += HandleInventory;
            hud.InteractionPressed += HandleInteraction;
            hud.VehiclePressed += HandleVehicle;
            hud.MapPressed += HandleMap;
        }

        private void OnDisable() {
            if (hud == null) return;
            hud.PhonePressed -= HandlePhone;
            hud.InventoryPressed -= HandleInventory;
            hud.InteractionPressed -= HandleInteraction;
            hud.VehiclePressed -= HandleVehicle;
            hud.MapPressed -= HandleMap;
        }

        private bool CanUseWorldActions => lifeController == null || !lifeController.IsDead;

        private void HandlePhone() => PhoneRequested?.Invoke();
        private void HandleInventory() => InventoryRequested?.Invoke();
        private void HandleInteraction() {
            if (CanUseWorldActions) InteractionRequested?.Invoke();
        }
        private void HandleVehicle() {
            if (CanUseWorldActions) VehicleRequested?.Invoke();
        }
        private void HandleMap() => MapRequested?.Invoke();
    }
}
