using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

// Week 11, Session 2 — Task 2 spawn plumbing: when a client connects, the SERVER spawns a
// PlayerAvatar owned by that client with NetworkObject.InstantiateAndSpawn(...).
// (The host's own client also gets one.)
public class AvatarSpawner : MonoBehaviour
{
    public GameObject playerAvatarPrefab;
    private readonly HashSet<ulong> spawnedFor = new HashSet<ulong>();

    void Start()
    {
        var nm = NetworkManager.Singleton;
        nm.OnServerStarted += OnServerStarted;
        nm.OnClientConnectedCallback += OnClientConnected;
        nm.OnClientDisconnectCallback += id => spawnedFor.Remove(id);
    }

    void OnDestroy()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;
        nm.OnServerStarted -= OnServerStarted;
        nm.OnClientConnectedCallback -= OnClientConnected;
    }

    void OnServerStarted()
    {
        var nm = NetworkManager.Singleton;
        if (nm.IsHost) SpawnFor(nm.LocalClientId);
    }

    void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        SpawnFor(clientId);
    }

    void SpawnFor(ulong clientId)
    {
        if (playerAvatarPrefab == null || spawnedFor.Contains(clientId)) return;
        spawnedFor.Add(clientId);
        NetworkObject.InstantiateAndSpawn(playerAvatarPrefab, NetworkManager.Singleton, clientId);
        Debug.Log($"AvatarSpawner: spawned PlayerAvatar for client {clientId}.");
    }
}
