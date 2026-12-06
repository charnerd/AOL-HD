using UnityEngine;
using UnityEngine.EventSystems;

// Put on the joystick's base circle (pivot in the center). Drag anywhere inside it to move.
public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private MobileControls controls;
    private RectTransform rect;

    void Awake()
    {
        rect = (RectTransform)transform;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (controls == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);
        float radius = rect.rect.width * 0.5f;
        controls.SetStick(local / radius);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (controls != null) controls.SetStick(Vector2.zero);
    }
}
