using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// Minimal virtual joystick. Place UI Image as background and a child Image as handle.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public RectTransform background;
    public RectTransform handle;
    public float handleRange = 50f;

    Vector2 input = Vector2.zero;
    public Vector2 Direction => input;

    public void OnPointerDown(PointerEventData eventData) {
        OnDrag(eventData);
    }
    public void OnPointerUp(PointerEventData eventData) {
        input = Vector2.zero;
        if (handle) handle.anchoredPosition = Vector2.zero;
    }
    public void OnDrag(PointerEventData eventData) {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out pos);
        Vector2 clamped = Vector2.ClampMagnitude(pos, handleRange);
        input = clamped / handleRange;
        if (handle) handle.anchoredPosition = clamped;
    }
}
