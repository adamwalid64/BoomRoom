// sets up the OVRCameraRig and attaches the 
// tools to the controllers, and handles
// walking with the left stick and snap 
// turning with the right stick
// Jacob Bianco
using UnityEngine;
using UnityEngine.XR;

// Goes on the Player object. The OVRCameraRig prefab is a child of Player.
public class VRPlayer : MonoBehaviour
{
    public Camera head;
    public VRHand leftHand;
    public VRHand rightHand;
    public GameObject desktopHelp;
    public OVRCameraRig rig;
    public bool vrActive;
    public float walkSpeed = 1.5f;
    public float turnAngle = 30f;

    private bool canTurn = true;

    void Start()
    {
        if (rig == null)
        {
            rig = FindAnyObjectByType<OVRCameraRig>();
        }

        CheckHeadset();
        if (vrActive)
        {
            // turn off the desktop camera and use the one on the rig
            head.gameObject.SetActive(false);
            head = rig.centerEyeAnchor.GetComponent<Camera>();

            // put the tools on the controllers so they follow them
            leftHand.transform.SetParent(rig.leftHandAnchor);
            leftHand.transform.localPosition = Vector3.zero;
            leftHand.transform.localRotation = Quaternion.identity;
            rightHand.transform.SetParent(rig.rightHandAnchor);
            rightHand.transform.localPosition = Vector3.zero;
            rightHand.transform.localRotation = Quaternion.identity;
        }
        else
        {
            // no headset, so turn off the VR rig and use the desktop camera
            rig.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        CheckHeadset();
        if (!vrActive)
        {
            return;
        }

        // left stick moves you where you are looking
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.LTouch);
        Vector3 forward = head.transform.forward;
        Vector3 right = head.transform.right;
        forward.y = 0;
        right.y = 0;
        Vector3 move = forward.normalized * stick.y + right.normalized * stick.x;
        transform.position += move * walkSpeed * Time.deltaTime;

        // right stick left/right to snap turn
        float turn = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.RTouch).x;
        if (canTurn && turn > 0.7f)
        {
            transform.Rotate(0, turnAngle, 0);
            canTurn = false;
        }
        if (canTurn && turn < -0.7f)
        {
            transform.Rotate(0, -turnAngle, 0);
            canTurn = false;
        }
        if (turn > -0.3f && turn < 0.3f)
        {
            canTurn = true;
        }
    }

    void CheckHeadset()
    {
        vrActive = XRSettings.isDeviceActive;
        desktopHelp.SetActive(!vrActive);
    }
}
