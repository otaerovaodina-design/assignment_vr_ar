using UnityEngine;
using Unity.Netcode;

// Week 11, Session 2 — Task 3 (code given in the lab sheet).
public class PushableCrateNetwork : NetworkBehaviour
{
    public float pushForce = 4f;

    void OnCollisionEnter(Collision collision)
    {
        Vector3 dir = collision.transform.forward;
        RequestPushServerRpc(dir);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestPushServerRpc(Vector3 direction)
    {
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(direction * pushForce,
                ForceMode.Impulse);
    }
}
