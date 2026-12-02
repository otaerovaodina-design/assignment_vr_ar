using System;
using System.Collections;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

// Week 11 testing helper (does nothing unless launched with command-line flags), used to
// verify the build headlessly:  ./Lab11.x86_64 -batchmode -nographics -autohost
//                               ./Lab11.x86_64 -batchmode -nographics -autoclient -autorandomize
// -autoquit <seconds> closes the instance after that many seconds.
public class NetworkAutoStart : MonoBehaviour
{
    IEnumerator Start()
    {
        string[] args = Environment.GetCommandLineArgs();
        bool host = Array.IndexOf(args, "-autohost") >= 0;
        bool client = Array.IndexOf(args, "-autoclient") >= 0;
        bool randomize = Array.IndexOf(args, "-autorandomize") >= 0;
        int qi = Array.IndexOf(args, "-autoquit");
        float quitAfter = qi >= 0 && qi + 1 < args.Length && float.TryParse(args[qi + 1], out var q) ? q : -1f;
        if (!host && !client) yield break;

        var nm = NetworkManager.Singleton;
        nm.GetComponent<UnityTransport>().SetConnectionData("127.0.0.1", 7777);
        nm.OnClientConnectedCallback += id => Debug.Log($"[AutoStart] client connected: {id} (IsServer={nm.IsServer})");
        bool ok = host ? nm.StartHost() : nm.StartClient();
        Debug.Log($"[AutoStart] {(host ? "StartHost" : "StartClient")} -> {ok}");

        if (randomize)
        {
            yield return new WaitUntil(() => nm.IsConnectedClient);
            yield return new WaitForSeconds(1f);
            var cube = FindAnyObjectByType<NetworkColorSync>();
            if (cube != null) { cube.RandomizeColorServerRpc(); Debug.Log("[AutoStart] RandomizeColorServerRpc sent from " + (nm.IsServer ? "host" : "client")); }
        }

        float t0 = Time.realtimeSinceStartup;
        Color last = Color.clear;
        while (quitAfter < 0 || Time.realtimeSinceStartup - t0 < quitAfter)
        {
            var cube = FindAnyObjectByType<NetworkColorSync>();
            var r = cube != null ? cube.GetComponent<Renderer>() : null;
            if (r != null && r.material.color != last)
            {
                last = r.material.color;
                Debug.Log($"[AutoStart] cube colour is now {last}");
            }
            yield return new WaitForSeconds(0.25f);
        }
        Debug.Log($"[AutoStart] avatars in scene: {FindObjectsByType<PlayerAvatarDriver>(FindObjectsSortMode.None).Length}");
        Application.Quit();
    }
}
