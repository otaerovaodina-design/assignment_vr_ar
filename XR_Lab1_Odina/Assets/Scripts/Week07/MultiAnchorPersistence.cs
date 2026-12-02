using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Week 7, Session 2 — "If You Finish Early": save and reload SEVERAL anchors.
// UUIDs are stored as one comma-separated PlayerPrefs string.
// To use it, assign this component to SurfacePlacer's Multi Anchor Persistence field
// (it then takes priority over the single-anchor AnchorPersistence).
public class MultiAnchorPersistence : MonoBehaviour
{
    public GameObject contentPrefab;
    private const string SavedAnchorListKey = "SavedAnchorUuidList";

    public async void CreateAndSaveAnchor(Vector3 position, Quaternion rotation)
    {
        var go = Instantiate(contentPrefab, position, rotation);
        var anchor = go.AddComponent<OVRSpatialAnchor>();

        while (anchor != null && !anchor.Created)
            await System.Threading.Tasks.Task.Yield();
        if (anchor == null) return;

        var result = await anchor.SaveAnchorAsync();
        if (!result.Success) { Debug.LogWarning("MultiAnchorPersistence: save failed."); return; }

        var list = ReadList();
        list.Add(anchor.Uuid);
        PlayerPrefs.SetString(SavedAnchorListKey, string.Join(",", list));
        PlayerPrefs.Save();
        Debug.Log($"MultiAnchorPersistence: saved anchor {anchor.Uuid} ({list.Count} total).");
    }

    public async void LoadAllSavedAnchors()
    {
        var uuids = ReadList();
        if (uuids.Count == 0) return;

        var unbound = new List<OVRSpatialAnchor.UnboundAnchor>();
        var loadResult = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(uuids, unbound);
        if (!loadResult.Success) { Debug.LogWarning("MultiAnchorPersistence: load failed."); return; }

        int restored = 0;
        foreach (var ua in unbound)
        {
            if (!await ua.LocalizeAsync()) continue;
            var go = Instantiate(contentPrefab);
            ua.BindTo(go.AddComponent<OVRSpatialAnchor>());
            restored++;
        }
        Debug.Log($"MultiAnchorPersistence: restored {restored}/{uuids.Count} anchors.");
    }

    public void ClearSavedList()
    {
        PlayerPrefs.DeleteKey(SavedAnchorListKey);
        PlayerPrefs.Save();
    }

    private static List<Guid> ReadList()
    {
        string raw = PlayerPrefs.GetString(SavedAnchorListKey, "");
        return raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => Guid.TryParse(s, out var g) ? g : Guid.Empty)
            .Where(g => g != Guid.Empty)
            .ToList();
    }
}
