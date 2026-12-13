using UnityEngine;
using LegacyRP.Core;
using LegacyRP.Player;
using LegacyRP.UI;

namespace LegacyRP.World {
    /// <summary>
    /// Coordinates the local transition from character selection into gameplay.
    /// Call CompleteAuthorizedSpawn only after the networking layer has verified
    /// the selected character and accepted the spawn with the authoritative server.
    /// This component is not itself an authorization or networking system.
    /// </summary>
    public sealed class LegacyWorldEntryController : MonoBehaviour {
        [Header("Session")]
        [SerializeField] private LegacySession session;

        [Header("Player")]
        [SerializeField] private GameObject playerRoot;
        [SerializeField] private ThirdPersonController playerController;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private ThirdPersonCamera gameplayCamera;
        [SerializeField] private MobilePlayerInputBridge mobileInputBridge;

        [Header("Gameplay presentation")]
        [SerializeField] private GameObject gameplayCameraRoot;
        [SerializeField] private GameObject gameplayHudRoot;
        [SerializeField] private GameObject characterSelectionRoot;
        [SerializeField] private GameObject connectingOverlay;

        private bool enteredWorld;

        private void Awake() {
            if (playerRoot != null) playerRoot.SetActive(false);
            if (gameplayCameraRoot != null) gameplayCameraRoot.SetActive(false);
            if (gameplayHudRoot != null) gameplayHudRoot.SetActive(false);
            if (connectingOverlay != null) connectingOverlay.SetActive(false);
            if (playerController != null) playerController.enabled = false;
        }

        /// <summary>
        /// Show a connecting state while the network layer requests an authorized spawn.
        /// </summary>
        public bool BeginSpawnRequest() {
            if (enteredWorld || session == null ||
                session.State != LegacyFlowState.CharacterSelected)
                return false;
            if (connectingOverlay != null) connectingOverlay.SetActive(true);
            return true;
        }

        /// <summary>
        /// Complete entry using a spawn transform received from the authoritative server.
        /// The caller must verify the server response and character ownership first.
        /// </summary>
        public bool CompleteAuthorizedSpawn(Vector3 position, Quaternion rotation) {
            if (enteredWorld || session == null ||
                session.State != LegacyFlowState.CharacterSelected)
                return false;

            if (playerRoot == null || playerController == null) {
                SetConnecting(false);
                Debug.LogError("LEGACY RP: Player root and controller must be assigned before world entry.");
                return false;
            }

            if (!IsFinite(position) || !IsValidRotation(rotation)) {
                SetConnecting(false);
                Debug.LogError("LEGACY RP: Rejected invalid server spawn transform.");
                return false;
            }

            bool wasActive = playerRoot.activeSelf;
            bool controllerWasEnabled = characterController != null && characterController.enabled;
            if (!wasActive) playerRoot.SetActive(true);

            if (characterController != null) characterController.enabled = false;
            playerRoot.transform.SetPositionAndRotation(position, rotation);

            if (!session.EnterWorld()) {
                if (characterController != null) characterController.enabled = controllerWasEnabled;
                if (!wasActive) playerRoot.SetActive(false);
                SetConnecting(false);
                return false;
            }

            if (characterController != null) characterController.enabled = controllerWasEnabled;

            enteredWorld = true;
            if (gameplayCamera != null) {
                gameplayCamera.SetTarget(playerRoot.transform);
                playerController.SetCamera(gameplayCamera.transform);
            }
            if (mobileInputBridge != null) mobileInputBridge.SetPlayer(playerController);
            playerController.enabled = true;
            if (gameplayCameraRoot != null) gameplayCameraRoot.SetActive(true);
            if (gameplayHudRoot != null) gameplayHudRoot.SetActive(true);
            if (characterSelectionRoot != null) characterSelectionRoot.SetActive(false);
            SetConnecting(false);
            return true;
        }

        /// <summary>Return to the character-selection presentation after a rejected spawn.</summary>
        public void HandleSpawnRejected() {
            if (enteredWorld) return;
            SetConnecting(false);
            if (characterSelectionRoot != null) characterSelectionRoot.SetActive(true);
        }

        private static bool IsFinite(Vector3 value) {
            return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
        }

        private static bool IsValidRotation(Quaternion value) {
            if (!IsFinite(value.x) || !IsFinite(value.y) ||
                !IsFinite(value.z) || !IsFinite(value.w)) return false;
            float magnitude = value.x * value.x + value.y * value.y +
                              value.z * value.z + value.w * value.w;
            return magnitude > 0.0001f;
        }

        private static bool IsFinite(float value) {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private void SetConnecting(bool visible) {
            if (connectingOverlay != null) connectingOverlay.SetActive(visible);
        }
    }
}