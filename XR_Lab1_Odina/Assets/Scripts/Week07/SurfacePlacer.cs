using UnityEngine;

// Week 7, Session 2 — Task 3: place content flush on a detected surface.
// Desktop-testable version: casts a Physics.Raycast from `rayOrigin` (the camera, or a
// controller anchor such as RightControllerAnchor) against the EffectMesh colliders.
// Trigger: right index trigger on a Quest controller, left mouse button or P on desktop.
// If an AnchorPersistence is assigned (Task 4), it is used instead of a plain Instantiate.
public class SurfacePlacer : MonoBehaviour
{
    public Transform rayOrigin;
    public GameObject contentPrefab;
    public AnchorPersistence anchorPersistence;   // optional (Task 4)
    public MultiAnchorPersistence multiAnchorPersistence; // optional (extension), takes priority
    public float maxDistance = 20f;
    public LayerMask surfaceMask = ~0;
    public KeyCode placeKey = KeyCode.P;
    [Tooltip("Small lift along the normal so the object sits ON the surface instead of half inside it.")]
    public float surfaceOffset = 0.01f;

    void Update()
    {
        bool pressed = Input.GetKeyDown(placeKey) || Input.GetMouseButtonDown(0)
            || OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch);
        if (!pressed || rayOrigin == null) return;

        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance, surfaceMask,
                QueryTriggerInteraction.Ignore))
        {
            // Rotate the object's UP axis onto the surface normal => flush on floors AND walls.
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Vector3 position = hit.point + hit.normal * surfaceOffset;

            if (multiAnchorPersistence != null)
                multiAnchorPersistence.CreateAndSaveAnchor(position, rotation);
            else if (anchorPersistence != null)
                anchorPersistence.CreateAndSaveAnchor(position, rotation);
            else if (contentPrefab != null)
                Instantiate(contentPrefab, position, rotation);

            Debug.Log($"SurfacePlacer: placed on '{hit.collider.name}' at {hit.point}, normal {hit.normal}.");
        }
        else
        {
            Debug.Log("SurfacePlacer: ray did not hit any surface.");
        }
    }
}
