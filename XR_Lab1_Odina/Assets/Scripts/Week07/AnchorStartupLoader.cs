using UnityEngine;

// Week 7, Session 2 — Task 4: "Call LoadSavedAnchor once at startup (e.g. from a Start() method on another script)".
public class AnchorStartupLoader : MonoBehaviour
{
    public AnchorPersistence anchorPersistence;
    public MultiAnchorPersistence multiAnchorPersistence; // optional (extension)

    void Start()
    {
        if (anchorPersistence != null) anchorPersistence.LoadSavedAnchor();
        if (multiAnchorPersistence != null) multiAnchorPersistence.LoadAllSavedAnchors();
    }
}
