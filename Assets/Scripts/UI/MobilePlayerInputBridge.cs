using UnityEngine;
namespace LegacyRP.UI {
 public sealed class MobilePlayerInputBridge : MonoBehaviour {
  [SerializeField] private LegacyRP.UI.MobileJoystick movementJoystick;
  [SerializeField] private LegacyRP.Player.ThirdPersonController player;
  [SerializeField] private bool sprintHeld;
  private void Update() {
   if (player && movementJoystick) {
    player.MoveInput = movementJoystick.Value;
    player.SprintHeld = sprintHeld;
   }
  }
  public void SetSprint(bool held) { sprintHeld = held; }
 }
}
