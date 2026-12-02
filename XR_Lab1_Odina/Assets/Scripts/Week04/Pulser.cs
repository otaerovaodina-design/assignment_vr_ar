using UnityEngine;

// Week 4, Session 1 — "If You Finish Early": scales the object up and down smoothly.
// Works alongside Spin (rotation) and Bobber (position) because each script owns a
// different part of the Transform.
public class Pulser : MonoBehaviour
{
    [Tooltip("How far the scale swings away from the starting scale (0.15 = ±15%).")]
    [Range(0f, 0.5f)]
    public float pulseAmount = 0.15f;
    [Tooltip("Speed of the sine wave. Keep it a simple ratio of Bobber.bobSpeed so the motion looks deliberate.")]
    public float pulseSpeed = 4f;

    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float factor = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = startScale * factor;
    }
}
