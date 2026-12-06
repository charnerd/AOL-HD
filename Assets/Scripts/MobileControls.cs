using UnityEngine;

// On-screen controls for phones and tablets: a joystick (move) and a Grab button (same as E).
// PlayerMovement and TimeHealthDrained read from here, so keyboard and touch both work.
// The controls only appear on touch devices (or when Always Show is ticked for testing).
public class MobileControls : MonoBehaviour
{
    public static Vector2 Move { get; private set; }
    private static bool interactQueued;

    [Header("References")]
    [SerializeField] private GameObject controlsRoot;      // parent of the joystick + button
    [SerializeField] private RectTransform joystickHandle;
    [SerializeField] private float handleRange = 90f;      // how far the knob travels, in UI pixels

    [Header("Testing")]
    [Tooltip("Show the controls in the Editor / on desktop too.")]
    [SerializeField] private bool alwaysShow = false;

    void Awake()
    {
        Move = Vector2.zero;
        interactQueued = false;

        bool show = alwaysShow || Application.isMobilePlatform || Input.touchSupported;
        if (controlsRoot != null) controlsRoot.SetActive(show);
    }

    void Update()
    {
        // If a touch shows up on a device we didn't detect as mobile, reveal the controls.
        if (controlsRoot != null && !controlsRoot.activeSelf && Input.touchCount > 0)
        {
            controlsRoot.SetActive(true);
        }
    }

    void OnDisable()
    {
        Move = Vector2.zero;
        interactQueued = false;
    }

    // Called by MobileJoystick. value is -1..1 on each axis.
    public void SetStick(Vector2 value)
    {
        Move = Vector2.ClampMagnitude(value, 1f);
        if (joystickHandle != null) joystickHandle.anchoredPosition = Move * handleRange;
    }

    // Called by MobileButton when the Grab button is tapped.
    public static void QueueInteract()
    {
        interactQueued = true;
    }

    // Returns true once per tap, then resets.
    public static bool ConsumeInteract()
    {
        bool pressed = interactQueued;
        interactQueued = false;
        return pressed;
    }
}
