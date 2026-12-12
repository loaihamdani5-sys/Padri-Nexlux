using UnityEngine;
namespace LegacyRP.Player {
 [RequireComponent(typeof(CharacterController))]
 public sealed class ThirdPersonController : MonoBehaviour {
  [SerializeField] private float moveSpeed = 4.5f;
  [SerializeField] private float sprintSpeed = 6.5f;
  [SerializeField] private float rotationSpeed = 12f;
  [SerializeField] private float gravity = -22f;
  [SerializeField] private Transform cameraTransform;
  public Vector2 MoveInput { get; set; }
  public bool SprintHeld { get; set; }
  private CharacterController controller;
  private Vector3 verticalVelocity;
  private void Awake() { controller = GetComponent<CharacterController>(); }
  private void Update() {
   Vector2 input = MoveInput;
#if UNITY_EDITOR || UNITY_STANDALONE
   if (input.sqrMagnitude < 0.001f) input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
   input = Vector2.ClampMagnitude(input, 1f);
   Vector3 forward = cameraTransform ? cameraTransform.forward : transform.forward;
   Vector3 right = cameraTransform ? cameraTransform.right : transform.right;
   forward.y = 0f; right.y = 0f; forward.Normalize(); right.Normalize();
   Vector3 move = forward * input.y + right * input.x;
   if (move.sqrMagnitude > 0.001f) {
    Quaternion target = Quaternion.LookRotation(move.normalized, Vector3.up);
    transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
   }
   float speed = SprintHeld ? sprintSpeed : moveSpeed;
   controller.Move(move.normalized * (input.magnitude * speed * Time.deltaTime));
   if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
   verticalVelocity.y += gravity * Time.deltaTime;
   controller.Move(verticalVelocity * Time.deltaTime);
  }
  public void SetCamera(Transform target) { cameraTransform = target; }
 }
}
