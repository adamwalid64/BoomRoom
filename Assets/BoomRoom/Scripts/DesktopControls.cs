// mouse and keyboard controls so the game 
// can be tested on a computer without a headset
// Larenz Quashie
using UnityEngine;
using UnityEngine.InputSystem;

// Lets us test the game with mouse and keyboard when there is no headset.
public class DesktopControls : MonoBehaviour
{
    public VRPlayer player;
    public GameManager game;
    public Light flashlight;

    private GrabObject heldObject;
    private float lookUp = 18f;
    private float lookSide = 0f;

    void Update()
    {
        if (player.vrActive)
        {
            return;
        }

        Mouse mouse = Mouse.current;
        Keyboard keys = Keyboard.current;
        if (mouse == null || keys == null)
        {
            return;
        }
        Transform cam = player.head.transform;

        if (keys.enterKey.wasPressedThisFrame)
        {
            game.StartGame();
        }
        if (keys.rKey.wasPressedThisFrame && game.finished)
        {
            game.RestartGame();
        }
        if (keys.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
        }

        // hold right click to look around
        if (mouse.rightButton.isPressed)
        {
            Vector2 move = mouse.delta.ReadValue();
            lookSide += move.x * 0.13f;
            lookUp -= move.y * 0.13f;
            lookUp = Mathf.Clamp(lookUp, -50f, 65f);
            cam.localRotation = Quaternion.Euler(lookUp, lookSide, 0f);
        }

        // keep the tools in front of the camera
        player.leftHand.transform.position = cam.position + cam.right * -0.4f + cam.up * -0.33f + cam.forward * 0.45f;
        player.rightHand.transform.position = cam.position + cam.right * 0.45f + cam.up * -0.34f + cam.forward * 0.5f;
        player.rightHand.transform.rotation = cam.rotation;

        Ray ray = player.head.ScreenPointToRay(mouse.position.ReadValue());
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 4f))
        {
            // point the flashlight at the mouse
            player.leftHand.transform.LookAt(hit.point);

            BombPart part = hit.collider.GetComponentInParent<BombPart>();
            if (part != null && mouse.leftButton.wasPressedThisFrame)
            {
                part.Use();
            }

            // scroll wheel turns the dial
            if (part != null && part.type == PartType.Dial)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (scroll > 0f) part.Turn(1);
                if (scroll < 0f) part.Turn(-1);
            }

            // hold E to pick up the manual
            if (keys.eKey.wasPressedThisFrame)
            {
                GrabObject item = hit.collider.GetComponentInParent<GrabObject>();
                if (item != null)
                {
                    item.Grab(cam);
                    heldObject = item;
                }
            }
        }
        else
        {
            player.leftHand.transform.LookAt(ray.GetPoint(4f));
        }

        if (keys.eKey.wasReleasedThisFrame && heldObject != null)
        {
            heldObject.Drop();
            heldObject = null;
        }
    }
}
