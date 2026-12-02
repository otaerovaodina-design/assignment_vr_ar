using UnityEngine;
using System.Collections.Generic;

// Week 7, Session 2 — Task 4 (code given in the lab sheet).
// One small safety change: the "wait until Created" loop also stops if the object was
// destroyed (e.g. you leave Play mode before the anchor is created, which always happens
// in the Linux Editor without a headset). Without it the loop would spin forever.
public class AnchorPersistence : MonoBehaviour
{
    public GameObject contentPrefab;
    private const string SavedAnchorUuidKey = "SavedAnchorUuid";

    // Call this where you spawn your placed content in Task 3.
    public async void CreateAndSaveAnchor(Vector3 position, Quaternion rotation)
    {
        var go = Instantiate(contentPrefab, position, rotation);
        var anchor = go.AddComponent<OVRSpatialAnchor>();

        while (anchor != null && !anchor.Created)
            await System.Threading.Tasks.Task.Yield();
        if (anchor == null) return; // destroyed / Play mode stopped

        var result = await anchor.SaveAnchorAsync();
        if (result.Success)
        {
            PlayerPrefs.SetString(SavedAnchorUuidKey, anchor.Uuid.ToString());
            PlayerPrefs.Save();
            Debug.Log($"AnchorPersistence: saved anchor {anchor.Uuid}.");
        }
        else
        {
            Debug.LogWarning("AnchorPersistence: save failed.");
        }
    }

    // Call this on startup to bring back last session's placed content.
    public async void LoadSavedAnchor()
    {
        if (!PlayerPrefs.HasKey(SavedAnchorUuidKey)) return;
        string uuidText = PlayerPrefs.GetString(SavedAnchorUuidKey);
        var uuid = System.Guid.Parse(uuidText);

        var unbound = new List<OVRSpatialAnchor.UnboundAnchor>();
        var loadResult = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(
            new[] { uuid }, unbound);

        if (!loadResult.Success || unbound.Count == 0) return;

        var ok = await unbound[0].LocalizeAsync();
        if (!ok) return;

        var go = Instantiate(contentPrefab);
        var anchor = go.AddComponent<OVRSpatialAnchor>();
        unbound[0].BindTo(anchor);
        Debug.Log($"AnchorPersistence: reloaded anchor {uuid}.");
    }
}
