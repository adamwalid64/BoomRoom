// reads each Quest controller for the laser 
// pointer, trigger, grip, and buttons, 
// so the left hand works the flashlight 
// and the right hand cuts wires
// Jacob Bianco
using UnityEngine;

// Goes on each hand. Left hand has the flashlight, right hand has the wire cutters.
public class VRHand : MonoBehaviour
{
    public string side = "Left";
    public VRPlayer player;
    public GameManager game;
    public GameObject model;
    public Light flashlight;
    public LineRenderer pointer;

    private OVRInput.Controller controller;
    private GrabObject heldObject;

    void Start()
    {
        if (side == "Left")
        {
            controller = OVRInput.Controller.LTouch;
        }
        else
        {
            controller = OVRInput.Controller.RTouch;
        }
    }

    void Update()
    {
        if (!player.vrActive)
        {
            pointer.enabled = false;
            model.SetActive(true);
            DropObject();
            return;
        }

        // hide the hand if the controller is off
        bool connected = OVRInput.IsControllerConnected(controller);
        pointer.enabled = connected;
        model.SetActive(connected);
        if (!connected)
        {
            DropObject();
            return;
        }

        // laser pointer out of the front of the hand
        RaycastHit hit;
        bool hitSomething = Physics.Raycast(transform.position, transform.forward, out hit, 2.5f);
        pointer.SetPosition(0, transform.position);
        if (hitSomething)
        {
            pointer.SetPosition(1, hit.point);
        }
        else
        {
            pointer.SetPosition(1, transform.position + transform.forward * 2.5f);
        }

        BombPart part = null;
        if (hitSomething)
        {
            part = hit.collider.GetComponentInParent<BombPart>();
        }

        // X = flashlight, A = start, B = restart
        if (OVRInput.GetDown(OVRInput.Button.One, controller))
        {
            if (side == "Left")
            {
                flashlight.enabled = !flashlight.enabled;
            }
            else
            {
                game.StartGame();
            }
        }
        if (side == "Right" && OVRInput.GetDown(OVRInput.Button.Two, controller) && game.finished)
        {
            game.RestartGame();
        }

        // grip picks up the manual or turns the dial
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, controller) && hitSomething)
        {
            GrabObject item = hit.collider.GetComponentInParent<GrabObject>();
            if (item != null && !item.held)
            {
                item.Grab(transform);
                heldObject = item;
            }
            else if (part != null && part.type == PartType.Dial)
            {
                part.Turn(1);
            }
        }
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger, controller))
        {
            DropObject();
        }

        // trigger uses what you point at (only the cutters can cut wires)
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller) && part != null && heldObject == null)
        {
            if (part.type != PartType.Wire || side == "Right")
            {
                part.Use();
            }
        }
    }

    void DropObject()
    {
        if (heldObject != null)
        {
            heldObject.Drop();
            heldObject = null;
        }
    }
}
