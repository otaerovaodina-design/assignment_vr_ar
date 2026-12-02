using UnityEngine;

// Week 7, Session 1 — Task 4 test helper: "manually teleport your XR Origin a large
// distance in one frame (e.g. temporarily set its position from a test key-press)".
// F9 = jump the rig by `jump`; F10 = snap-rotate the rig 180° in one frame (rotation check).
// (F-keys because the XR Interaction Simulator already uses most letter keys.)
public class TeleportTestKey : MonoBehaviour
{
    public Transform xrRig;
    public Vector3 jump = new Vector3(10f, 0f, 0f);
    public KeyCode teleportKey = KeyCode.F9;
    public KeyCode spinKey = KeyCode.F10;

    void Update()
    {
        if (xrRig == null) return;
        if (Input.GetKeyDown(teleportKey))
        {
            xrRig.position += jump;
            jump = -jump; // next press brings you back
            Debug.Log("TeleportTestKey: rig jumped in a single frame.");
        }
        if (Input.GetKeyDown(spinKey))
        {
            xrRig.Rotate(0f, 180f, 0f, Space.World);
            Debug.Log("TeleportTestKey: rig rotated 180° in a single frame.");
        }
    }
}
