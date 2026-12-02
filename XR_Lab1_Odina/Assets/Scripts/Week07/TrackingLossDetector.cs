using UnityEngine;

// Week 7, Session 1 — Task 4 (code given in the lab sheet)
// + "If You Finish Early": also flags implausible ROTATIONAL speed.
public class TrackingLossDetector : MonoBehaviour
{
    public Transform trackedCamera;
    public float maxPlausibleSpeed = 8f; // m/s -- faster than a human head moves

    [Header("Extension: rotational check")]
    public bool checkRotation = true;
    public float maxPlausibleAngularSpeed = 720f; // deg/s -- faster than a human head turns

    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private bool hasLastPosition;

    void Update()
    {
        if (trackedCamera == null) return;

        if (hasLastPosition)
        {
            float delta = (trackedCamera.position - lastPosition).magnitude;
            float speed = delta / Time.deltaTime;
            if (speed > maxPlausibleSpeed)
            {
                string msg = $"Possible tracking loss: " +
                    $"implied speed {speed:F1} m/s this frame.";
                Debug.LogWarning(msg);
            }

            if (checkRotation)
            {
                float angle = Quaternion.Angle(lastRotation, trackedCamera.rotation);
                float angularSpeed = angle / Time.deltaTime;
                if (angularSpeed > maxPlausibleAngularSpeed)
                {
                    Debug.LogWarning($"Possible ROTATIONAL tracking loss: " +
                        $"implied angular speed {angularSpeed:F0} deg/s this frame.");
                }
            }
        }

        lastPosition = trackedCamera.position;
        lastRotation = trackedCamera.rotation;
        hasLastPosition = true;
    }
}
