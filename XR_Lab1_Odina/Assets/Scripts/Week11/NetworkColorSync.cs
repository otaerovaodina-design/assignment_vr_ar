using UnityEngine;
using Unity.Netcode;

// Week 11, Session 1 — Task 4 (code given in the lab sheet)
// + "If You Finish Early": a second NetworkVariable<float> for the cube's scale.
public class NetworkColorSync : NetworkBehaviour
{
    private NetworkVariable<Color> syncedColor =
        new NetworkVariable<Color>(Color.white);

    // EXTENSION: independent scale variable (server-authoritative, clamped).
    private NetworkVariable<float> syncedScale =
        new NetworkVariable<float>(1f);
    public float minScale = 0.5f;
    public float maxScale = 2f;
    private Vector3 baseScale;

    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        baseScale = transform.localScale;
    }

    public override void OnNetworkSpawn()
    {
        ApplyColor(syncedColor.Value);
        syncedColor.OnValueChanged += OnColorChanged;

        ApplyScale(syncedScale.Value);
        syncedScale.OnValueChanged += OnScaleChanged;
    }

    public override void OnNetworkDespawn()
    {
        syncedColor.OnValueChanged -= OnColorChanged;
        syncedScale.OnValueChanged -= OnScaleChanged;
    }

    private void OnColorChanged(Color oldC, Color newC)
    {
        ApplyColor(newC);
    }

    private void ApplyColor(Color c)
    {
        if (rend != null) rend.material.color = c;
    }

    private void OnScaleChanged(float oldS, float newS) => ApplyScale(newS);

    private void ApplyScale(float s)
    {
        transform.localScale = baseScale * Mathf.Clamp(s, minScale, maxScale);
    }

    [ServerRpc(RequireOwnership = false)]
    public void RandomizeColorServerRpc()
    {
        syncedColor.Value = new Color(
            Random.value, Random.value, Random.value);
    }

    [ServerRpc(RequireOwnership = false)]
    public void RandomizeScaleServerRpc()
    {
        syncedScale.Value = Random.Range(minScale, maxScale);
    }

    void OnGUI()
    {
        if (!IsSpawned) return;
        GUILayout.BeginArea(new Rect(20, 140, 230, 60));
        if (GUILayout.Button("Randomize Color"))
            RandomizeColorServerRpc();
        if (GUILayout.Button("Randomize Size"))
            RandomizeScaleServerRpc();
        GUILayout.EndArea();
    }
}
