using UnityEngine;
/// <summary>
/// Simple mobile input bridge: reads from VirtualJoystick instances and exposes normalized vectors.
/// Attach to a persistent InputManager GameObject and assign joysticks via inspector.
/// </summary>
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }

    public VirtualJoystick moveJoystick;
    public VirtualJoystick lookJoystick;

    [HideInInspector] public Vector2 Move => moveJoystick ? moveJoystick.Direction : Vector2.zero;
    [HideInInspector] public Vector2 Look => lookJoystick ? lookJoystick.Direction : Vector2.zero;

    void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }
}
