using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

// Player rig for Meta Quest 2 using Meta's OVRCameraRig + OVRInput (same approach as the class labs).
// Put this on the "Player" object and make the OVRCameraRig prefab a child of Player.
[DefaultExecutionOrder(-100)]
public class VRPlayer : MonoBehaviour
{
    public Camera head;
    public VRHand leftHand;
    public VRHand rightHand;
    public GameObject desktopHelp;
    public bool vrActive;
    public bool tracking = true;
    public float heightOffset;

    [Header("Meta XR rig")]
    public OVRCameraRig rig;
    public CharacterController controller;
    public float walkSpeed = 1.5f;
    public float snapTurnDegrees = 30f;

    private List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
    private float nextCheck;
    private bool turnReady = true;

    void Start()
    {
        if (rig == null) rig = FindFirstObjectByType<OVRCameraRig>();

        if (rig == null)
        {
            Debug.LogError("VRPlayer: no OVRCameraRig found. Add the OVRCameraRig prefab as a child of Player.");
        }
        else
        {
            // The rig's camera follows the headset on its own. Use it instead of the old camera.
            Camera oldCamera = head;
            Camera rigCamera = rig.centerEyeAnchor.GetComponentInChildren<Camera>();
            if (rigCamera != null) head = rigCamera;
            if (oldCamera != null && oldCamera != head) oldCamera.gameObject.SetActive(false);

            // The hand anchors follow the Touch controllers, so the tools just ride on them.
            AttachToAnchor(leftHand, rig.leftHandAnchor);
            AttachToAnchor(rightHand, rig.rightHandAnchor);
        }

        // Same idea as the class playerMove script: make sure we have a CharacterController.
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.15f;
            controller.center = new Vector3(0f, 0.9f, 0f);
        }

        CheckHeadset();
    }

    void AttachToAnchor(VRHand hand, Transform anchor)
    {
        if (hand == null || anchor == null) return;
        hand.transform.SetParent(anchor, false);
        hand.transform.localPosition = Vector3.zero;
        hand.transform.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (Time.unscaledTime >= nextCheck) CheckHeadset();

        if (!vrActive || rig == null || head == null)
        {
            tracking = true;
            return;
        }
        tracking = true;

        // Left thumbstick walks (like the class joystick script), relative to where the head looks.
        Vector2 stick = OVRInput.Get(OVRInput.RawAxis2D.LThumbstick, OVRInput.Controller.LTouch);
        if (stick.sqrMagnitude < 0.04f) stick = Vector2.zero;
        Vector3 forward = Vector3.ProjectOnPlane(head.transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(head.transform.right, Vector3.up).normalized;
        Vector3 move = (right * stick.x + forward * stick.y) * walkSpeed + Vector3.down * 2f;
        controller.Move(move * Time.deltaTime);

        // Right thumbstick left/right snap turns.
        float turn = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick, OVRInput.Controller.RTouch).x;
        if (Mathf.Abs(turn) > 0.7f)
        {
            if (turnReady)
            {
                transform.Rotate(0f, Mathf.Sign(turn) * snapTurnDegrees, 0f);
                turnReady = false;
            }
        }
        else if (Mathf.Abs(turn) < 0.3f)
        {
            turnReady = true;
        }
    }

    void CheckHeadset()
    {
        nextCheck = Time.unscaledTime + 1f;
        SubsystemManager.GetSubsystems(displays);
        bool running = false;
        foreach (XRDisplaySubsystem display in displays)
        {
            if (display.running) running = true;
        }
        vrActive = running;
        if (desktopHelp != null) desktopHelp.SetActive(!vrActive);
    }
}
