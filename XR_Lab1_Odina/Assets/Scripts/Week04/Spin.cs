using UnityEngine;

// Week 4, Session 1 — Task 1 (code given in the lab sheet).
public class Spin : MonoBehaviour
{
    [Range(0f, 180f)]
    public float degreesPerSecond = 45f;
    public bool isSpinning = true;

    void Start()
    {
        Debug.Log(gameObject.name + ": Spin script is running.");
    }

    void Update()
    {
        if (isSpinning)
        {
            // Time.deltaTime makes this frame-rate independent (see Task 3 answer in Docs/Week04.md).
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime);
        }
    }
}
