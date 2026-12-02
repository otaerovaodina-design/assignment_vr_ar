using UnityEngine;
using Unity.Collections;
using Unity.Netcode;
using TMPro;

// Week 11, Session 2 — "If You Finish Early": a synced player name above each avatar.
// The owning client sets it ONCE on spawn through a ServerRpc; the server writes the
// NetworkVariable; everyone shows it on a world-space TMP_Text that billboards to the camera.
public class AvatarNameTag : NetworkBehaviour
{
    public TMP_Text label;
    public string namePrefix = "Player";

    private NetworkVariable<FixedString64Bytes> playerName =
        new NetworkVariable<FixedString64Bytes>(new FixedString64Bytes(""));

    public override void OnNetworkSpawn()
    {
        playerName.OnValueChanged += (_, v) => Show(v.ToString());
        Show(playerName.Value.ToString());

        if (IsOwner)
        {
            string chosen = $"{namePrefix} {OwnerClientId}";
            SetNameServerRpc(new FixedString64Bytes(chosen));
        }
    }

    [ServerRpc]
    private void SetNameServerRpc(FixedString64Bytes newName)
    {
        playerName.Value = newName;
    }

    void Show(string text)
    {
        if (label != null) label.text = text;
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (label == null || cam == null) return;
        label.transform.LookAt(cam.transform.position);
        label.transform.Rotate(0f, 180f, 0f);
    }
}
