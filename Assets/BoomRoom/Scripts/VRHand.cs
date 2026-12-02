using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using CommonUsages = UnityEngine.XR.CommonUsages;

public class VRHand : MonoBehaviour
{
    public string side = "Left";
    public VRPlayer player;
    public GameManager game;
    public GameObject model;
    public Light flashlight;
    public LineRenderer pointer;

    private InputAction position, rotation, tracked, trigger, grip, primary, secondary;
    private GrabObject heldObject;
    private BombPart heldDial;
    private BombPart lastPoked;
    private Vector3 previousUp;
    private float twist;
    private bool wasTracked;

    void Start()
    {
        position = VRPlayer.actions.FindAction(side + "Position");
        rotation = VRPlayer.actions.FindAction(side + "Rotation");
        tracked = VRPlayer.actions.FindAction(side + "Tracked");
        trigger = VRPlayer.actions.FindAction(side + "Trigger");
        grip = VRPlayer.actions.FindAction(side + "Grip");
        primary = VRPlayer.actions.FindAction(side + "Primary");
        secondary = VRPlayer.actions.FindAction(side + "Secondary");
    }

    void Update()
    {
        if (!player.vrActive)
        {
            pointer.enabled = false;
            model.SetActive(true);
            Release();
            wasTracked = false;
            return;
        }

        bool handTracked = tracked.IsPressed() && player.tracking;
        pointer.enabled = handTracked;
        model.SetActive(handTracked);
        if (!handTracked)
        {
            Release();
            wasTracked = false;
            return;
        }

        UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(side == "Left" ? XRNode.LeftHand : XRNode.RightHand);
        Vector3 pos;
        Quaternion rot;
        if (device.TryGetFeatureValue(CommonUsages.devicePosition, out pos))
            transform.localPosition = pos + Vector3.up * player.heightOffset;
        if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out rot))
            transform.localRotation = rot;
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

        if (primary.WasPressedThisFrame())
        {
            if (side == "Left") flashlight.enabled = !flashlight.enabled;
            else game.StartGame();
        }
        if (side == "Right" && secondary.WasPressedThisFrame() && game.finished)
        {
            game.RestartGame();
        }

        if (grip.WasPressedThisFrame() && hitObject)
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
        if (!grip.IsPressed()) Release();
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
            if (trigger.WasPressedThisFrame() && part != null)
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
        XRNode hand = side == "Left" ? XRNode.LeftHand : XRNode.RightHand;
        UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(hand);
        if (device.isValid) device.SendHapticImpulse(0, 0.25f, 0.06f);
    }

    void Release()
    {
        if (heldObject != null) heldObject.Drop();
        heldObject = null;
        heldDial = null;
    }

    void OnDisable()
    {
        Release();
    }
}
