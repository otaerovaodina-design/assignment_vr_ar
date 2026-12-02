using System;
using UnityEngine;

// MR Utility Kit creates a hidden "MRUKGlobalContext" object before every scene and calls into the
// OVRPlugin native library each frame. Meta ships OVRPlugin for Android (Quest) and Windows only, so on
// a Linux desktop build or Linux Editor Play mode that call throws DllNotFoundException every frame
// (tens of thousands of log lines, nothing else changes). When the native library is missing we simply
// switch that component off. On Quest / Windows nothing happens.
// (Destroying it is not an option: MRUK recreates it in OnDestroy.)
public static class MrukNativeGuard
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void DisableMrukIfOvrPluginMissing()
    {
        try
        {
            _ = OVRPlugin.initialized;
            return; // native library is present
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }

        foreach (var mb in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            if (mb != null && mb.GetType().Name == "MRUKGlobalContext" && mb.enabled)
            {
                mb.enabled = false;
                Debug.Log("[XRLab] OVRPlugin is not available on this platform: MRUK global context disabled (no headset features here).");
            }
        }
    }
}
