using UnityEngine;
/// <summary>
/// Smooth follow third person camera with optional pinch-to-zoom (mobile).
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0,2.0f,-4f);
    public float smoothSpeed = 8f;
    public float minDistance = 1f;
    public float maxDistance = 6f;
    float desiredDistance;

    void Start() {
        desiredDistance = -offset.z;
    }

    void LateUpdate() {
        if (!target) return;
        // handle pinch to zoom
        if (Input.touchCount == 2) {
            Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
            Vector2 prev = (t0.position - t0.deltaPosition) - (t1.position - t1.deltaPosition);
            Vector2 cur = t0.position - t1.position;
            float prevMag = prev.magnitude, curMag = cur.magnitude;
            float diff = (curMag - prevMag) * 0.01f;
            desiredDistance = Mathf.Clamp(desiredDistance - diff, minDistance, maxDistance);
        } else {
            // mouse wheel
            desiredDistance = Mathf.Clamp(desiredDistance - Input.GetAxis("Mouse ScrollWheel") * 2f, minDistance, maxDistance);
        }
        Vector3 desired = target.position + target.TransformDirection(new Vector3(0, offset.y, -desiredDistance));
        transform.position = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * smoothSpeed);
        transform.LookAt(target.position + Vector3.up * 1.4f);
    }
}
