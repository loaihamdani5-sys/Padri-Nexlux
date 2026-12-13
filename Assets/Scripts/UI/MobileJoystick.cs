using UnityEngine;
using UnityEngine.EventSystems;

namespace LegacyRP.UI {
    public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;

        public Vector2 Value { get; private set; }

        private void Awake() {
            if (background == null) background = transform as RectTransform;
            if (handle == null && transform.childCount > 0)
                handle = transform.GetChild(0) as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData) {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData) {
            if (background == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 local))
                return;

            Vector2 half = background.rect.size * 0.5f;
            Value = new Vector2(
                half.x > 0f ? local.x / half.x : 0f,
                half.y > 0f ? local.y / half.y : 0f);
            Value = Vector2.ClampMagnitude(Value, 1f);

            if (handle != null)
                handle.anchoredPosition = new Vector2(
                    Value.x * half.x * handleRange,
                    Value.y * half.y * handleRange);
        }

        public void OnPointerUp(PointerEventData eventData) {
            ResetJoystick();
        }

        private void OnDisable() {
            ResetJoystick();
        }

        private void ResetJoystick() {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}