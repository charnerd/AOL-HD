using UnityEngine;
using UnityEngine.EventSystems;

// Put on the Grab button. Tapping it counts as pressing E.
public class MobileButton : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        MobileControls.QueueInteract();
    }
}
