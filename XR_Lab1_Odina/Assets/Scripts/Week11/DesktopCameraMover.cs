using UnityEngine;

// Week 11 testing helper: with two desktop instances there is no headset, so "your view"
// is just the Main Camera. W/A/S/D move, Q/E down/up, hold Right Mouse to look.
// Only the FOCUSED window reacts, so the two instances can be driven independently.
public class DesktopCameraMover : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float lookSensitivity = 2.5f;
    private float yaw, pitch;

    void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void Update()
    {
        if (!Application.isFocused) return;

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * lookSensitivity, -80f, 80f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) move += transform.forward;
        if (Input.GetKey(KeyCode.S)) move -= transform.forward;
        if (Input.GetKey(KeyCode.D)) move += transform.right;
        if (Input.GetKey(KeyCode.A)) move -= transform.right;
        move.y = 0f;
        if (Input.GetKey(KeyCode.E)) move += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) move += Vector3.down;
        transform.position += move.normalized * moveSpeed * Time.deltaTime;
    }
}
