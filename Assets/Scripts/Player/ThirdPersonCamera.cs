using UnityEngine;
namespace LegacyRP.Player {
 public sealed class ThirdPersonCamera : MonoBehaviour {
  [SerializeField] private Transform target;
  [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, -4.5f);
  [SerializeField] private float followSharpness = 12f;
  [SerializeField] private float lookHeight = 1.5f;
  [SerializeField] private float mouseSensitivity = 2f;
  [SerializeField] private float minPitch = -25f;
  [SerializeField] private float maxPitch = 65f;
  private float yaw;
  private float pitch = 12f;
  private int activeFinger = -1;
  private Vector2 lastTouch;
  private void LateUpdate() {
   ReadLookInput();
   if (!target) return;
   Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
   Vector3 desired = target.position + orbit * offset;
   float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
   transform.position = Vector3.Lerp(transform.position, desired, blend);
   transform.LookAt(target.position + Vector3.up * lookHeight);
  }
  private void ReadLookInput() {
#if UNITY_EDITOR || UNITY_STANDALONE
   yaw += Input.GetAxis("Mouse X") * mouseSensitivity * 30f;
   pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * 20f;
#else
   if (Input.touchCount == 0) { activeFinger = -1; return; }
   for (int i = 0; i < Input.touchCount; i++) {
    Touch touch = Input.GetTouch(i);
    if (touch.position.x < Screen.width * 0.48f) continue;
    if (touch.phase == TouchPhase.Began && activeFinger == -1) {
     activeFinger = touch.fingerId; lastTouch = touch.position;
    } else if (touch.fingerId == activeFinger) {
     if (touch.phase == TouchPhase.Moved) {
      Vector2 delta = touch.position - lastTouch;
      yaw += delta.x * 0.12f; pitch -= delta.y * 0.10f; lastTouch = touch.position;
     }
     if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) activeFinger = -1;
    }
   }
#endif
   pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
  }
  public void SetTarget(Transform value) { target = value; }
 }
}
