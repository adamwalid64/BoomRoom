using UnityEngine;

// One of these on each hand object. Reads the Touch controllers with OVRInput.
// Left hand: flashlight (X toggles it). Right hand: wire cutters (A starts, B restarts).
public class VRHand : MonoBehaviour
{
    public string side = "Left";
    public VRPlayer player;
    public GameManager game;
    public GameObject model;
    public Light flashlight;
    public LineRenderer pointer;

    private OVRInput.Controller controller;
    private OVRInput.RawButton triggerButton, gripButton, primaryButton, secondaryButton;
    private GrabObject heldObject;
    private BombPart heldDial;
    private BombPart lastPoked;
    private Vector3 previousUp;
    private float twist;
    private bool wasTracked;
    private float pulseEnd;

    void Awake()
    {
        bool left = side == "Left";
        controller = left ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch;
        triggerButton = left ? OVRInput.RawButton.LIndexTrigger : OVRInput.RawButton.RIndexTrigger;
        gripButton = left ? OVRInput.RawButton.LHandTrigger : OVRInput.RawButton.RHandTrigger;
        primaryButton = left ? OVRInput.RawButton.X : OVRInput.RawButton.A;
        secondaryButton = left ? OVRInput.RawButton.Y : OVRInput.RawButton.B;
    }

    void Update()
    {
        if (pulseEnd > 0f && Time.time >= pulseEnd)
        {
            OVRInput.SetControllerVibration(0f, 0f, controller);
            pulseEnd = 0f;
        }

        if (!player.vrActive)
        {
            pointer.enabled = false;
            model.SetActive(true);
            Release();
            wasTracked = false;
            return;
        }

        bool connected = OVRInput.IsControllerConnected(controller);
        pointer.enabled = connected;
        model.SetActive(connected);
        if (!connected)
        {
            Release();
            wasTracked = false;
            return;
        }

        Vector3 tip = transform.position + transform.forward * 0.15f;
        bool hitObject = Physics.Raycast(tip, transform.forward, out RaycastHit hit, 2.5f, Physics.DefaultRaycastLayers);
        pointer.SetPosition(0, tip);
        pointer.SetPosition(1, hitObject ? hit.point : tip + transform.forward * 2.5f);
        BombPart part = hitObject ? hit.collider.GetComponentInParent<BombPart>() : null;
        BombPart poked = FindButton(tip);

        // Reconnecting a controller should not count as a new button press.
        if (!wasTracked)
        {
            wasTracked = true;
            lastPoked = poked;
            return;
        }

        if (OVRInput.GetDown(primaryButton))
        {
            if (side == "Left") flashlight.enabled = !flashlight.enabled;
            else game.StartGame();
        }
        if (side == "Right" && OVRInput.GetDown(secondaryButton) && game.finished)
        {
            game.RestartGame();
        }

        if (OVRInput.GetDown(gripButton) && hitObject)
        {
            GrabObject item = hit.collider.GetComponentInParent<GrabObject>();
            if (item != null && !item.held)
            {
                item.Grab(transform);
                heldObject = item;
                Pulse();
            }
            else if (part != null && part.type == PartType.Dial)
            {
                heldDial = part;
                previousUp = transform.up;
                twist = 0f;
            }
        }
        if (!OVRInput.Get(gripButton)) Release();
        if (heldDial != null)
        {
            twist += Vector3.SignedAngle(previousUp, transform.up, transform.forward);
            previousUp = transform.up;
            if (Mathf.Abs(twist) >= 25f)
            {
                int step = twist > 0f ? -1 : 1;
                heldDial.Turn(step);
                twist += step * 25f;
                Pulse();
            }
        }

        if (heldObject == null && heldDial == null)
        {
            if (OVRInput.GetDown(triggerButton) && part != null)
            {
                if (part.type != PartType.Wire || side == "Right")
                {
                    part.Use();
                    Pulse();
                }
            }
            if (poked != null && poked != lastPoked)
            {
                poked.Use();
                Pulse();
            }
        }
        lastPoked = poked;
    }

    void BeforeRender()
    {
        if (!player.vrActive || !OVRInput.IsControllerConnected(controller)) return;
        Vector3 tip = transform.position + transform.forward * 0.15f;
        bool hitObject = Physics.Raycast(tip, transform.forward, out RaycastHit hit, 2.5f, Physics.DefaultRaycastLayers);
        pointer.SetPosition(0, tip);
        pointer.SetPosition(1, hitObject ? hit.point : tip + transform.forward * 2.5f);
    }

    BombPart FindButton(Vector3 tip)
    {
        Collider[] touches = Physics.OverlapSphere(tip, 0.025f, Physics.DefaultRaycastLayers);
        foreach (Collider touch in touches)
        {
            BombPart button = touch.GetComponentInParent<BombPart>();
            if (button != null && button.type == PartType.Button) return button;
        }
        return null;
    }

    void Pulse()
    {
        OVRInput.SetControllerVibration(1f, 0.4f, controller);
        pulseEnd = Time.time + 0.06f;
    }

    void Release()
    {
        if (heldObject != null) heldObject.Drop();
        heldObject = null;
        heldDial = null;
    }

    void OnEnable()
    {
        Application.onBeforeRender += BeforeRender;
    }

    void OnDisable()
    {
        Application.onBeforeRender -= BeforeRender;
        if (pointer != null) pointer.enabled = false;
        OVRInput.SetControllerVibration(0f, 0f, controller);
        Release();
    }
}
