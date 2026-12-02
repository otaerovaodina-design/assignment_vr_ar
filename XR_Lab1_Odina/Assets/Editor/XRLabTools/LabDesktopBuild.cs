using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

namespace XRLabTools
{
    /// <summary>
    /// Week 11 — "File > Build Profiles, build your project to a folder... run the executable twice".
    /// Builds ONLY Lab11_Networking as a desktop app. The OpenXR loader is taken off the Standalone tab
    /// for this build only (and put back afterwards): the two desktop instances must not try to start
    /// a headset session, and no OpenXR validation is needed for a non-XR build.
    /// </summary>
    public static class LabDesktopBuild
    {
        const string Scene = "Assets/Scenes/Week11/Lab11_Networking.unity";

        [MenuItem("XR Lab Tools/Build Week 11 Desktop (Windows)", priority = 20)]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Builds/Week11_Windows/Lab11.exe");

        [MenuItem("XR Lab Tools/Build Week 11 Desktop (Linux)", priority = 21)]
        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, "Builds/Week11_Linux/Lab11.x86_64");

        public static void BatchBuildLinux()
        {
            var ok = Build(BuildTarget.StandaloneLinux64, "Builds/Week11_Linux/Lab11.x86_64");
            EditorApplication.Exit(ok ? 0 : 1);
        }

        static bool Build(BuildTarget target, string output)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            var xr = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);
            bool prevInit = xr != null && xr.InitManagerOnStart;
            const string loader = "UnityEngine.XR.OpenXR.OpenXRLoader";
            if (xr != null)
            {
                xr.InitManagerOnStart = false;
                XRPackageMetadataStore.RemoveLoader(xr.AssignedSettings, loader, BuildTargetGroup.Standalone);
            }
            var prevRunInBackground = PlayerSettings.runInBackground;
            PlayerSettings.runInBackground = true; // both windows keep simulating while the other has focus
            try
            {
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Scene },
                    locationPathName = output,
                    target = target,
                    targetGroup = BuildTargetGroup.Standalone,
                    options = BuildOptions.None,
                });
                Debug.Log($"[XRLab] Week 11 desktop build ({target}): {report.summary.result}, {report.summary.totalErrors} error(s) -> {output}");
                return report.summary.result == BuildResult.Succeeded;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return false;
            }
            finally
            {
                if (xr != null)
                {
                    XRPackageMetadataStore.AssignLoader(xr.AssignedSettings, loader, BuildTargetGroup.Standalone);
                    xr.InitManagerOnStart = prevInit;
                    EditorUtility.SetDirty(xr);
                    EditorUtility.SetDirty(xr.AssignedSettings);
                }
                PlayerSettings.runInBackground = prevRunInBackground;
                AssetDatabase.SaveAssets();
            }
        }
    }
}
