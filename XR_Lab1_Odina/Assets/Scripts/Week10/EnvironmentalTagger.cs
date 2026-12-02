using UnityEngine;
using TMPro;
using Meta.XR.MRUtilityKit;

// Week 10, Session 2 — Task 2 (code given in the lab sheet)
// + Task 3: each tag faces the viewer when it spawns (billboard once, like HeadLockedMenu)
// + "If You Finish Early": a third tag type on furniture VOLUME anchors (table, couch, ...).
// MRUK has no execution-order attribute, so without this OnEnable could run before MRUK.Awake has set
// MRUK.Instance (NullReferenceException). 100 = after every default-order script, including MRUK.
[DefaultExecutionOrder(100)]
public class EnvironmentalTagger : MonoBehaviour
{
    public GameObject infoTagPrefab;

    [Header("Extension: furniture volumes")]
    public bool tagFurniture = true;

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
        if (room == null) return;

        var floor = room.GetFloorAnchor();
        if (floor != null)
        {
            SpawnTag(floor.transform.position + Vector3.up * 0.4f,
                "Floor", "room footprint tracked");
        }

        var walls = room.GetWallAnchors();
        foreach (var wall in walls)
        {
            SpawnTag(wall.transform.position,
                "Wall", "est. heat-loss: moderate");
        }

        int furnitureCount = 0;
        if (tagFurniture)
        {
            foreach (var anchor in room.Anchors)
            {
                if (!anchor.VolumeBounds.HasValue) continue;
                Bounds b = anchor.VolumeBounds.Value;
                // Volume anchors' local bounds: put the tag just above the top of the volume.
                Vector3 top = anchor.transform.TransformPoint(b.center + Vector3.forward * b.extents.z);
                string label = anchor.Label.ToString();
                SpawnTag(top + Vector3.up * 0.25f, label, "est. standby power: 5 W (placeholder)");
                furnitureCount++;
            }
        }

        Debug.Log($"EnvironmentalTagger: placed 1 floor tag and {walls.Count} wall tag(s)" +
                  (tagFurniture ? $" and {furnitureCount} furniture tag(s)." : "."));
    }

    void SpawnTag(Vector3 position, string title, string subtitle)
    {
        if (infoTagPrefab == null) return;
        var go = Instantiate(infoTagPrefab, position, Quaternion.identity);

        // Task 3: face the player once, at spawn time.
        var cam = Camera.main;
        if (cam != null)
        {
            go.transform.LookAt(cam.transform.position);
            go.transform.Rotate(0f, 180f, 0f);
        }

        var texts = go.GetComponentsInChildren<TMP_Text>();
        if (texts.Length > 0) texts[0].text = $"{title}\n{subtitle}";
    }
}
