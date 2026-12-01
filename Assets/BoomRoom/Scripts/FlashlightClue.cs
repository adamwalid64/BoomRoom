using UnityEngine;
using UnityEngine.UI;

public class FlashlightClue : MonoBehaviour
{
    public Light flashlight;
    public Text clueText;
    public string serial = "BR-42";

    void Update()
    {
        bool lit = false;
        Vector3 direction = transform.position - flashlight.transform.position;
        if (flashlight.isActiveAndEnabled && direction.magnitude < flashlight.range &&
            Vector3.Angle(flashlight.transform.forward, direction) < flashlight.spotAngle / 2f)
        {
            RaycastHit hit;
            if (Physics.Raycast(flashlight.transform.position, direction, out hit, direction.magnitude + 0.1f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                lit = hit.transform == transform || hit.transform.IsChildOf(transform);
            }
        }
        if (lit)
        {
            clueText.text = serial;
        }
        else
        {
            clueText.text = "Shine flashlight here";
        }
    }
}
