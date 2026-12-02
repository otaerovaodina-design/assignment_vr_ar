using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Meta.XR.MRUtilityKit;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using static XRLabTools.LabBuildUtil;

namespace XRLabTools
{
    /// <summary>
    /// Builds every lab scene of the course (Weeks 1-7, 10-12) for group "Odina".
    /// Menu: XR Lab Tools > 2. Build All Lab Scenes. Batch: -executeMethod XRLabTools.LabSceneBuilder.BatchBuildScenes
    /// Re-running it overwrites the generated scenes/assets.
    /// </summary>
    public static class LabSceneBuilder
    {
        const string Mats = "Assets/Materials/";
        const string Prefabs = "Assets/Prefabs/";
        const string Scenes = "Assets/Scenes/";
        static readonly List<string> Report = new List<string>();

        [MenuItem("XR Lab Tools/2. Build All Lab Scenes", priority = 2)]
        public static async void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            await BuildAll();
            EditorUtility.DisplayDialog("XR Lab Tools", "All lab scenes built. See Assets/Scenes and the Console.", "OK");
        }

        public static async void BatchBuildScenes()
        {
            int code = 0;
            double start = EditorApplication.timeSinceStartup;
            EditorApplication.update += Watchdog;
            void Watchdog()
            {
                if (EditorApplication.timeSinceStartup - start > 1500) { Debug.LogError("[XRLab] Watchdog timeout"); EditorApplication.Exit(3); }
            }
            try { await BuildAll(); }
            catch (Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.update -= Watchdog;
            EditorApplication.Exit(code);
        }

        public static async Task BuildAll()
        {
            BuiltScenes.Clear();
            Report.Clear();
            LabProjectConfigurator.EnsureLayers();

            await Week01();
            Week02();
            await Week03Stereo();
            await Week03Vection();
            Week04Lifecycle();
            Week04Grab();
            Week05Modalities();
            Week05Menu();
            Week06ThirdPerson();
            Week06Locomotion();
            Week07Tracking();
            await Week07Anchors();
            await Week10Passthrough();
            await Week10Tags();
            Week11Networking();
            Week12Playtest();

            WriteBuildSettings();
            FixNetworkObjectHashes(Scenes + "Week11/Lab11_Networking.unity");
            ConfigureSimulatorSettings();
            AssetDatabase.SaveAssets();
            File.WriteAllLines("Logs/XRLab_BuildReport.txt", Report);
            foreach (var line in Report) Debug.Log("[XRLab][Report] " + line);
            Debug.Log("[XRLab] ALL SCENES BUILT");
        }

        static int LayerIndex(string name) => LayerMask.NameToLayer(name);

        // =====================================================================================
        // WEEK 1 — Lab1_Scene: Camera Rig block, two primitives, Grab Interaction block
        // =====================================================================================
        static async Task Week01()
        {
            var scene = NewScene(keepMainCamera: false); // Task 1.1: delete the default Main Camera
            var rig = await AddMetaCameraRig();          // Task 1.2: Camera Rig building block
            rig.AddComponent<DesktopRigFallbackControls>();

            var floor = Floor("Floor", 10, Mat(Mats + "Week01/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));
            var cube = Prim(PrimitiveType.Cube, "Cube", new Vector3(-0.5f, 0.9f, 2.0f), Vector3.one * 0.3f, null,
                Mat(Mats + "Week01/CubeOrange.mat", new Color(1f, 0.55f, 0.1f)));
            Prim(PrimitiveType.Sphere, "Sphere", new Vector3(0.6f, 1.2f, 3.0f), Vector3.one * 0.5f, null,
                Mat(Mats + "Week01/SphereBlue.mat", new Color(0.2f, 0.5f, 1f)));
            // a small stand so the grabbable cube doesn't fall to the floor before you reach it
            Prim(PrimitiveType.Cube, "CubeStand", new Vector3(-0.5f, 0.35f, 2.0f), new Vector3(0.5f, 0.7f, 0.5f), null,
                Mat(Mats + "Week01/Stand.mat", new Color(0.6f, 0.6f, 0.6f)));

            // Task 1.4: Grab Interaction building block on the cube
            try
            {
                Selection.activeGameObject = cube;
                var created = await InstallBuildingBlock(GrabInteractionBlockId, cube, 90000);
                Report.Add($"Week01: Grab Interaction block installed on Cube ({created.Count} object(s) created).");
            }
            catch (Exception e)
            {
                Report.Add("Week01: Grab Interaction block could NOT be installed automatically (" + (e.InnerException?.Message ?? e.Message) +
                           "). Add it by hand: Meta > Tools > Building Blocks > Grab Interaction, with Cube selected.");
            }

            SaveScene(scene, Scenes + "Week01/Lab1_Scene.unity");
        }

        // =====================================================================================
        // WEEK 2 — Transform puzzle (Session 1) + ProBuilder->FBX->Prefab pipeline (Session 2)
        // =====================================================================================
        static void Week02()
        {
            var scene = NewScene(keepMainCamera: true);
            var cam = Camera.main.transform;
            cam.position = new Vector3(1.8f, 1.6f, -2.2f);
            cam.LookAt(new Vector3(0.3f, 0.7f, 0f));
            Floor("Floor", 10, Mat(Mats + "Week02/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));

            var wood = Mat(Mats + "Week02/Wood.mat", new Color(0.55f, 0.36f, 0.2f));
            var legMat = Mat(Mats + "Week02/Legs.mat", new Color(0.8f, 0.62f, 0.2f));
            var signMat = Mat(Mats + "Week02/Sign.mat", new Color(0.15f, 0.25f, 0.55f));

            // ---- Session 1, Task 1: values from the "Transform Puzzle Target" diagram
            var table = new GameObject("Table");
            table.transform.position = Vector3.zero;
            Prim(PrimitiveType.Cube, "TableTop", new Vector3(0f, 0.75f, 0f), new Vector3(1.2f, 0.05f, 0.8f), table.transform, wood, true);
            var legScale = new Vector3(0.05f, 0.375f, 0.05f);
            Prim(PrimitiveType.Cylinder, "Leg_FL", new Vector3(0.55f, 0.375f, 0.35f), legScale, table.transform, legMat, true);
            Prim(PrimitiveType.Cylinder, "Leg_FR", new Vector3(0.55f, 0.375f, -0.35f), legScale, table.transform, legMat, true);
            Prim(PrimitiveType.Cylinder, "Leg_BL", new Vector3(-0.55f, 0.375f, 0.35f), legScale, table.transform, legMat, true);
            Prim(PrimitiveType.Cylinder, "Leg_BR", new Vector3(-0.55f, 0.375f, -0.35f), legScale, table.transform, legMat, true);
            var sign = Prim(PrimitiveType.Cube, "Sign", new Vector3(0f, 0.9f, 0f), new Vector3(0.3f, 0.3f, 0.02f), table.transform, signMat, true);
            sign.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);

            // ---- Session 1, Task 2: hierarchy experiment, performed for real and recorded
            var parentA = Empty("Parent_A", new Vector3(-3f, 0f, 1f));
            var parentB = Empty("Parent_B", new Vector3(-1f, 0f, 2f));
            var expCube = Prim(PrimitiveType.Cube, "Cube", new Vector3(0.5f, 0f, 0f), Vector3.one * 0.3f, parentA.transform,
                Mat(Mats + "Week02/Experiment.mat", new Color(0.9f, 0.2f, 0.3f)), true);
            Vector3 localBefore = expCube.transform.localPosition, worldBefore = expCube.transform.position;
            expCube.transform.SetParent(parentB.transform, worldPositionStays: true); // = dragging in the Hierarchy
            Vector3 localAfter = expCube.transform.localPosition, worldAfter = expCube.transform.position;
            Report.Add($"Week02 reparent: Parent_A={parentA.transform.position} Parent_B={parentB.transform.position} | " +
                       $"local before {Fmt(localBefore)} world before {Fmt(worldBefore)} | local after {Fmt(localAfter)} world after {Fmt(worldAfter)}");

            // ---- Session 2: ProBuilder fallback prop -> FBX -> Assets/Models -> Prefab -> placed on the table
            var crateMat = Mat(Mats + "Week02/Crate.mat", new Color(0.72f, 0.5f, 0.25f));
            var cratePrefab = BuildProp("Crate", BuildProBuilderCrate, crateMat);
            var crate = (GameObject)PrefabUtility.InstantiatePrefab(cratePrefab);
            crate.transform.position = new Vector3(0.35f, 0.775f, 0.1f); // on the tabletop (top surface y = 0.775), clear of the Sign

            // Extension: a second prop through the same pipeline
            var stoolMat = Mat(Mats + "Week02/Stool.mat", new Color(0.3f, 0.3f, 0.32f));
            var stoolPrefab = BuildProp("Stool", BuildProBuilderStool, stoolMat);
            var stool = (GameObject)PrefabUtility.InstantiatePrefab(stoolPrefab);
            stool.transform.position = new Vector3(1.1f, 0f, -0.2f);

            SaveScene(scene, Scenes + "Week02/Lab2_TransformPuzzle.unity");
        }

        static string Fmt(Vector3 v) => $"({v.x:0.##}, {v.y:0.##}, {v.z:0.##})";

        static GameObject BuildProp(string name, Func<Material, GameObject> build, Material mat)
        {
            EnsureFolder("Assets/Models");
            EnsureFolder("Assets/Prefabs");
            // Model file written from the ProBuilder mesh (ProBuilder's "Export > Obj" equivalent).
            // On a machine with 3ds Max you would export Crate.fbx here instead; the rest is identical.
            string fbxPath = $"Assets/Models/{name}.obj";
            var src = build(mat);
            ObjExporter.Export(src, fbxPath);
            SaveProBuilderSource(src, name);
            UnityEngine.Object.DestroyImmediate(src);
            AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);

            var importer = (ModelImporter)AssetImporter.GetAtPath(fbxPath);
            importer.globalScale = 1f;          // "Scale Factor" — 1 Unity unit = 1 m for this export
            importer.useFileScale = true;       // "Convert Units"
            importer.importNormals = ModelImporterNormals.Import;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            foreach (var r in instance.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = mat;
            if (instance.GetComponentInChildren<Collider>() == null)
                foreach (var mf in instance.GetComponentsInChildren<MeshFilter>()) mf.gameObject.AddComponent<BoxCollider>();
            var renderers = instance.GetComponentsInChildren<Renderer>();
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, $"Assets/Prefabs/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(instance);
            Report.Add($"Week02: {name} (ProBuilder) -> {fbxPath} -> Assets/Prefabs/{name}.prefab (Scale Factor 1); imported size {Fmt(b.size)} m");
            return prefab;
        }

        // Keeps the editable ProBuilder original too (the "source file" deliverable of the fallback route).
        static void SaveProBuilderSource(GameObject src, string name)
        {
            EnsureFolder("Assets/Models/ProBuilderSource");
            var copy = UnityEngine.Object.Instantiate(src);
            copy.name = name + "_ProBuilder";
            foreach (var pb in copy.GetComponentsInChildren<ProBuilderMesh>())
            {
                pb.ToMesh();
                pb.Refresh();
            }
            PrefabUtility.SaveAsPrefabAsset(copy, $"Assets/Models/ProBuilderSource/{name}_ProBuilder.prefab");
            UnityEngine.Object.DestroyImmediate(copy);
        }

        static GameObject BuildProBuilderCrate(Material mat)
        {
            var pb = ShapeGenerator.GenerateCube(PivotLocation.Center, new Vector3(0.3f, 0.3f, 0.3f));
            pb.name = "Crate";
            try
            {
                var edges = pb.faces.SelectMany(f => f.edges).ToList();
                Bevel.BevelEdges(pb, edges, 0.015f);
            }
            catch (Exception e) { Debug.LogWarning("[XRLab] Bevel skipped: " + e.Message); }
            pb.TranslateVertices(Enumerable.Range(0, pb.vertexCount), new Vector3(0f, 0.15f, 0f)); // pivot at the bottom
            pb.ToMesh();
            pb.Refresh();
            pb.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return pb.gameObject;
        }

        static GameObject BuildProBuilderStool(Material mat)
        {
            var root = new GameObject("Stool");
            var seat = ShapeGenerator.GenerateCylinder(PivotLocation.Center, 16, 0.18f, 0.04f, 0);
            seat.name = "Seat";
            seat.transform.SetParent(root.transform, false);
            seat.transform.localPosition = new Vector3(0f, 0.46f, 0f);
            seat.GetComponent<MeshRenderer>().sharedMaterial = mat;
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                var leg = ShapeGenerator.GenerateCylinder(PivotLocation.Center, 8, 0.02f, 0.44f, 0);
                leg.name = "Leg_" + i;
                leg.transform.SetParent(root.transform, false);
                leg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.12f, 0.22f, Mathf.Sin(a) * 0.12f);
                leg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return root;
        }

        // =====================================================================================
        // WEEK 3 — Session 1: XR Origin settings, Scale Reference Kit, monocular rig
        // =====================================================================================
        static async Task Week03Stereo()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = await AddMetaCameraRig();
            rig.AddComponent<DesktopRigFallbackControls>();
            SetOvrFloorLevel(rig);
            var ovrRig = rig.GetComponent<OVRCameraRig>();
            var trackingSpace = FindDeep(rig.transform, "TrackingSpace");
            var center = FindDeep(rig.transform, "CenterEyeAnchor").GetComponent<Camera>();

            // Task 1: XR Origin with Tracking Origin Mode = Floor and Camera = the stereo camera
            var xrOrigin = rig.AddComponent<XROrigin>();
            xrOrigin.Origin = rig;
            xrOrigin.CameraFloorOffsetObject = trackingSpace.gameObject;
            xrOrigin.Camera = center;
            xrOrigin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;

            Floor("Floor", 30, Mat(Mats + "Week03/Floor.mat", new Color(0.3f, 0.32f, 0.35f)));
            var refMat = Mat(Mats + "Week03/Reference.mat", new Color(0.85f, 0.85f, 0.9f));

            // Task 2: Scale Reference Kit (XR Origin at 0,0,0 facing +Z), resting on the floor
            var cube = Prim(PrimitiveType.Cube, "Ref_Cube1m", new Vector3(0f, 0.5f, 2f), Vector3.one, null, refMat);
            var human = Prim(PrimitiveType.Capsule, "Ref_Human1_7m", new Vector3(0f, 0.85f, 5f), new Vector3(1f, 0.85f, 1f), null, refMat);
            Prim(PrimitiveType.Sphere, "Ref_Sphere30cm", new Vector3(0f, 0.15f, 10f), Vector3.one * 0.3f, null, refMat);

            // Task 3: LeftEyeOnly layer on the cube; extension: RightEyeOnly on the capsule
            int left = LayerIndex(LabProjectConfigurator.LeftEyeOnlyLayer);
            int right = LayerIndex(LabProjectConfigurator.RightEyeOnlyLayer);
            cube.layer = left;
            human.layer = right;

            ovrRig.usePerEyeCameras = true;
            var leftCam = FindDeep(rig.transform, "LeftEyeAnchor").GetComponent<Camera>();
            var rightCam = FindDeep(rig.transform, "RightEyeAnchor").GetComponent<Camera>();
            leftCam.cullingMask = ~0 & ~(1 << right);    // left eye: sees LeftEyeOnly, not RightEyeOnly
            rightCam.cullingMask = ~0 & ~(1 << left);    // right eye: LeftEyeOnly UNCHECKED
            center.cullingMask = ~0;                     // normal stereo camera (when per-eye is toggled off)
            rig.AddComponent<PerEyeCameraToggle>().cameraRig = ovrRig;

            Report.Add($"Week03 S1: layers LeftEyeOnly={left}, RightEyeOnly={right}; RightEyeAnchor mask excludes LeftEyeOnly; LeftEyeAnchor mask excludes RightEyeOnly.");
            SaveScene(scene, Scenes + "Week03/Lab3_StereoLayers.unity");
        }

        // =====================================================================================
        // WEEK 3 — Session 2: vection cylinder, 3 Animation Clips + Animator Controller (Speed)
        // =====================================================================================
        static async Task Week03Vection()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = await AddMetaCameraRig();
            rig.AddComponent<DesktopRigFallbackControls>();
            SetOvrFloorLevel(rig);
            RenderSettings.skybox = null;

            Floor("Floor", 12, Mat(Mats + "Week03/Floor.mat", new Color(0.3f, 0.32f, 0.35f)));

            // Striped, double-sided material so rotation is visible from INSIDE the cylinder
            var stripes = StripesTexture("Assets/Textures/Week03/Stripes.png");
            var stripeMat = Mat(Mats + "Week03/VectionStripes.mat", Color.white, 0f);
            stripeMat.SetTexture("_BaseMap", stripes);
            stripeMat.mainTexture = stripes;
            stripeMat.SetTextureScale("_BaseMap", new Vector2(12f, 1f));
            stripeMat.SetFloat("_Cull", 0f); // Render Face: Both
            stripeMat.doubleSidedGI = true;
            EditorUtility.SetDirty(stripeMat);

            var cyl = Prim(PrimitiveType.Cylinder, "VectionCylinder", new Vector3(0f, 0f, 0f), new Vector3(10f, 10f, 10f), null, stripeMat);
            UnityEngine.Object.DestroyImmediate(cyl.GetComponent<Collider>());

            EnsureFolder("Assets/Animations/Week03");
            var slow = RotationClip("Assets/Animations/Week03/Rotate_Slow.anim", 36f);
            var medium = RotationClip("Assets/Animations/Week03/Rotate_Medium.anim", 12f);
            var fast = RotationClip("Assets/Animations/Week03/Rotate_Fast.anim", 6f);

            string ctrlPath = "Assets/Animations/Week03/VectionCylinder.controller";
            AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Int);
            var sm = ctrl.layers[0].stateMachine;
            var sSlow = sm.AddState("Rotate_Slow", new Vector3(250, 0));
            var sMed = sm.AddState("Rotate_Medium", new Vector3(250, 120));
            var sFast = sm.AddState("Rotate_Fast", new Vector3(250, 240));
            sSlow.motion = slow; sMed.motion = medium; sFast.motion = fast;
            sm.defaultState = sSlow;
            var states = new[] { (sSlow, 0), (sMed, 1), (sFast, 2) };
            foreach (var (src, _) in states)
                foreach (var (dst, value) in states)
                {
                    if (src == dst) continue;
                    var t = src.AddTransition(dst);
                    t.hasExitTime = false;
                    t.duration = 0f;
                    t.AddCondition(AnimatorConditionMode.Equals, value, "Speed");
                }
            EditorUtility.SetDirty(ctrl);
            cyl.AddComponent<Animator>().runtimeAnimatorController = ctrl;

            // Extension: URP Vignette (disabled; enable this object for the Fast_Vignette condition)
            EnsureFolder("Assets/Settings/Week03");
            string profPath = "Assets/Settings/Week03/VignetteProfile.asset";
            AssetDatabase.DeleteAsset(profPath);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, profPath);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.5f);
            vignette.smoothness.Override(0.6f);
            AssetDatabase.AddObjectToAsset(vignette, profile);
            EditorUtility.SetDirty(profile);
            var volGo = new GameObject("Vignette_Extension (enable for Fast_Vignette)");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
            volGo.SetActive(false);
            foreach (var c in rig.GetComponentsInChildren<Camera>(true))
            {
                var data = c.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = true;
            }

            SaveScene(scene, Scenes + "Week03/Lab3_Vection.unity");
        }

        static Texture2D StripesTexture(string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            var tex = new Texture2D(64, 8, TextureFormat.RGBA32, false);
            for (int x = 0; x < 64; x++)
                for (int y = 0; y < 8; y++)
                    tex.SetPixel(x, y, x < 32 ? new Color(0.08f, 0.08f, 0.1f) : new Color(0.95f, 0.95f, 0.95f));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.filterMode = FilterMode.Bilinear;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static AnimationClip RotationClip(string path, float secondsPerTurn)
        {
            AssetDatabase.DeleteAsset(path);
            var clip = new AnimationClip { name = Path.GetFileNameWithoutExtension(path) };
            var x = EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.x");
            var y = EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.y");
            var z = EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.z");
            AnimationUtility.SetEditorCurve(clip, x, AnimationCurve.Constant(0f, secondsPerTurn, 0f));
            AnimationUtility.SetEditorCurve(clip, y, AnimationCurve.Linear(0f, 0f, secondsPerTurn, 360f));
            AnimationUtility.SetEditorCurve(clip, z, AnimationCurve.Constant(0f, secondsPerTurn, 0f));
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        // =====================================================================================
        // WEEK 4 — Session 1: Spin + Bobber (+ Pulser) on one cube
        // =====================================================================================
        static void Week04Lifecycle()
        {
            var scene = NewScene(keepMainCamera: true);
            var cam = Camera.main.transform;
            cam.position = new Vector3(0f, 1.5f, -3f);
            cam.LookAt(new Vector3(0f, 1f, 0f));
            Floor("Floor", 10, Mat(Mats + "Week04/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));
            var cube = Prim(PrimitiveType.Cube, "Cube", new Vector3(0f, 1f, 0f), Vector3.one * 0.6f, null,
                Mat(Mats + "Week04/Cube.mat", new Color(0.95f, 0.45f, 0.15f)));
            cube.AddComponent<Spin>();
            cube.AddComponent<Bobber>();
            var pulser = cube.AddComponent<Pulser>(); // extension — tuned: bob 2 rad/s, pulse 4 rad/s (2:1)
            pulser.pulseSpeed = 4f;
            SaveScene(scene, Scenes + "Week04/Lab4_Lifecycle.unity");
        }

        // =====================================================================================
        // WEEK 4 — Session 2: XR Grab Interactable + GrabFeedback wired to Select Entered/Exited
        // =====================================================================================
        static void Week04Grab()
        {
            var scene = NewScene(keepMainCamera: false);
            AddXriRig(Vector3.zero);
            Floor("Floor", 10, Mat(Mats + "Week04/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));
            Prim(PrimitiveType.Cube, "Pedestal", new Vector3(0f, 0.4f, 0.6f), new Vector3(0.6f, 0.8f, 0.6f), null,
                Mat(Mats + "Week04/Pedestal.mat", new Color(0.6f, 0.6f, 0.62f)));
            var cube = Prim(PrimitiveType.Cube, "GrabCube", new Vector3(0f, 0.95f, 0.6f), Vector3.one * 0.15f, null,
                Mat(Mats + "Week04/GrabCube.mat", new Color(0.85f, 0.2f, 0.25f)));
            cube.AddComponent<Rigidbody>();
            var grab = cube.AddComponent<XRGrabInteractable>();
            var fb = cube.AddComponent<GrabFeedback>();
            UnityEventTools.AddVoidPersistentListener(grab.selectEntered, fb.OnGrabbed);
            UnityEventTools.AddVoidPersistentListener(grab.selectExited, fb.OnReleased);
            SaveScene(scene, Scenes + "Week04/Lab4_Grab.unity");
        }

        // =====================================================================================
        // WEEK 5 — Session 1: NearTarget / FarTarget, 4 events each
        // =====================================================================================
        static void Week05Modalities()
        {
            var scene = NewScene(keepMainCamera: false);
            AddXriRig(Vector3.zero);
            Floor("Floor", 12, Mat(Mats + "Week05/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));
            var baseMat = Mat(Mats + "Week05/Target.mat", new Color(0.55f, 0.55f, 0.6f));
            var near = Prim(PrimitiveType.Cube, "NearTarget", new Vector3(0f, 1.1f, 0.45f), Vector3.one * 0.15f, null, baseMat);
            var far = Prim(PrimitiveType.Cube, "FarTarget", new Vector3(0f, 1.3f, 3.0f), Vector3.one * 0.35f, null, baseMat);
            foreach (var t in new[] { near, far })
            {
                var si = t.AddComponent<XRSimpleInteractable>();
                var fb = t.AddComponent<InteractionFeedback>();
                UnityEventTools.AddVoidPersistentListener(si.hoverEntered, fb.OnHoverStart);
                UnityEventTools.AddVoidPersistentListener(si.hoverExited, fb.OnHoverEnd);
                // Extension overload: logs WHICH interactor selected (also turns cyan)
                UnityEventTools.AddPersistentListener(si.selectEntered, fb.OnSelected);
                UnityEventTools.AddVoidPersistentListener(si.selectExited, fb.OnDeselected);
            }
            SaveScene(scene, Scenes + "Week05/Lab5_InteractionModalities.unity");
        }

        // =====================================================================================
        // WEEK 5 — Session 2: world-space spatial menu + attachment modes
        // =====================================================================================
        static void Week05Menu()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = AddXriRig(Vector3.zero);
            var cam = XriCamera(rig);
            EnsureXREventSystem();
            Floor("Floor", 12, Mat(Mats + "Week05/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));

            var target = Prim(PrimitiveType.Cube, "ColorTarget", new Vector3(-0.8f, 1.0f, 2.0f), Vector3.one * 0.4f, null,
                Mat(Mats + "Week05/ColorTarget.mat", Color.white));
            var spawnPoint = Empty("SpawnPoint", new Vector3(0.8f, 1.6f, 2.0f));
            var spawnSrc = Prim(PrimitiveType.Sphere, "SpawnedSphere", Vector3.zero, Vector3.one * 0.2f, null,
                Mat(Mats + "Week05/Spawned.mat", new Color(0.3f, 0.9f, 0.5f)));
            spawnSrc.AddComponent<Rigidbody>();
            var spawnPrefab = SavePrefab(spawnSrc, Prefabs + "Week05/SpawnedSphere.prefab");
            UnityEngine.Object.DestroyImmediate(spawnSrc);

            // Task 1: World Space canvas 400x300, scaled to ~40 cm wide
            var canvas = WorldCanvas("SpatialMenuCanvas", new Vector3(0f, 1.4f, 1.5f), new Vector2(400, 300), 0.001f);
            Panel(canvas.transform, "Background", new Color(0.08f, 0.1f, 0.14f, 0.92f));
            Text(canvas.transform, "Title", "Spatial Menu", 34, new Vector2(0, 0.78f), new Vector2(1, 1));
            var b1 = Button(canvas.transform, "ChangeColorButton", "Change Color", new Vector2(0, 0.53f), new Vector2(1, 0.78f));
            var b2 = Button(canvas.transform, "SpawnObjectButton", "Spawn Object", new Vector2(0, 0.28f), new Vector2(1, 0.53f));
            var b3 = Button(canvas.transform, "ResetSceneButton", "Reset Scene", new Vector2(0, 0.03f), new Vector2(1, 0.28f));

            // Task 2: MenuActions + OnClick wiring
            var actions = canvas.gameObject.AddComponent<MenuActions>();
            actions.targetRenderer = target.GetComponent<Renderer>();
            actions.spawnPrefab = spawnPrefab;
            actions.spawnPoint = spawnPoint.transform;
            UnityEventTools.AddVoidPersistentListener(b1.onClick, actions.ChangeColor);
            UnityEventTools.AddVoidPersistentListener(b2.onClick, actions.SpawnObject);
            UnityEventTools.AddVoidPersistentListener(b3.onClick, actions.ResetScene);

            // Task 3: head-locked script (off by default = world-locked) + switcher for the 4 modes
            var head = canvas.gameObject.AddComponent<HeadLockedMenu>();
            head.headCamera = cam.transform;
            head.enabled = false;
            var sw = canvas.gameObject.AddComponent<MenuAttachmentSwitcher>();
            sw.headCamera = cam.transform;
            sw.headLockedMenu = head;
            sw.handAnchor = FindDeep(rig.transform, "Left Controller");

            SaveScene(scene, Scenes + "Week05/Lab5_SpatialMenu.unity");
        }

        // =====================================================================================
        // WEEK 6 — Session 1: desktop third-person controller + orbit camera + crates
        // =====================================================================================
        static void Week06ThirdPerson()
        {
            var scene = NewScene(keepMainCamera: true);
            int ground = LayerIndex(LabProjectConfigurator.GroundLayer);
            var groundMat = Mat(Mats + "Week06/Ground.mat", new Color(0.3f, 0.45f, 0.3f));
            var obstacleMat = Mat(Mats + "Week06/Obstacle.mat", new Color(0.6f, 0.6f, 0.62f));
            var courseRoot = new GameObject("ObstacleCourse");
            var floor = Floor("Ground", 40, groundMat);
            floor.transform.SetParent(courseRoot.transform);
            floor.layer = ground;

            void Block(string n, Vector3 p, Vector3 s, Vector3 euler)
            {
                var b = Prim(PrimitiveType.Cube, n, p, s, courseRoot.transform, obstacleMat);
                b.transform.rotation = Quaternion.Euler(euler);
                b.layer = ground;
            }
            Block("Ramp_1", new Vector3(4f, 0.6f, 6f), new Vector3(3f, 0.3f, 5f), new Vector3(-15f, 0f, 0f));
            Block("Ramp_2", new Vector3(-5f, 0.9f, 4f), new Vector3(3f, 0.3f, 6f), new Vector3(-20f, 90f, 0f));
            Block("Step_1", new Vector3(0f, 0.15f, 10f), new Vector3(4f, 0.3f, 1.5f), Vector3.zero);
            Block("Step_2", new Vector3(0f, 0.3f, 11.5f), new Vector3(4f, 0.6f, 1.5f), Vector3.zero);
            Block("Step_3", new Vector3(0f, 0.45f, 13f), new Vector3(4f, 0.9f, 1.5f), Vector3.zero);
            Block("Wall_1", new Vector3(-8f, 0.5f, -2f), new Vector3(0.4f, 1f, 8f), Vector3.zero);
            Block("Wall_2", new Vector3(8f, 0.5f, -2f), new Vector3(0.4f, 1f, 8f), Vector3.zero);
            Block("Wall_3", new Vector3(0f, 0.4f, -7f), new Vector3(10f, 0.8f, 0.4f), Vector3.zero);

            var player = Prim(PrimitiveType.Capsule, "Player", new Vector3(0f, 1f, 0f), Vector3.one, null,
                Mat(Mats + "Week06/Player.mat", new Color(0.2f, 0.5f, 0.95f)));
            var rb = player.AddComponent<Rigidbody>();
            rb.mass = 5f;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.linearDamping = 1f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            var ctrl = player.AddComponent<ThirdPersonController>();
            ctrl.groundMask = 1 << ground;

            var crateMat = Mat(Mats + "Week06/Crate.mat", new Color(0.72f, 0.5f, 0.25f));
            void Crate(string n, float mass, Vector3 p)
            {
                var c = Prim(PrimitiveType.Cube, n, p, Vector3.one * 0.8f, null, crateMat);
                c.AddComponent<Rigidbody>().mass = mass;
            }
            Crate("Crate_Light", 1f, new Vector3(2f, 0.5f, 2f));
            Crate("Crate_Medium", 5f, new Vector3(-2f, 0.5f, 2.5f));
            Crate("Crate_Heavy", 20f, new Vector3(0f, 0.5f, -3.5f));

            var camGo = Camera.main.gameObject;
            var orbit = camGo.AddComponent<OrbitCamera>();
            orbit.target = player.transform;
            ctrl.cameraTransform = camGo.transform;
            SaveScene(scene, Scenes + "Week06/Lab6_ThirdPerson.unity");
        }

        // =====================================================================================
        // WEEK 6 — Session 2: teleport + continuous move/turn, comfort vignette, TestCrate
        // =====================================================================================
        static void Week06Locomotion()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = AddXriRig(Vector3.zero);
            var cam = XriCamera(rig);
            var floor = Floor("Ground", 40, Mat(Mats + "Week06/Ground.mat", new Color(0.3f, 0.45f, 0.3f)));
            floor.AddComponent<TeleportationArea>();   // Task 1: valid teleport destination
            // Task 1/2: the Starter Assets rig already contains Teleportation Provider, Continuous Move
            // Provider and Continuous/Snap Turn Providers under "Locomotion". Enable smooth move + smooth turn.
            EnableSmoothLocomotion(rig);

            var obstacleMat = Mat(Mats + "Week06/Obstacle.mat", new Color(0.6f, 0.6f, 0.62f));
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Prim(PrimitiveType.Cube, "Pillar_" + i, new Vector3(Mathf.Cos(a) * 7f, 1.5f, Mathf.Sin(a) * 7f + 6f),
                    new Vector3(0.6f, 3f, 0.6f), null, obstacleMat);
            }
            Prim(PrimitiveType.Cube, "CrateTable", new Vector3(0f, 0.4f, 0.8f), new Vector3(0.8f, 0.8f, 0.6f), null, obstacleMat);

            // Task 4: TestCrate — Rigidbody mass 2 + XR Grab Interactable (throw on detach)
            var crate = Prim(PrimitiveType.Cube, "TestCrate", new Vector3(0f, 0.95f, 0.8f), Vector3.one * 0.25f, null,
                Mat(Mats + "Week06/Crate.mat", new Color(0.72f, 0.5f, 0.25f)));
            crate.AddComponent<Rigidbody>().mass = 2f;
            var grab = crate.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = true;

            // Task 3: Screen Space - Camera canvas, CanvasGroup, 4 dark edge bars, ComfortVignette
            var vg = new GameObject("ComfortVignetteCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            var canvas = vg.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 0.3f;
            var group = vg.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            var dark = new Color(0f, 0f, 0f, 0.85f);
            EdgeBar(vg.transform, "Top", dark, new Vector2(0, 0.78f), new Vector2(1, 1));
            EdgeBar(vg.transform, "Bottom", dark, new Vector2(0, 0), new Vector2(1, 0.22f));
            EdgeBar(vg.transform, "Left", dark, new Vector2(0, 0.22f), new Vector2(0.2f, 0.78f));
            EdgeBar(vg.transform, "Right", dark, new Vector2(0.8f, 0.22f), new Vector2(1, 0.78f));
            var cv = vg.AddComponent<ComfortVignette>();
            cv.trackedOrigin = rig.transform;
            cv.vignetteGroup = group;

            SaveScene(scene, Scenes + "Week06/Lab6_VRLocomotion.unity");
        }

        static void EdgeBar(Transform parent, string name, Color c, Vector2 min, Vector2 max)
        {
            var img = Panel(parent, name, c);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            img.raycastTarget = false;
        }

        static void EnableSmoothLocomotion(GameObject rig)
        {
            foreach (var mb in rig.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || mb.GetType().Name != "ControllerInputActionManager") continue;
                var so = new SerializedObject(mb);
                bool isLeft = mb.name.Contains("Left");
                var move = so.FindProperty("m_SmoothMotionEnabled");
                var turn = so.FindProperty("m_SmoothTurnEnabled");
                if (move != null) move.boolValue = isLeft;   // left stick = continuous move
                if (turn != null) turn.boolValue = !isLeft;  // right stick = continuous turn
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // =====================================================================================
        // WEEK 7 — Session 1: pose readout, 3DoF simulator, tracking-loss detector
        // =====================================================================================
        static void Week07Tracking()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = AddXriRig(Vector3.zero);
            var cam = XriCamera(rig);
            Floor("Floor", 12, Mat(Mats + "Week07/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));

            var canvas = WorldCanvas("PoseReadoutCanvas", new Vector3(-0.6f, 1.5f, 1.3f), new Vector2(520, 140), 0.0012f, false);
            canvas.transform.rotation = Quaternion.Euler(0f, -20f, 0f);
            Panel(canvas.transform, "Background", new Color(0f, 0f, 0f, 0.75f));
            var text = Text(canvas.transform, "PoseReadoutText", "pos / rot", 30, Vector2.zero, Vector2.one, TextAlignmentOptions.Left);
            var pr = canvas.gameObject.AddComponent<PoseReadout>();
            pr.trackedCamera = cam.transform;
            pr.readoutText = text;
            canvas.gameObject.AddComponent<TrackingLossDetector>().trackedCamera = cam.transform;

            var markerMat = Mat(Mats + "Week07/Marker.mat", new Color(1f, 0.8f, 0.1f));
            Prim(PrimitiveType.Cube, "Marker_Near", new Vector3(0f, 1.2f, 0.5f), Vector3.one * 0.1f, null, markerMat);
            Prim(PrimitiveType.Cube, "Marker_Mid", new Vector3(0f, 1.2f, 2f), Vector3.one * 0.15f, null, markerMat);
            Prim(PrimitiveType.Cube, "Marker_Far", new Vector3(0f, 1.2f, 4f), Vector3.one * 0.2f, null, markerMat);

            var sim = rig.AddComponent<ThreeDofSimulator>();
            sim.xrRig = rig.transform;
            sim.cameraPoseDriver = cam.GetComponent<TrackedPoseDriver>();
            rig.AddComponent<TeleportTestKey>().xrRig = rig.transform;
            SaveScene(scene, Scenes + "Week07/Lab7_Tracking.unity");
        }

        // =====================================================================================
        // WEEK 7 — Session 2: MRUK sample room, SceneQuery, surface placement, anchors
        // =====================================================================================
        static async Task<GameObject> AddMrukRoom(bool effectMeshColliders, Material effectMaterial = null)
        {
            var mrukGo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(MrukPrefab));
            var mruk = mrukGo.GetComponent<MRUK>();
            mruk.SceneSettings.DataSource = MRUK.SceneDataSource.Prefab; // synthetic sample room; switch to Device on headset
            EditorUtility.SetDirty(mruk);

            var emGo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EffectMeshPrefab));
            var em = emGo.GetComponent<EffectMesh>();
            em.Colliders = effectMeshColliders;
            if (effectMaterial != null) em.MeshMaterial = effectMaterial;
            var so = new SerializedObject(em);
            var hide = so.FindProperty("hideMesh");
            if (hide != null) hide.boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(em);
            await Task.Yield();
            return mrukGo;
        }

        static async Task Week07Anchors()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = await AddMetaCameraRig();
            rig.AddComponent<DesktopRigFallbackControls>();
            SetOvrFloorLevel(rig);
            await AddMrukRoom(effectMeshColliders: true, Mat(Mats + "Week07/RoomSurface.mat", new Color(0.7f, 0.8f, 0.95f, 1f)));

            var markerSrc = Prim(PrimitiveType.Cylinder, "FloorMarker", Vector3.zero, new Vector3(0.4f, 0.01f, 0.4f), null,
                Mat(Mats + "Week07/FloorMarker.mat", new Color(1f, 0.2f, 0.6f)));
            UnityEngine.Object.DestroyImmediate(markerSrc.GetComponent<Collider>());
            var floorMarker = SavePrefab(markerSrc, Prefabs + "Week07/FloorMarker.prefab");
            UnityEngine.Object.DestroyImmediate(markerSrc);

            var contentSrc = Prim(PrimitiveType.Cylinder, "PlacedContent", Vector3.zero, new Vector3(0.12f, 0.02f, 0.12f), null,
                Mat(Mats + "Week07/PlacedContent.mat", new Color(0.1f, 0.9f, 0.9f)));
            UnityEngine.Object.DestroyImmediate(contentSrc.GetComponent<Collider>());
            var content = SavePrefab(contentSrc, Prefabs + "Week07/PlacedContent.prefab");
            UnityEngine.Object.DestroyImmediate(contentSrc);

            var sq = new GameObject("SceneQuery").AddComponent<SceneQuery>();
            sq.floorMarkerPrefab = floorMarker;

            var anchors = new GameObject("Anchors");
            var ap = anchors.AddComponent<AnchorPersistence>();
            ap.contentPrefab = content;
            var multi = anchors.AddComponent<MultiAnchorPersistence>(); // extension (assign in SurfacePlacer to use)
            multi.contentPrefab = content;
            anchors.AddComponent<AnchorStartupLoader>().anchorPersistence = ap;

            var placer = new GameObject("SurfacePlacer").AddComponent<SurfacePlacer>();
            placer.rayOrigin = FindDeep(rig.transform, "CenterEyeAnchor");
            placer.contentPrefab = content;
            placer.anchorPersistence = ap;

            SaveScene(scene, Scenes + "Week07/Lab7_SpatialAnchors.unity");
        }

        // =====================================================================================
        // WEEK 10 — Session 1: passthrough + depth-only occluder
        // =====================================================================================
        static async Task<GameObject> PassthroughRig()
        {
            var rig = await AddMetaCameraRig();
            rig.AddComponent<DesktopRigFallbackControls>();
            SetOvrFloorLevel(rig);
            var mgr = rig.GetComponentInChildren<OVRManager>(true);
            if (mgr != null)
            {
                mgr.isInsightPassthroughEnabled = true;  // Quest Features > Passthrough enabled
                EditorUtility.SetDirty(mgr);
            }
            var pt = new GameObject("PassthroughLayer").AddComponent<OVRPassthroughLayer>(); // not on the rig itself
            // OVRPassthroughLayer defaults to Underlay: passthrough is drawn BEHIND all virtual content.
            RenderSettings.skybox = null;                    // Lighting > Environment > Skybox Material = None
            foreach (var c in rig.GetComponentsInChildren<Camera>(true))
            {
                c.clearFlags = CameraClearFlags.SolidColor;   // Background Type = Solid Color
                c.backgroundColor = new Color(0f, 0f, 0f, 0f); // (0,0,0,0) — transparent
            }
            return rig;
        }

        static async Task Week10Passthrough()
        {
            var scene = NewScene(keepMainCamera: false);
            await PassthroughRig();
            Shader occShader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Scripts/Week10/DepthOnlyOccluder.shader");
            EnsureFolder(Mats + "Week10");
            string occPath = Mats + "Week10/DepthOnlyOccluderMat.mat";
            var occMat = AssetDatabase.LoadAssetAtPath<Material>(occPath);
            if (occMat == null) { occMat = new Material(occShader); AssetDatabase.CreateAsset(occMat, occPath); }
            occMat.shader = occShader;
            EditorUtility.SetDirty(occMat);

            await AddMrukRoom(effectMeshColliders: true, Mat(Mats + "Week10/RoomSurface.mat", new Color(0.7f, 0.8f, 0.95f)));
            var swapper = new GameObject("OccluderMaterialSwapper").AddComponent<OccluderMaterialSwapper>();
            swapper.occluderMaterial = occMat;
            swapper.onlyFirstWall = true;

            // A plain cube in front of the start position (Task 2 check)
            var testMat = Mat(Mats + "Week10/TestCube.mat", new Color(1f, 0.5f, 0.1f));
            Prim(PrimitiveType.Cube, "PassthroughTestCube", new Vector3(0f, 1.2f, 1.0f), Vector3.one * 0.2f, null, testMat);

            // Task 3 self-check without a headset: virtual stand-in walls
            var test = new GameObject("OcclusionTest_StandInWalls");
            Prim(PrimitiveType.Cube, "StandInWall_Opaque", new Vector3(-0.6f, 1.2f, 1.6f), new Vector3(0.5f, 0.6f, 0.05f), test.transform,
                Mat(Mats + "Week10/StandInWall.mat", new Color(0.5f, 0.5f, 0.55f)));
            Prim(PrimitiveType.Cube, "Cube_BehindOpaque", new Vector3(-0.6f, 1.2f, 2.0f), Vector3.one * 0.25f, test.transform, testMat);
            Prim(PrimitiveType.Cube, "StandInWall_DepthOnly", new Vector3(0.6f, 1.2f, 1.6f), new Vector3(0.5f, 0.6f, 0.05f), test.transform, occMat);
            Prim(PrimitiveType.Cube, "Cube_BehindDepthOnly", new Vector3(0.6f, 1.2f, 2.0f), Vector3.one * 0.25f, test.transform, testMat);

            SaveScene(scene, Scenes + "Week10/Lab10_PassthroughOcclusion.unity");
        }

        // =====================================================================================
        // WEEK 10 — Session 2: Environmental Info Tags
        // =====================================================================================
        static async Task Week10Tags()
        {
            var scene = NewScene(keepMainCamera: false);
            await PassthroughRig();
            await AddMrukRoom(effectMeshColliders: false, Mat(Mats + "Week10/RoomSurface.mat", new Color(0.7f, 0.8f, 0.95f)));

            // InfoTag prefab: world-space canvas ~25 cm wide, panel + TMP_Text
            var tagCanvas = WorldCanvas("InfoTag", Vector3.zero, new Vector2(250, 110), 0.001f, false);
            Panel(tagCanvas.transform, "Panel", new Color(0.05f, 0.25f, 0.12f, 0.85f));
            Text(tagCanvas.transform, "Label", "Title\nsubtitle", 24, Vector2.zero, Vector2.one);
            var tagPrefab = SavePrefab(tagCanvas.gameObject, Prefabs + "Week10/InfoTag.prefab");
            UnityEngine.Object.DestroyImmediate(tagCanvas.gameObject);

            var tagger = new GameObject("EnvironmentalTagger").AddComponent<EnvironmentalTagger>();
            tagger.infoTagPrefab = tagPrefab;
            SaveScene(scene, Scenes + "Week10/Lab10_EnvironmentalTags.unity");
        }

        // =====================================================================================
        // WEEK 11 — Netcode: NetworkManager, color cube, avatars, shared crate
        // =====================================================================================
        static void Week11Networking()
        {
            var scene = NewScene(keepMainCamera: true);
            var camGo = Camera.main.gameObject;
            camGo.transform.position = new Vector3(0f, 1.6f, -4f);
            camGo.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
            camGo.AddComponent<DesktopCameraMover>();
            Floor("Floor", 20, Mat(Mats + "Week11/Floor.mat", new Color(0.35f, 0.37f, 0.4f)));

            // Session 1 — NetworkManager + Unity Transport + launcher UI
            var nmGo = new GameObject("NetworkManager");
            var nm = nmGo.AddComponent<NetworkManager>();
            var transport = nmGo.AddComponent<UnityTransport>();
            nm.NetworkConfig = nm.NetworkConfig ?? new NetworkConfig();
            nm.NetworkConfig.NetworkTransport = transport;
            nmGo.AddComponent<NetworkLauncherUI>();
            nmGo.AddComponent<NetworkAutoStart>();

            // Session 1 — Task 4: scene-placed cube with NetworkObject + NetworkColorSync
            var colorCube = Prim(PrimitiveType.Cube, "ColorCube", new Vector3(-1.5f, 0.75f, 1f), Vector3.one * 0.6f, null,
                Mat(Mats + "Week11/ColorCube.mat", Color.white));
            colorCube.AddComponent<NetworkObject>();
            colorCube.AddComponent<NetworkColorSync>();

            // Session 2 — PlayerAvatar prefab (NetworkObject + owner-authoritative NetworkTransform)
            var avatar = Prim(PrimitiveType.Capsule, "PlayerAvatar", Vector3.zero, new Vector3(0.5f, 0.85f, 0.5f), null,
                Mat(Mats + "Week11/Avatar.mat", new Color(0.3f, 0.6f, 1f)));
            var visor = Prim(PrimitiveType.Cube, "Visor (shows facing)", new Vector3(0f, 0.55f, 0.45f), new Vector3(0.7f, 0.15f, 0.15f),
                avatar.transform, Mat(Mats + "Week11/Visor.mat", new Color(0.1f, 0.1f, 0.12f)), true);
            UnityEngine.Object.DestroyImmediate(visor.GetComponent<Collider>());
            var arb = avatar.AddComponent<Rigidbody>();
            arb.isKinematic = true;   // collider that can push the crate on the server
            arb.useGravity = false;
            avatar.AddComponent<NetworkObject>();
            var nt = avatar.AddComponent<NetworkTransform>();
            nt.AuthorityMode = NetworkTransform.AuthorityModes.Owner; // the owner drives its own avatar
            avatar.AddComponent<PlayerAvatarDriver>();
            // Extension: synced name tag
            var labelGo = new GameObject("NameLabel", typeof(TextMeshPro));
            labelGo.transform.SetParent(avatar.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            labelGo.transform.localScale = new Vector3(1f / 0.5f, 1f / 0.85f, 1f / 0.5f) * 0.1f;
            var tmp = labelGo.GetComponent<TextMeshPro>();
            tmp.text = "Player";
            tmp.fontSize = 6;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(10, 2);
            avatar.AddComponent<AvatarNameTag>().label = tmp;
            var avatarPrefab = SavePrefab(avatar, Prefabs + "Week11/PlayerAvatar.prefab");
            UnityEngine.Object.DestroyImmediate(avatar);

            string listPath = Prefabs + "Week11/Week11NetworkPrefabs.asset";
            AssetDatabase.DeleteAsset(listPath);
            var list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            AssetDatabase.CreateAsset(list, listPath);
            list.Add(new NetworkPrefab { Prefab = avatarPrefab });
            EditorUtility.SetDirty(list);
            // NGO auto-attaches its generated DefaultNetworkPrefabs list to a new NetworkManager; that list
            // also contains PlayerAvatar (and some Meta SDK sample prefabs), which would register the avatar
            // twice ("duplicate GlobalObjectIdHash"). Use only our explicit list.
            nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Clear();
            nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list);
            nmGo.AddComponent<AvatarSpawner>().playerAvatarPrefab = avatarPrefab;

            // Session 2 — shared pushable crate
            var crate = Prim(PrimitiveType.Cube, "SharedCrate", new Vector3(1f, 0.4f, 1.5f), Vector3.one * 0.8f, null,
                Mat(Mats + "Week11/Crate.mat", new Color(0.72f, 0.5f, 0.25f)));
            crate.AddComponent<Rigidbody>().mass = 3f;
            crate.AddComponent<NetworkObject>();
            crate.AddComponent<NetworkTransform>();
            crate.AddComponent<NetworkRigidbody>();
            crate.AddComponent<PushableCrateNetwork>();
            EditorUtility.SetDirty(nm);

            SaveScene(scene, Scenes + "Week11/Lab11_Networking.unity");
        }

        // =====================================================================================
        // WEEK 12 — instrumented playtest scene (InteractionLogger + 3 tasks + struggle detector)
        // =====================================================================================
        static void Week12Playtest()
        {
            var scene = NewScene(keepMainCamera: false);
            var rig = AddXriRig(Vector3.zero);
            var cam = XriCamera(rig);
            EnableSmoothLocomotion(rig);
            EnsureXREventSystem();
            var floor = Floor("Ground", 30, Mat(Mats + "Week12/Ground.mat", new Color(0.32f, 0.4f, 0.45f)));
            floor.AddComponent<TeleportationArea>();

            var gm = new GameObject("GameManager");
            var logger = gm.AddComponent<InteractionLogger>();
            var struggle = gm.AddComponent<StruggleDetector>();
            struggle.logger = logger;
            struggle.player = cam.transform;

            PlaytestTask NewTask(string n) { var t = new GameObject("Task_" + n).AddComponent<PlaytestTask>(); t.logger = logger; t.taskName = n; t.transform.SetParent(gm.transform); return t; }
            var t1 = NewTask("PickUpCrate");
            var t2 = NewTask("PaintTheLamp");
            var t3 = NewTask("ReachGreenZone");
            t1.startOnSceneLoad = true;
            t1.nextTask = t2;
            t2.nextTask = t3;

            // Task 1: pick up the crate on the table
            var mat = Mat(Mats + "Week12/Neutral.mat", new Color(0.6f, 0.6f, 0.62f));
            Prim(PrimitiveType.Cube, "Table", new Vector3(0.6f, 0.4f, 1.2f), new Vector3(0.9f, 0.8f, 0.6f), null, mat);
            var crate = Prim(PrimitiveType.Cube, "Crate", new Vector3(0.6f, 0.92f, 1.2f), Vector3.one * 0.2f, null,
                Mat(Mats + "Week12/Crate.mat", new Color(0.72f, 0.5f, 0.25f)));
            crate.AddComponent<Rigidbody>();
            var grab = crate.AddComponent<XRGrabInteractable>();
            UnityEventTools.AddVoidPersistentListener(grab.selectEntered, t1.CompleteTask);

            // Task 2: change the lamp colour from the menu
            var lamp = Prim(PrimitiveType.Sphere, "Lamp", new Vector3(-1.5f, 1.8f, 2.5f), Vector3.one * 0.35f, null,
                Mat(Mats + "Week12/Lamp.mat", Color.white));
            var canvas = WorldCanvas("MenuCanvas", new Vector3(-1.2f, 1.3f, 1.8f), new Vector2(400, 200), 0.001f);
            canvas.transform.rotation = Quaternion.Euler(0f, -25f, 0f);
            Panel(canvas.transform, "Background", new Color(0.08f, 0.1f, 0.14f, 0.92f));
            Text(canvas.transform, "Title", "Lamp control", 32, new Vector2(0, 0.6f), new Vector2(1, 1));
            var paint = Button(canvas.transform, "ChangeColorButton", "Change Color", new Vector2(0, 0.08f), new Vector2(1, 0.55f));
            var actions = canvas.gameObject.AddComponent<MenuActions>();
            actions.targetRenderer = lamp.GetComponent<Renderer>();
            UnityEventTools.AddVoidPersistentListener(paint.onClick, actions.ChangeColor);
            UnityEventTools.AddVoidPersistentListener(paint.onClick, t2.CompleteTask);
            UnityEventTools.AddStringPersistentListener(paint.onClick, struggle.RegisterPress, "ChangeColorButton");

            // Task 3: reach the green zone (needs locomotion)
            var zone = Prim(PrimitiveType.Cylinder, "GreenZone", new Vector3(4f, 0.01f, 6f), new Vector3(2f, 0.01f, 2f), null,
                Mat(Mats + "Week12/GreenZone.mat", new Color(0.2f, 0.9f, 0.3f)));
            zone.GetComponent<Collider>().isTrigger = true;
            var tz = zone.AddComponent<TaskTriggerZone>();
            tz.task = t3;
            tz.player = cam.transform;
            tz.radius = 1f;

            SaveScene(scene, Scenes + "Week12/Lab12_Playtest.unity");
        }

        // In-scene placed NetworkObjects get their GlobalObjectIdHash from NetworkObject.OnValidate, which
        // needs the scene to be SAVED and in the build list. Re-run it once both are true, then save again.
        static void FixNetworkObjectHashes(string scenePath)
        {
            var onValidate = typeof(NetworkObject).GetMethod("OnValidate",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

            // 1) the PlayerAvatar prefab asset (spawned at runtime, registered in the prefab list)
            var avatarAsset = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "Week11/PlayerAvatar.prefab");
            var avatarNo = avatarAsset != null ? avatarAsset.GetComponent<NetworkObject>() : null;
            if (avatarNo != null)
            {
                onValidate?.Invoke(avatarNo, null);
                EditorUtility.SetDirty(avatarNo);
                AssetDatabase.SaveAssets();
                Report.Add($"Week11: PlayerAvatar prefab GlobalObjectIdHash = {avatarNo.PrefabIdHash}");
            }

            // 2) in-scene placed objects (ColorCube, SharedCrate)
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            foreach (var no in UnityEngine.Object.FindObjectsByType<NetworkObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                onValidate?.Invoke(no, null);
                EditorUtility.SetDirty(no);
                Report.Add($"Week11: {no.name} GlobalObjectIdHash = {no.PrefabIdHash}");
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        // =====================================================================================
        // XR Interaction Simulator: instantiate automatically in Editor Play mode only
        // =====================================================================================
        static void ConfigureSimulatorSettings()
        {
            var type = FindType("UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulatorSettings");
            if (type == null) { Report.Add("XRI simulator settings type not found."); return; }
            var instanceProp = type.BaseType?.GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.FlattenHierarchy)
                               ?? type.GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.FlattenHierarchy);
            var settings = instanceProp?.GetValue(null) as ScriptableObject;
            if (settings == null) { Report.Add("XRI simulator settings instance not available."); return; }
            var so = new SerializedObject(settings);
            var it = so.GetIterator();
            var simPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(XriSimulatorPrefab);
            while (it.NextVisible(true))
            {
                if (it.name == "m_AutomaticallyInstantiateSimulatorPrefab") it.boolValue = true;
                else if (it.name == "m_AutomaticallyInstantiateInEditorOnly") it.boolValue = true;
                else if (it.name == "m_UseClassic") it.boolValue = false;
                else if (it.propertyType == SerializedPropertyType.ObjectReference && it.name.Contains("SimulatorPrefab") && !it.name.Contains("Classic"))
                    it.objectReferenceValue = simPrefab;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            Report.Add("XR Interaction Simulator: auto-instantiated in Editor Play mode only (" + AssetDatabase.GetAssetPath(settings) + ").");
        }
    }
}
