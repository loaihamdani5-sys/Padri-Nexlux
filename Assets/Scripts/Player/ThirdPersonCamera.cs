using UnityEngine;
using UnityEngine.EventSystems;

namespace LegacyRP.Player {
    public sealed class ThirdPersonCamera : MonoBehaviour {
        [Header("Target and follow")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, -4.5f);
        [SerializeField] private float followSharpness = 12f;
        [SerializeField] private float lookHeight = 1.5f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float touchSensitivity = 0.12f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private bool ignoreTouchesOverUI = true;

        [Header("Camera collision")]
        [SerializeField] private bool preventWallClipping = true;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.2f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.08f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private float yaw;
        private float pitch = 12f;
        private int activeFinger = -1;
        private Vector2 lastTouch;

        private void LateUpdate() {
            ReadLookInput();
            if (target == null) return;

            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * lookHeight;
            Vector3 desired = target.position + orbit * offset;

            if (preventWallClipping) {
                Vector3 ray = desired - focus;
                float distance = ray.magnitude;
                if (distance > 0.001f && Physics.SphereCast(
                    focus, collisionRadius, ray.normalized, out RaycastHit hit,
                    distance, collisionLayers, QueryTriggerInteraction.Ignore)) {
                    desired = focus + ray.normalized * Mathf.Max(0.05f, hit.distance - collisionPadding);
                }
            }

            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, blend);
            transform.LookAt(focus);
        }

        private void ReadLookInput() {
#if UNITY_EDITOR || UNITY_STANDALONE
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity * 30f;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * 20f;
#else
            if (Input.touchCount == 0) {
                activeFinger = -1;
                return;
            }

            for (int i = 0; i < Input.touchCount; i++) {
                Touch touch = Input.GetTouch(i);
                if (touch.position.x < Screen.width * 0.48f) continue;

                if (touch.phase == TouchPhase.Began && activeFinger == -1) {
                    if (ignoreTouchesOverUI && EventSystem.current != null &&
                        EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                        continue;
                    activeFinger = touch.fingerId;
                    lastTouch = touch.position;
                } else if (touch.fingerId == activeFinger) {
                    if (touch.phase == TouchPhase.Moved) {
                        Vector2 delta = touch.position - lastTouch;
                        yaw += delta.x * touchSensitivity;
                        pitch -= delta.y * touchSensitivity;
                        lastTouch = touch.position;
                    }
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                        activeFinger = -1;
                }
            }
#endif
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        public void SetTarget(Transform value) {
            target = value;
            activeFinger = -1;
        }

        public void SetLookAngles(float newYaw, float newPitch) {
            yaw = newYaw;
            pitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
        }
    }
}