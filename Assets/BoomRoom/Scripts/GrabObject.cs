// lets you pick up the manual and puts 
// it back on the table when you let go
// Adam Walid
using UnityEngine;

public class GrabObject : MonoBehaviour
{
    public bool held;
    private Transform homeParent;
    private Vector3 homePosition;
    private Quaternion homeRotation;

    void Start()
    {
        homeParent = transform.parent;
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
    }

    public void Grab(Transform hand)
    {
        if (held) return;
        held = true;
        transform.SetParent(hand);
        transform.localPosition = new Vector3(0f, 0.05f, 0.4f);
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        if (!held) return;
        held = false;
        // put the manual back on the table
        transform.SetParent(homeParent);
        transform.localPosition = homePosition;
        transform.localRotation = homeRotation;
    }
}
