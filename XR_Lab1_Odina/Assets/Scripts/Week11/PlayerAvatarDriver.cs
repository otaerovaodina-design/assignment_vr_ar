using UnityEngine;
using Unity.Netcode;

// Week 11, Session 2 — Task 2 (code given in the lab sheet).
// NOTE: the PlayerAvatar prefab's NetworkTransform uses Authority Mode = Owner,
// so the position the OWNER writes here is what NGO replicates to everyone else.
public class PlayerAvatarDriver : NetworkBehaviour
{
    public Transform headTarget;

    void Update()
    {
        if (!IsOwner) return;

        if (headTarget == null)
        {
            var cam = Camera.main;
            if (cam == null) return;
            headTarget = cam.transform;
        }

        transform.position = headTarget.position;
        transform.rotation = headTarget.rotation;
    }
}
