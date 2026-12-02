using System.Collections;
using UnityEngine;
using Meta.XR.MRUtilityKit;

// Week 10, Session 1 — Task 3 helper. EffectMesh builds its wall meshes at runtime, so they
// can't be duplicated in the Editor. After the MRUK scene loads, this swaps the material of
// ONE wall (or all walls) to DepthOnlyOccluderMat, exactly as the lab sheet suggests.
// MRUK has no execution-order attribute, so without this OnEnable could run before MRUK.Awake has set
// MRUK.Instance (NullReferenceException). 100 = after every default-order script, including MRUK.
[DefaultExecutionOrder(100)]
public class OccluderMaterialSwapper : MonoBehaviour
{
    public Material occluderMaterial;
    public bool onlyFirstWall = true;
    public bool alsoFurniture = false;

    void OnEnable()
    {
        MRUK.Instance.SceneLoadedEvent.AddListener(OnSceneLoaded);
    }

    void OnDisable()
    {
        if (MRUK.Instance != null)
            MRUK.Instance.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }

    void OnSceneLoaded() => StartCoroutine(SwapNextFrame());

    IEnumerator SwapNextFrame()
    {
        yield return null; // let EffectMesh create its renderers first
        var room = MRUK.Instance.GetCurrentRoom();
        if (room == null || occluderMaterial == null) yield break;

        int swapped = 0;
        foreach (var anchor in room.Anchors)
        {
            bool isWall = anchor.HasAnyLabel(MRUKAnchor.SceneLabels.WALL_FACE);
            bool isFurniture = anchor.VolumeBounds.HasValue;
            if (!isWall && !(alsoFurniture && isFurniture)) continue;
            if (isWall && onlyFirstWall && swapped > 0) continue;

            foreach (var r in anchor.GetComponentsInChildren<MeshRenderer>())
            {
                r.sharedMaterial = occluderMaterial;
                swapped++;
            }
        }
        Debug.Log($"OccluderMaterialSwapper: {swapped} renderer(s) now write depth only.");
    }
}
