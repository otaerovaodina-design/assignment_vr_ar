using UnityEngine;

// Testing helper (not part of any lab sheet). The Meta XR Simulator only exists for
// Windows/macOS, so on Linux there is no way to "look around" a Meta OVRCameraRig scene
// in Play mode without a headset. When NO XR device is active, this lets you:
//   hold Right Mouse + move mouse = look, W/A/S/D = move, Q/E = down/up.
// When a headset IS active (Link / build) it does nothing.
public class DesktopRigFallbackControls : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float lookSensitivity = 2.5f;
    public float eyeHeightWithoutHeadset = 1.6f;

    private float yaw, pitch;
    private bool initialised;

    void Update()
    {
        if (UnityEngine.XR.XRSettings.isDeviceActive) return;

        if (!initialised)
        {
            initialised = true;
            yaw = transform.eulerAngles.y;
            if (transform.position.y < 0.5f) transform.position += Vector3.up * eyeHeightWithoutHeadset;
        }

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * lookSensitivity, -80f, 80f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) move += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) move += Vector3.back;
        if (Input.GetKey(KeyCode.A)) move += Vector3.left;
        if (Input.GetKey(KeyCode.D)) move += Vector3.right;
        if (Input.GetKey(KeyCode.E)) move += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) move += Vector3.down;
        Vector3 flat = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.z);
        transform.position += (flat + Vector3.up * move.y) * moveSpeed * Time.deltaTime;
    }
}
