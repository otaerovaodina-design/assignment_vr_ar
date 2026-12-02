using UnityEngine;

// Week 5, Session 2 — Task 3 (code given in the lab sheet).
public class HeadLockedMenu : MonoBehaviour
{
    public Transform headCamera;
    public float distance = 1.0f;
    public float heightOffset = -0.1f;

    void Update()
    {
        if (headCamera == null) return;

        Vector3 targetPos = headCamera.position + headCamera.forward * distance;
        targetPos.y += heightOffset;
        transform.position = targetPos;
        transform.LookAt(headCamera);
        transform.Rotate(0, 180, 0);
    }
}
