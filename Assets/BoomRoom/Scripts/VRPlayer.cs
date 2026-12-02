using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using CommonUsages = UnityEngine.XR.CommonUsages;

public class VRPlayer : MonoBehaviour
{
    public Camera head;
    public VRHand leftHand;
    public VRHand rightHand;
    public GameObject desktopHelp;
    public bool vrActive;
    public bool tracking;
    public float heightOffset;
    public static InputActionAsset actions;

    private List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
    private List<XRInputSubsystem> inputs = new List<XRInputSubsystem>();
    private InputAction headPosition;
    private InputAction headRotation;
    private InputAction headTracked;
    private float nextCheck;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void LoadControls()
    {
        // OpenXR needs these controls enabled before it starts the headset.
        actions = Resources.Load<InputActionAsset>("BoomRoomControls");
        actions.Enable();
    }

    void Start()
    {
        headPosition = actions.FindAction("HeadPosition");
        headRotation = actions.FindAction("HeadRotation");
        headTracked = actions.FindAction("HeadTracked");
        CheckHeadset();
    }

    void Update()
    {
        if (Time.unscaledTime >= nextCheck)
        {
            CheckHeadset();
        }

        if (vrActive)
        {
            tracking = headTracked.IsPressed() && Application.isFocused;
            UpdateHeadPose();
        }
        else
        {
            tracking = true;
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

        if (vrActive && !running)
        {
            head.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            head.transform.localRotation = Quaternion.Euler(18f, 0f, 0f);
        }
        vrActive = running;
        desktopHelp.SetActive(!vrActive);
        if (!vrActive) return;

        heightOffset = 1.65f;
        SubsystemManager.GetSubsystems(inputs);
        foreach (XRInputSubsystem input in inputs)
        {
            if (!input.running) continue;
            // Floor mode places the headset at its measured height above the room floor.
            if (input.GetTrackingOriginMode() != TrackingOriginModeFlags.Floor)
            {
                input.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            }
            if (input.GetTrackingOriginMode() == TrackingOriginModeFlags.Floor)
            {
                heightOffset = 0f;
            }
        }
    }

    void UpdateHeadPose()
    {
        if (!vrActive || !tracking) return;
        UnityEngine.XR.InputDevice hmd = InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
        if (!hmd.isValid) hmd = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        if (!hmd.isValid) return;

        Vector3 pos;
        Quaternion rot;
        bool gotPos = hmd.TryGetFeatureValue(CommonUsages.centerEyePosition, out pos)
            || hmd.TryGetFeatureValue(CommonUsages.devicePosition, out pos);
        bool gotRot = hmd.TryGetFeatureValue(CommonUsages.centerEyeRotation, out rot)
            || hmd.TryGetFeatureValue(CommonUsages.deviceRotation, out rot);
        if (gotPos) head.transform.localPosition = pos + Vector3.up * heightOffset;
        if (gotRot) head.transform.localRotation = rot;
    }

    void OnEnable()
    {
        // Refresh the head pose just before drawing each frame.
        Application.onBeforeRender += UpdateHeadPose;
    }

    void OnDisable()
    {
        Application.onBeforeRender -= UpdateHeadPose;
    }
}
