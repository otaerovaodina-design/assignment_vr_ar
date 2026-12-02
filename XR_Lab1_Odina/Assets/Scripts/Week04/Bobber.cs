using UnityEngine;

// Week 4, Session 1 — Task 2 (code given in the lab sheet).
public class Bobber : MonoBehaviour
{
    public float bobHeight = 0.2f;
    public float bobSpeed = 2f;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float newY = startPosition.y +
            Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
}
