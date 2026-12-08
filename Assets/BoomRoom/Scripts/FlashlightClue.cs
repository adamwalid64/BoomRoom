// shows the serial number on the serial plate 
// only while the flashlight is pointed at it
// Larenz Quashie
using UnityEngine;
using UnityEngine.UI;

// Only shows the serial number when the flashlight is pointed at it.
public class FlashlightClue : MonoBehaviour
{
    public Light flashlight;
    public Text clueText;
    public string serial = "BR-42";

    void Update()
    {
        RaycastHit hit;
        if (flashlight.isActiveAndEnabled &&
            Physics.Raycast(flashlight.transform.position, flashlight.transform.forward, out hit, flashlight.range) &&
            hit.transform == transform)
        {
            clueText.text = serial;
        }
        else
        {
            clueText.text = "Shine flashlight here";
        }
    }
}
