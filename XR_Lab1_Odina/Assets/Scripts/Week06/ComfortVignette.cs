using UnityEngine;

// Week 6, Session 2 — Task 3 (code given in the lab sheet)
// + "If You Finish Early": optional proportional mode (alpha follows speed via InverseLerp).
public class ComfortVignette : MonoBehaviour
{
    public Transform trackedOrigin;    // your XR Origin (or its Camera)
    public CanvasGroup vignetteGroup;  // CanvasGroup on the edge-bar Canvas
    public float speedThreshold = 0.05f; // m/s of SUSTAINED motion to react to
    public float fadeSpeed = 4f;

    [Header("Extension: proportional vignette")]
    public bool proportional = false;
    public float lowSpeed = 0.3f;   // m/s -> alpha 0
    public float highSpeed = 2.5f;  // m/s -> alpha 1

    private Vector3 lastPosition;
    private float targetAlpha;

    void Start()
    {
        lastPosition = trackedOrigin.position;
    }

    void Update()
    {
        float delta = (trackedOrigin.position - lastPosition).magnitude;
        float speed = delta / Time.deltaTime;
        lastPosition = trackedOrigin.position;

        if (proportional)
            targetAlpha = Mathf.InverseLerp(lowSpeed, highSpeed, speed);
        else
            targetAlpha = speed > speedThreshold ? 1f : 0f;

        vignetteGroup.alpha = Mathf.MoveTowards(
            vignetteGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
    }
}
