using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LegacyRP.UI {
    public enum LegacyMobileAction {
        Sprint, Jump, Crouch, Attack, Aim, Interact, Reload, SwitchWeapon,
        Handbrake, VehicleAccelerate, VehicleBrake, VehicleLeft, VehicleRight
    }

    /// <summary>
    /// Multitouch press/release bridge for mobile HUD buttons.
    /// Gameplay systems subscribe to these events; this component does not fake
    /// jump, combat or vehicle functionality when no gameplay handler is connected.
    /// </summary>
    public sealed class LegacyMobileActionButton : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
        [SerializeField] private LegacyMobileAction action;
        [SerializeField] private MobilePlayerInputBridge inputBridge;
        [SerializeField] private LegacyRP.Player.LegacyPlayerLifeController lifeController;

        public event Action<LegacyMobileAction> Pressed;
        public event Action<LegacyMobileAction> Released;
        private bool held;

        public void OnPointerDown(PointerEventData eventData) {
            if (held || (lifeController != null && lifeController.IsDead)) return;
            held = true;
            if (action == LegacyMobileAction.Sprint && inputBridge != null)
                inputBridge.SetSprint(true);
            Pressed?.Invoke(action);
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void OnDisable() => Release();

        private void Release() {
            if (!held) return;
            held = false;
            if (action == LegacyMobileAction.Sprint && inputBridge != null)
                inputBridge.SetSprint(false);
            Released?.Invoke(action);
        }
    }
}
