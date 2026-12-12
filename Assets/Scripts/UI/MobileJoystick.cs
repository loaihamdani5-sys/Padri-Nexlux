using UnityEngine;
using UnityEngine.EventSystems;
namespace LegacyRP.UI {
 public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
  [SerializeField] private RectTransform background;
  [SerializeField] private RectTransform handle;
  [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;
  public Vector2 Value { get; private set; }
  private void Awake() {
   if (!background) background = transform as RectTransform;
   if (!handle && transform.childCount > 0) handle = transform.GetChild(0) as RectTransform;
  }
  public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }
  public void OnDrag(PointerEventData eventData) {
   if (!background) return;
   RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 local);
   Vector2 half = background.rect.size * 0.5f;
   Value = new Vector2(half.x > 0 ? local.x / half.x : 0, half.y > 0 ? local.y / half.y : 0);
   Value = Vector2.ClampMagnitude(Value, 1f);
   if (handle) handle.anchoredPosition = new Vector2(Value.x * half.x * handleRange, Value.y * half.y * handleRange);
  }
  public void OnPointerUp(PointerEventData eventData) {
   Value = Vector2.zero;
   if (handle) handle.anchoredPosition = Vector2.zero;
  }
 }
}
