using UnityEngine;
/// <summary>
/// Upgraded player controller with mobile input support and simple aim-assist raycast.
/// Assumes a character with a CharacterController or Rigidbody movement - adapt as needed.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 10f;
    public Camera playerCamera;
    CharacterController cc;

    void Awake() {
        cc = GetComponent<CharacterController>();
        if (playerCamera == null) playerCamera = Camera.main;
    }

    void Update() {
        Vector2 moveInput = Vector2.zero;
        Vector2 lookInput = Vector2.zero;
        if (MobileInput.Instance != null) {
            moveInput = MobileInput.Instance.Move;
            lookInput = MobileInput.Instance.Look;
        } else {
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        }

        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        if (move.sqrMagnitude > 1f) move.Normalize();
        Vector3 worldMove = transform.TransformDirection(move) * moveSpeed * Time.deltaTime;
        cc.Move(worldMove);

        // rotate towards camera forward or look input
        if (lookInput.sqrMagnitude > 0.01f) {
            Vector3 dir = new Vector3(lookInput.x, 0, lookInput.y);
            Quaternion target = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotateSpeed * Time.deltaTime);
        } else if (playerCamera) {
            Vector3 forward = playerCamera.transform.forward;
            forward.y = 0;
            if (forward.sqrMagnitude > 0.01f) {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(forward), rotateSpeed * Time.deltaTime);
            }
        }

        // Aim-assist when firing: (example: on tap or mouse down)
        if (Input.GetMouseButtonDown(0) || (MobileInput.Instance != null && MobileInput.Instance.Look.sqrMagnitude < 0.01f && Input.touchCount>0)) {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Vector3 aimPoint = ray.GetPoint(50f);
            if (Physics.Raycast(ray, out hit, 100f)) aimPoint = hit.point;
            // you can instantiate bullets towards aimPoint; here we simply demonstrate haptic trigger stub
            Handheld.Vibrate(); // basic haptic feedback for mobile
        }
    }
}
