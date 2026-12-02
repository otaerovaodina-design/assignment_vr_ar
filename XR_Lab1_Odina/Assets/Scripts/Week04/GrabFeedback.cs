using UnityEngine;

// Week 4, Session 2 — Task 2 (code given in the lab sheet).
// OnGrabbed / OnReleased are wired in the Inspector to the XR Grab Interactable's
// Select Entered / Select Exited events. We never call them ourselves.
public class GrabFeedback : MonoBehaviour
{
    public Color grabbedColor = Color.green;
    private Color originalColor;
    private Renderer rend;
    private int grabCount = 0;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    // Called BY the Select Entered event — you never call this yourself.
    public void OnGrabbed()
    {
        grabCount++;
        rend.material.color = grabbedColor;
        Debug.Log(gameObject.name + " grabbed. Total: "
            + grabCount);
    }

    // Called BY the Select Exited event.
    public void OnReleased()
    {
        rend.material.color = originalColor;
    }
}
