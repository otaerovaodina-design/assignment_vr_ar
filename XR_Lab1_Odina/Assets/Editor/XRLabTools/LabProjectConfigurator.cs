using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace XRLabTools
{
    /// <summary>
    /// Week 1, Session 1 — Task 1 project configuration, done by code so it is reproducible:
    /// Android build target, OpenXR on the Standalone AND Android tabs, Meta project settings,
    /// Meta "Project Setup Tool" Fix All + Apply All, and the Layers used by later labs.
    /// Menu: XR Lab Tools > 1. Configure Project.
    /// </summary>
    public static class LabProjectConfigurator
    {
        public const string LeftEyeOnlyLayer = "LeftEyeOnly";
        public const string RightEyeOnlyLayer = "RightEyeOnly";
        public const string GroundLayer = "Ground";

        [MenuItem("XR Lab Tools/1. Configure Project (XR, layers, Meta settings)", priority = 1)]
        public static void ConfigureFromMenu()
        {
            Configure();
            EditorUtility.DisplayDialog("XR Lab Tools", "Project configured. See the Console for details.", "OK");
        }

        public static void BatchConfigure()
        {
            try
            {
                Configure();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        public static void Configure()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                Debug.Log("[XRLab] Switching build target to Android...");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }

            EnsureLayers();
            ConfigureXRManagement();
            ConfigureOpenXRFeatures();
            ConfigureMetaProjectConfig();
            RunMetaProjectSetupFixAll();
            UndoUnwantedRecommendations();
            AssetDatabase.SaveAssets();
            Debug.Log("[XRLab] Configuration finished.");
        }

        // ---------------------------------------------------------------- layers
        public static void EnsureLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            foreach (var name in new[] { LeftEyeOnlyLayer, RightEyeOnlyLayer, GroundLayer })
            {
                bool exists = false;
                for (int i = 0; i < layers.arraySize; i++)
                    if (layers.GetArrayElementAtIndex(i).stringValue == name) exists = true;
                if (exists) continue;
                for (int i = 6; i < layers.arraySize; i++)
                {
                    var p = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(p.stringValue))
                    {
                        p.stringValue = name;
                        Debug.Log($"[XRLab] Added layer '{name}' at index {i}.");
                        break;
                    }
                }
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- XR Plug-in Management
        static void ConfigureXRManagement()
        {
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perBuild);
            if (perBuild == null)
            {
                Directory.CreateDirectory("Assets/XR");
                perBuild = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perBuild, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perBuild, true);
            }

            foreach (var group in new[] { BuildTargetGroup.Standalone, BuildTargetGroup.Android })
            {
                if (!perBuild.HasSettingsForBuildTarget(group)) perBuild.CreateDefaultSettingsForBuildTarget(group);
                if (!perBuild.HasManagerSettingsForBuildTarget(group)) perBuild.CreateDefaultManagerSettingsForBuildTarget(group);
                var settings = perBuild.SettingsForBuildTarget(group);
                settings.InitManagerOnStart = true;
                bool ok = XRPackageMetadataStore.AssignLoader(settings.AssignedSettings, "UnityEngine.XR.OpenXR.OpenXRLoader", group);
                Debug.Log($"[XRLab] OpenXR loader on {group}: {(ok ? "enabled" : "already enabled / failed")}");
                EditorUtility.SetDirty(settings);
                EditorUtility.SetDirty(settings.AssignedSettings);
            }
            EditorUtility.SetDirty(perBuild);
        }

        // ---------------------------------------------------------------- OpenXR features
        static void ConfigureOpenXRFeatures()
        {
            var wanted = new[]
            {
                "MetaQuestFeature", "MetaXRFeature", "HandTracking",
                "OculusTouchControllerProfile", "MetaQuestTouchPlusControllerProfile", "MetaQuestTouchProControllerProfile",
            };
            foreach (var group in new[] { BuildTargetGroup.Standalone, BuildTargetGroup.Android })
            {
                UnityEditor.XR.OpenXR.Features.FeatureHelpers.RefreshFeatures(group);
                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
                if (settings == null) { Debug.LogWarning($"[XRLab] No OpenXR settings for {group}"); continue; }
                foreach (var f in settings.GetFeatures())
                {
                    string n = f.GetType().Name;
                    if (!wanted.Contains(n)) continue;
                    if (group == BuildTargetGroup.Standalone && n == "MetaQuestFeature") continue; // Android only
                    if (!f.enabled) { f.enabled = true; EditorUtility.SetDirty(f); Debug.Log($"[XRLab] OpenXR feature {n} enabled on {group}"); }
                }
            }
        }

        // ---------------------------------------------------------------- Meta settings
        static void ConfigureMetaProjectConfig()
        {
            var cfg = OVRProjectConfig.CachedProjectConfig;
            cfg.handTrackingSupport = OVRProjectConfig.HandTrackingSupport.ControllersAndHands;
            cfg.anchorSupport = OVRProjectConfig.AnchorSupport.Enabled;               // Week 7 spatial anchors
            cfg.sceneSupport = OVRProjectConfig.FeatureSupport.Supported;              // Week 7/10 MRUK
            cfg.insightPassthroughSupport = OVRProjectConfig.FeatureSupport.Supported; // Week 10 passthrough
            OVRProjectConfig.CommitProjectConfig(cfg);
            Debug.Log("[XRLab] OVRProjectConfig: hands+controllers, anchors, scene, passthrough enabled.");
        }

        /// <summary>
        /// Two "Apply All" recommendations are reverted on purpose:
        ///  * URP Tile-Only Mode (+ removal of the normal post-processing data) on the Android renderer —
        ///    it disables the regular post-processing stack (Week 3 vignette extension) and features that
        ///    need intermediate textures, and was reported incompatible with these labs.
        ///  * Meta XR Operator (an AI-agent bridge for Play Mode) — not needed for the course, and its
        ///    OpenXR API layer cannot be registered on Linux anyway.
        /// </summary>
        public static void UndoUnwantedRecommendations()
        {
            const string rendererPath = "Assets/Settings/Mobile_Renderer.asset";
            var data = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(rendererPath);
            if (data != null)
            {
                var onTile = data.rendererFeatures.Where(f => f != null && f.GetType().Name == "OnTilePostProcessFeature").ToList();
                foreach (var f in onTile)
                {
                    data.rendererFeatures.Remove(f);
                    AssetDatabase.RemoveObjectFromAsset(f);
                    UnityEngine.Object.DestroyImmediate(f, true);
                }
                var so = new SerializedObject(data);
                var map = so.FindProperty("m_RendererFeatureMap");
                if (map != null && map.isArray) map.arraySize = data.rendererFeatures.Count;
                var tile = so.FindProperty("m_TileOnlyMode");
                if (tile != null) tile.boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                if (data.postProcessData == null)
                    data.postProcessData = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.PostProcessData>(
                        AssetDatabase.GUIDToAssetPath("41439944d30ece34e96484bdb6645b55"));
                EditorUtility.SetDirty(data);
                Debug.Log($"[XRLab] URP Mobile_Renderer: Tile-Only Mode off, post-processing data restored, removed {onTile.Count} On-Tile feature(s).");
            }

            var activator = AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
                .FirstOrDefault(t => t.Name == "MetaXROperatorActivator");
            var isActive = activator?.GetProperty("IsActivated", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (isActive != null && (bool)isActive.GetValue(null))
            {
                var deactivate = activator.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                    .FirstOrDefault(m => m.Name == "Deactivate");
                try
                {
                    deactivate?.Invoke(null, deactivate.GetParameters().Select(p => p.HasDefaultValue ? p.DefaultValue : null).ToArray());
                    Debug.Log("[XRLab] Meta XR Operator deactivated.");
                }
                catch (Exception e) { Debug.LogWarning("[XRLab] Could not deactivate Meta XR Operator: " + (e.InnerException?.Message ?? e.Message)); }
            }
        }

        /// <summary>Equivalent of Meta > Tools > Project Setup Tool > "Fix All" and "Apply All" on both tabs.</summary>
        public static void RunMetaProjectSetupFixAll()
        {
            var setupType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("OVRProjectSetup")).FirstOrDefault(t => t != null);
            if (setupType == null) { Debug.LogWarning("[XRLab] OVRProjectSetup not found; run Project Setup Tool manually."); return; }

            var fix = setupType.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                .FirstOrDefault(m => m.Name == "FixTasks" && m.GetParameters().Length == 6);
            var logEnum = setupType.GetNestedType("LogMessages", BindingFlags.NonPublic | BindingFlags.Public);
            if (fix == null || logEnum == null) { Debug.LogWarning("[XRLab] OVRProjectSetup.FixTasks not found."); return; }

            foreach (var group in new[] { BuildTargetGroup.Android, BuildTargetGroup.Standalone })
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    try
                    {
                        fix.Invoke(null, new object[] { group, null, Enum.ToObject(logEnum, 2), true, null, false });
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[XRLab] Project Setup fix pass {pass} on {group} threw: {e.InnerException?.Message ?? e.Message}");
                    }
                }
                Debug.Log($"[XRLab] Meta Project Setup Tool: Fix All / Apply All done for {group}.");
            }
        }
    }
}
