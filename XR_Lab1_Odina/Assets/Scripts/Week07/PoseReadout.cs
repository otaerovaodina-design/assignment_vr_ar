using UnityEngine;
using TMPro;

// Week 7, Session 1 — Task 2 (code given in the lab sheet).
public class PoseReadout : MonoBehaviour
{
    public Transform trackedCamera;  // your XR Origin's Camera
    public TMP_Text readoutText;

    void Update()
    {
        if (trackedCamera == null || readoutText == null) return;

        Vector3 pos = trackedCamera.position;
        Vector3 rot = trackedCamera.eulerAngles;

        readoutText.text =
            $"pos  x:{pos.x:F2}  y:{pos.y:F2}  z:{pos.z:F2}\n" +
            $"rot  pitch:{rot.x:F1}  yaw:{rot.y:F1}  roll:{rot.z:F1}";
    }
}
