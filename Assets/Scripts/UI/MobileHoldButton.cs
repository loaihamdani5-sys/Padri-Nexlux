using UnityEngine;
using UnityEngine.EventSystems;

namespace LegacyRP.UI {
    public sealed class MobileHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
        [SerializeField] private MobilePlayerInputBridge inputBridge;
        public void SetBridge(MobilePlayerInputBridge bridge) { inputBridge = bridge; }
        public void OnPointerDown(PointerEventData eventData) { if (inputBridge) inputBridge.SetSprint(true); }
        public void OnPointerUp(PointerEventData eventData) { if (inputBridge) inputBridge.SetSprint(false); }
        public void OnPointerExit(PointerEventData eventData) { if (inputBridge) inputBridge.SetSprint(false); }
        private void OnDisable() { if (inputBridge) inputBridge.SetSprint(false); }
    }
}