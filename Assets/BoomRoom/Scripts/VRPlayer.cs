using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

[DefaultExecutionOrder(-100)]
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
    private InputAction headTrackingState;
    private float nextCheck;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void LoadControls()
    {
        // Load the bindings before OpenXR starts. Enable them when the rig wakes up.
        actions = Resources.Load<InputActionAsset>("BoomRoomControls");
    }

    void Awake()
    {
        headPosition = actions.FindAction("HeadPosition", true);
        headRotation = actions.FindAction("HeadRotation", true);
        headTrackingState = actions.FindAction("HeadTrackingState", true);
        CheckHeadset();
    }

    void Update()
    {
        if (Time.unscaledTime >= nextCheck)
        {
            CheckHeadset();
        }

        UpdateHeadPose();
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
        if (!vrActive)
        {
            tracking = true;
            return;
        }

        // Rotation can remain valid even when positional tracking is temporarily lost.
        // Do not freeze the view based on application focus or a separate isTracked button.
        InputTrackingState state = ApplyPose(head.transform, headPosition, headRotation, headTrackingState, heightOffset);
        tracking = (state & InputTrackingState.Rotation) != 0;
    }

    public static InputTrackingState ApplyPose(Transform target, InputAction position, InputAction rotation,
        InputAction trackingState, float offset)
    {
        if (trackingState == null || !trackingState.enabled || trackingState.controls.Count == 0)
            return InputTrackingState.None;

        InputTrackingState state = (InputTrackingState)trackingState.ReadValue<int>();
        InputTrackingState applied = InputTrackingState.None;
        if ((state & InputTrackingState.Position) != 0 && position.enabled && position.controls.Count > 0)
        {
            target.localPosition = position.ReadValue<Vector3>() + Vector3.up * offset;
            applied |= InputTrackingState.Position;
        }
        if ((state & InputTrackingState.Rotation) != 0 && rotation.enabled && rotation.controls.Count > 0)
        {
            target.localRotation = rotation.ReadValue<Quaternion>();
            applied |= InputTrackingState.Rotation;
        }
        return applied;
    }

    void OnEnable()
    {
        actions.Enable();
        // Refresh the head pose just before drawing each frame.
        Application.onBeforeRender += UpdateHeadPose;
    }

    void OnDisable()
    {
        Application.onBeforeRender -= UpdateHeadPose;
    }
}
