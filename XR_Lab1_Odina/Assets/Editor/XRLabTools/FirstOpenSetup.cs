using System.IO;
using UnityEditor;
using UnityEngine;

namespace XRLabTools
{
    /// <summary>
    /// The active build platform is stored in Library/, which is not in git. A fresh clone on another
    /// PC would therefore open as "Windows/Mac/Linux" instead of Android (what the labs and the Week 1
    /// checker expect). On the FIRST open of the project on a machine (marker file in Library/), this
    /// switches the platform to Android once. Later manual platform switches (e.g. the Week 11 desktop
    /// build) are left alone.
    /// </summary>
    [InitializeOnLoad]
    static class FirstOpenSetup
    {
        const string Marker = "Library/XRLab_FirstOpenDone";

        static FirstOpenSetup()
        {
            if (File.Exists(Marker)) return;
            EditorApplication.delayCall += Run;
        }

        static void Run()
        {
            if (File.Exists(Marker)) return;
            Directory.CreateDirectory("Library");
            File.WriteAllText(Marker, "Android platform check done on first open.\n");

            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android) return;

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogWarning("[XRLab] This project targets Meta Quest (Android), but the Android Build Support module " +
                                 "is not installed for this Unity version. Unity Hub > Installs > 6000.6.6f1 > Add modules > " +
                                 "Android Build Support (with OpenJDK and Android SDK & NDK Tools).");
                return;
            }

            Debug.Log("[XRLab] First open on this computer: switching the build platform to Android (Meta Quest)...");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
    }
}
