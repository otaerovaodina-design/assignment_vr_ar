using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace XRLabTools
{
    /// <summary>
    /// Meta XR Core SDK v209's DevAgentBuildProcessor (callbackOrder 1) writes this computer's local IP
    /// address and the editor agent's access token into every build, even when the DevAgent feature is
    /// off. This runs right after it and blanks both values for the build when DevAgent is disabled,
    /// so APKs / desktop builds you hand in don't carry them. Meta's own post-build step then restores
    /// the editor asset exactly as before.
    /// </summary>
    class StripDevAgentFromBuilds : IPreprocessBuildWithReport
    {
        public int callbackOrder => 2;

        public void OnPreprocessBuild(BuildReport report)
        {
            var type = LabBuildUtil.FindType("Meta.XR.ImmersiveDebugger.DevAgent.RuntimeSettings");
            const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var settings = type?.GetProperty("Instance", F)?.GetValue(null) as ScriptableObject;
            if (settings == null) return;

            bool enabled = (bool)(type.GetProperty("Enabled", F)?.GetValue(settings) ?? false);
            if (enabled) return; // the user explicitly turned DevAgent on: leave Meta's behaviour alone

            type.GetProperty("ServerAddress", F)?.SetValue(settings, string.Empty);
            type.GetMethod("SetAccessToken", F)?.Invoke(settings, new object[] { string.Empty });
            EditorUtility.SetDirty(settings);
            Debug.Log("[XRLab] DevAgent is disabled: cleared the injected server address and access token for this build.");
        }
    }
}
