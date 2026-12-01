using UnityEngine;
using UnityEngine.InputSystem;

public class DesktopControls : MonoBehaviour
{
    public VRPlayer player;
    public GameManager game;
    public Light flashlight;

    private GrabObject heldObject;
    private float pitch = 18f;
    private float yaw;

    void Update()
    {
        if (player.vrActive)
        {
            if (heldObject != null) heldObject.Drop();
            heldObject = null;
            return;
        }
        Mouse mouse = Mouse.current;
        Keyboard keys = Keyboard.current;
        if (mouse == null || keys == null) return;

        if (keys.enterKey.wasPressedThisFrame) game.StartGame();
        if (keys.rKey.wasPressedThisFrame && game.finished) game.RestartGame();
        if (keys.fKey.wasPressedThisFrame) flashlight.enabled = !flashlight.enabled;
        if (mouse.rightButton.isPressed)
        {
            Vector2 movement = mouse.delta.ReadValue();
            yaw += movement.x * 0.13f;
            pitch = Mathf.Clamp(pitch - movement.y * 0.13f, -50f, 65f);
            player.head.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        Transform camera = player.head.transform;
        player.leftHand.transform.SetPositionAndRotation(camera.TransformPoint(-0.4f, -0.33f, 0.45f), camera.rotation);
        player.rightHand.transform.SetPositionAndRotation(camera.TransformPoint(0.45f, -0.34f, 0.5f), camera.rotation);
        Ray ray = player.head.ScreenPointToRay(mouse.position.ReadValue());
        bool hitObject = Physics.Raycast(ray, out RaycastHit hit, 4f, Physics.DefaultRaycastLayers);
        Vector3 aimPoint = hitObject ? hit.point : ray.GetPoint(4f);
        player.leftHand.transform.LookAt(aimPoint);

        if (hitObject)
        {
            BombPart part = hit.collider.GetComponentInParent<BombPart>();
            if (part != null && mouse.leftButton.wasPressedThisFrame) part.Use();
            if (part != null && part.type == PartType.Dial)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (scroll > 0f) part.Turn(1);
                if (scroll < 0f) part.Turn(-1);
            }
            if (keys.eKey.wasPressedThisFrame)
            {
                GrabObject item = hit.collider.GetComponentInParent<GrabObject>();
                if (item != null && !item.held)
                {
                    item.Grab(camera);
                    heldObject = item;
                }
            }
        }
        if (!keys.eKey.isPressed && heldObject != null)
        {
            heldObject.Drop();
            heldObject = null;
        }
    }

    void OnDisable()
    {
        if (heldObject != null) heldObject.Drop();
    }
}
