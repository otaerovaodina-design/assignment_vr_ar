using UnityEngine;

// Week 6, Session 1 — Task 2 (code given in the lab sheet)
// + "If You Finish Early": Left Shift dash (0.2 s burst, 2 s cooldown) timed with Time.time.
[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 6f;
    public Transform cameraTransform;
    public LayerMask groundMask;

    [Header("Extension: dash")]
    public float dashSpeedMultiplier = 3f;
    public float dashDuration = 0.2f;   // seconds of real time, not frames
    public float dashCooldown = 2f;     // seconds of real time, not frames

    private Rigidbody rb;
    private bool isGrounded;
    private bool jumpRequested;

    private float dashEndTime = -1f;
    private float nextDashAllowedTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Input is polled every RENDER frame, here in Update() --
        // but it is only ever APPLIED to the Rigidbody inside
        // FixedUpdate(), on the physics clock. See the diagram.
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        // EXTENSION: the dash is timed with Time.time, so it lasts 0.2 s on every machine.
        if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time >= nextDashAllowedTime)
        {
            dashEndTime = Time.time + dashDuration;
            nextDashAllowedTime = Time.time + dashCooldown;
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(
            transform.position - new Vector3(0f, 1f, 0f), 0.15f, groundMask);

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * v + camRight * h;
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        float speed = moveSpeed;
        if (Time.time < dashEndTime) speed *= dashSpeedMultiplier; // EXTENSION

        Vector3 flatVelocity = moveDir * speed;
        rb.linearVelocity = new Vector3(
            flatVelocity.x, rb.linearVelocity.y, flatVelocity.z);

        if (moveDir.sqrMagnitude > 0.01f)
        {
            transform.forward = moveDir;
        }

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpRequested = false;
        }
    }
}
