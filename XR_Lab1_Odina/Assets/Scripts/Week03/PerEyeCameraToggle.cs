using UnityEngine;

// Week 3 helper. The monocular rig (Session 1, Task 3) deliberately breaks stereo, which would
// also spoil Session 2's distance-judgement task. F6 (or the right controller's B button)
// toggles OVRCameraRig.usePerEyeCameras: ON = per-eye cameras with the LeftEyeOnly /
// RightEyeOnly culling masks; OFF = normal CenterEyeAnchor stereo camera that sees everything.
public class PerEyeCameraToggle : MonoBehaviour
{
    public OVRCameraRig cameraRig;
    public KeyCode toggleKey = KeyCode.F6;

    void Update()
    {
        if (cameraRig == null) return;
        if (Input.GetKeyDown(toggleKey) || OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.RTouch))
        {
            cameraRig.usePerEyeCameras = !cameraRig.usePerEyeCameras;
            Debug.Log("Per-eye cameras: " + (cameraRig.usePerEyeCameras ? "ON (monocular test)" : "OFF (normal stereo)"));
        }
    }
}
