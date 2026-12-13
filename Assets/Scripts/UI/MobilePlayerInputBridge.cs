using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>
    /// Transfers on-screen joystick and hold-button state to the local player controller.
    /// This is local input only; authoritative movement replication belongs to networking.
    /// </summary>
    public sealed class MobilePlayerInputBridge : MonoBehaviour {
        [SerializeField] private MobileJoystick movementJoystick;
        [SerializeField] private LegacyRP.Player.ThirdPersonController player;
        [SerializeField] private bool sprintHeld;
        [SerializeField] private bool gameplayInputEnabled = true;

        private void Update() {
            if (player == null) return;
            player.MoveInput = gameplayInputEnabled && movementJoystick != null ? movementJoystick.Value : Vector2.zero;
            player.SprintHeld = gameplayInputEnabled && sprintHeld;
        }

        public void SetGameplayInputEnabled(bool enabled) {
            gameplayInputEnabled = enabled;
            if (!enabled) ResetInput();
        }

        public void SetSprint(bool held) {
            sprintHeld = held;
            if (player != null) player.SprintHeld = held;
        }

        public void SetPlayer(LegacyRP.Player.ThirdPersonController target) {
            ResetInput();
            player = target;
        }

        public void SetMovementJoystick(MobileJoystick joystick) {
            movementJoystick = joystick;
        }

        private void OnDisable() {
            ResetInput();
        }

        private void ResetInput() {
            sprintHeld = false;
            if (player != null) {
                player.MoveInput = Vector2.zero;
                player.SprintHeld = false;
            }
        }
    }
}