using UnityEngine;
using Meta.XR.MRUtilityKit;

// Week 7, Session 2 — Task 2 (code given in the lab sheet).
// MRUK has no execution-order attribute, so without this OnEnable could run before MRUK.Awake has set
// MRUK.Instance (NullReferenceException). 100 = after every default-order script, including MRUK.
[DefaultExecutionOrder(100)]
public class SceneQuery : MonoBehaviour
{
    public GameObject floorMarkerPrefab;

    void OnEnable()
    {
        MRUK.Instance.SceneLoadedEvent.AddListener(OnSceneLoaded);
    }

    void OnDisable()
    {
        if (MRUK.Instance != null)
            MRUK.Instance.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }

    void OnSceneLoaded()
    {
        var room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogWarning("SceneQuery: no room loaded.");
            return;
        }

        var floor = room.GetFloorAnchor();
        var walls = room.GetWallAnchors();

        Debug.Log($"SceneQuery: found {walls.Count} wall anchor(s).");

        if (floor != null && floorMarkerPrefab != null)
        {
            Vector3 floorPos = floor.transform.position;
            Instantiate(floorMarkerPrefab, floorPos, Quaternion.identity);
            Debug.Log($"SceneQuery: floor marker placed at {floorPos}.");
        }
    }
}
