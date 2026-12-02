using UnityEngine;
using UnityEngine.InputSystem.XR;

// Week 7, Session 1 — Task 3 (code given in the lab sheet).
// One optional addition: the lab version only freezes the XR Origin, which stops
// *locomotion* (thumbstick / simulator movement) but not *physical* head translation,
// because head translation is applied to the Camera's local position by the
// TrackedPoseDriver. If you assign cameraPoseDriver, simulate3Dof also switches it to
// RotationOnly, which is what a real 3DoF headset actually reports.
public class ThreeDofSimulator : MonoBehaviour
{
    public Transform xrRig;      // the object that actually MOVES (XR Origin)
    public bool simulate3Dof = false;

    [Tooltip("Optional: the Main Camera's TrackedPoseDriver. Leave empty for the exact lab-sheet behaviour.")]
    public TrackedPoseDriver cameraPoseDriver;

    private Vector3 lockedPosition;
    private bool hasLockedPosition;

    void Update()
    {
        if (xrRig == null) return;

        if (cameraPoseDriver != null)
        {
            cameraPoseDriver.trackingType = simulate3Dof
                ? TrackedPoseDriver.TrackingType.RotationOnly
                : TrackedPoseDriver.TrackingType.RotationAndPosition;
        }

        if (simulate3Dof)
        {
            if (!hasLockedPosition)
            {
                lockedPosition = xrRig.position;
                hasLockedPosition = true;
            }
            // Rotation still comes through untouched -- only position is frozen.
            xrRig.position = lockedPosition;
        }
        else
        {
            hasLockedPosition = false;
        }
    }
}
