using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

// Week 11, Session 1 — Task 2 (code given in the lab sheet).
public class NetworkLauncherUI : MonoBehaviour
{
    public string ip = "127.0.0.1";
    public ushort port = 7777;

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(20, 20, 230, 110));
        var nm = NetworkManager.Singleton;

        if (nm.IsClient || nm.IsServer)
        {
            string role = nm.IsHost ? "HOST" :
                nm.IsServer ? "SERVER" : "CLIENT";
            GUILayout.Label("Connected as: " + role);
            GUILayout.EndArea();
            return;
        }

        if (GUILayout.Button("Start Host"))
        {
            SetConnectionData();
            nm.StartHost();
        }
        if (GUILayout.Button("Start Client"))
        {
            SetConnectionData();
            nm.StartClient();
        }
        GUILayout.EndArea();
    }

    void SetConnectionData()
    {
        var transport = NetworkManager.Singleton
            .GetComponent<UnityTransport>();
        transport.SetConnectionData(ip, port);
    }
}
