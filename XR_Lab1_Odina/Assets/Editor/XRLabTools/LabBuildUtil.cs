using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace XRLabTools
{
    /// <summary>Small helpers shared by the scene builders.</summary>
    public static class LabBuildUtil
    {
        public const string XriSamples = "Assets/Samples/XR Interaction Toolkit/3.6.1/";
        public const string XriRigPrefab = XriSamples + "Starter Assets/Prefabs/XR Origin (XR Rig).prefab";
        public const string XriSimulatorPrefab = XriSamples + "XR Interaction Simulator/XR Interaction Simulator.prefab";
        public const string OvrCameraRigPrefab = "Packages/com.meta.xr.sdk.core/Prefabs/OVRCameraRig.prefab";
        public const string MrukPrefab = "Packages/com.meta.xr.mrutilitykit/Core/Tools/MRUK.prefab";
        public const string EffectMeshPrefab = "Packages/com.meta.xr.mrutilitykit/Core/Tools/EffectMesh.prefab";
        public const string CameraRigBlockId = "e47682b9-c270-40b1-b16d-90b627a5ce1b";
        public const string GrabInteractionBlockId = "f8766c17-aaf8-4b55-9431-de8deea83842";

        public static readonly List<string> BuiltScenes = new List<string>();

        // ------------------------------------------------------------ folders / assets
        public static void EnsureFolder(string path)
        {
            path = path.TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)!.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static Shader LitShader => Shader.Find("Universal Render Pipeline/Lit");

        public static Material Mat(string assetPath, Color color, float smoothness = 0.3f)
        {
            EnsureFolder(Path.GetDirectoryName(assetPath)!.Replace('\\', '/'));
            var m = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (m == null)
            {
                m = new Material(LitShader);
                AssetDatabase.CreateAsset(m, assetPath);
            }
            m.shader = LitShader;
            m.SetColor("_BaseColor", color);
            m.color = color;
            m.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(m);
            return m;
        }

        public static GameObject SavePrefab(GameObject go, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            return prefab;
        }

        // ------------------------------------------------------------ scenes
        public static Scene NewScene(bool keepMainCamera, bool keepLight = true)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            if (!keepMainCamera)
            {
                var cam = GameObject.Find("Main Camera");
                if (cam != null) UnityEngine.Object.DestroyImmediate(cam);
            }
            if (!keepLight)
            {
                var light = GameObject.Find("Directional Light");
                if (light != null) UnityEngine.Object.DestroyImmediate(light);
            }
            return scene;
        }

        public static void SaveScene(Scene scene, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            EditorSceneManager.SaveScene(scene, path);
            if (!BuiltScenes.Contains(path)) BuiltScenes.Add(path);
            Debug.Log($"[XRLab] Saved scene {path}");
        }

        public static GameObject Prim(PrimitiveType type, string name, Vector3 position, Vector3 scale,
            Transform parent = null, Material material = null, bool localSpace = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            if (localSpace || parent == null) go.transform.localPosition = position; else go.transform.position = position;
            go.transform.localScale = scale;
            if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        public static GameObject Empty(string name, Vector3 position, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = position;
            return go;
        }

        public static GameObject Floor(string name, float sizeMeters, Material mat)
        {
            var plane = Prim(PrimitiveType.Plane, name, Vector3.zero, Vector3.one * (sizeMeters / 10f), null, mat);
            return plane;
        }

        // ------------------------------------------------------------ rigs
        public static GameObject AddXriRig(Vector3 position)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(XriRigPrefab);
            if (prefab == null) throw new Exception("XRI Starter Assets rig not found at " + XriRigPrefab);
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            rig.transform.position = position;
            if (UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>() == null)
                new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();
            return rig;
        }

        public static Camera XriCamera(GameObject rig) =>
            rig.GetComponentsInChildren<Camera>(true).First(c => c.CompareTag("MainCamera") || c.name == "Main Camera");

        public static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform child in root)
            {
                var r = FindDeep(child, name);
                if (r != null) return r;
            }
            return null;
        }

        public static void EnsureXREventSystem()
        {
            var es = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
            if (es == null) es = new GameObject("EventSystem").AddComponent<EventSystem>();
            foreach (var m in es.GetComponents<BaseInputModule>())
                if (!(m is XRUIInputModule)) UnityEngine.Object.DestroyImmediate(m);
            if (es.GetComponent<XRUIInputModule>() == null) es.gameObject.AddComponent<XRUIInputModule>();
        }

        /// <summary>Installs a Meta Building Block exactly like the Building Blocks window does.</summary>
        public static async Task<List<GameObject>> InstallBuildingBlock(string blockId, GameObject selected = null, int timeoutMs = 60000)
        {
            var utilsType = FindType("Meta.XR.BuildingBlocks.Editor.Utils");
            var getBlock = utilsType?.GetMethod("GetBlockData", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(string) }, null);
            var block = getBlock?.Invoke(null, new object[] { blockId });
            if (block == null) throw new Exception("Building block not found: " + blockId);

            var install = block.GetType().GetMethod("InstallWithDependencies",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(GameObject) }, null);
            var task = (Task)install!.Invoke(block, new object[] { selected });
            var finished = await Task.WhenAny(task, Task.Delay(timeoutMs));
            if (finished != task) throw new TimeoutException("Building block install timed out: " + blockId);
            await task; // rethrow if faulted
            return (List<GameObject>)task.GetType().GetProperty("Result")!.GetValue(task);
        }

        public static async Task<GameObject> AddMetaCameraRig()
        {
            try
            {
                var created = await InstallBuildingBlock(CameraRigBlockId);
                var rig = created.FirstOrDefault(g => g.GetComponent<OVRCameraRig>() != null)
                          ?? UnityEngine.Object.FindAnyObjectByType<OVRCameraRig>()?.gameObject;
                if (rig != null) { Debug.Log("[XRLab] Camera Rig building block installed."); return rig; }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[XRLab] Camera Rig block install failed, falling back to the prefab: " + (e.InnerException?.Message ?? e.Message));
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(OvrCameraRigPrefab);
            var go = (GameObject)UnityEngine.Object.Instantiate(prefab);
            go.name = "[BuildingBlock] Camera Rig";
            var bbType = FindType("Meta.XR.BuildingBlocks.BuildingBlock");
            if (bbType != null)
            {
                var bb = go.AddComponent(bbType);
                var so = new SerializedObject(bb);
                so.FindProperty("blockId").stringValue = CameraRigBlockId;
                so.FindProperty("version").intValue = 1;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            return go;
        }

        public static void SetOvrFloorLevel(GameObject rig)
        {
            var mgr = rig.GetComponentInChildren<OVRManager>(true) ?? UnityEngine.Object.FindAnyObjectByType<OVRManager>();
            if (mgr == null) return;
            var so = new SerializedObject(mgr);
            var p = so.FindProperty("_trackingOriginType");
            if (p != null) { p.enumValueIndex = (int)OVRManager.TrackingOrigin.FloorLevel; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static Type FindType(string fullName) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName)).FirstOrDefault(t => t != null);

        // ------------------------------------------------------------ UI
        public static Canvas WorldCanvas(string name, Vector3 position, Vector2 size, float scale, bool xrRaycaster = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.position = position;
            rt.localScale = Vector3.one * scale;
            if (xrRaycaster) go.AddComponent<TrackedDeviceGraphicRaycaster>();
            else go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static Image Panel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float fontSize,
            Vector2 anchorMin, Vector2 anchorMax, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = new Vector2(8, 4); rt.offsetMax = new Vector2(-8, -4);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = Color.white;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        public static Button Button(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = new Vector2(16, 6); rt.offsetMax = new Vector2(-16, -6);
            var img = go.GetComponent<Image>();
            img.color = new Color(0.2f, 0.45f, 0.85f, 1f);
            var btn = go.GetComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1f, 0.85f, 0.3f);
            colors.pressedColor = new Color(0.1f, 0.8f, 0.4f);
            btn.colors = colors;
            var t = Text(go.transform, "Text (TMP)", label, 26, Vector2.zero, Vector2.one);
            t.color = Color.white;
            return btn;
        }

        // ------------------------------------------------------------ build settings
        public static void WriteBuildSettings()
        {
            EditorBuildSettings.scenes = BuiltScenes.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            Debug.Log("[XRLab] Build settings scene list: " + string.Join(", ", BuiltScenes.Select(Path.GetFileNameWithoutExtension)));
        }
    }
}
