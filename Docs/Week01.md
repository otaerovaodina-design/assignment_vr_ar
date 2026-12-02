# Week 1 — Environment Setup & First Scene

**Group:** Odina · **Project:** `XR_Lab1_Odina` · **Scene:** `Assets/Scenes/Week01/Lab1_Scene.unity`

> Items marked **TODO** need the headset, the instructor's checker script or the demo session. They cannot be
> produced on the lab PC alone, so they are left for the group to fill in.

---

## Session 1 — Environment setup

### Task 1 — Install & configure

| Step | Status / how it was done |
|---|---|
| Unity Editor | **6000.6.6f1** (Unity 6.x, newer than the required 6000.0.66f2) with Android Build Support, OpenJDK, Android SDK & NDK |
| Template / name | Universal 3D (URP), project named `XR_Lab1_Odina` |
| Build platform | Android (`File > Build Profiles > Android > Switch Platform`) |
| XR Plug-in Management | 4.7.0. **OpenXR** enabled on both the *Windows/Mac/Linux* tab and the *Android* tab (`Assets/XR/`) |
| OpenXR features | Meta Quest Support (Android), Meta XR feature, Hand Tracking Subsystem, Oculus Touch / Quest Touch Plus / Touch Pro controller profiles |
| Meta XR Core SDK | `com.meta.xr.sdk.core` **209.0.0**. This is the same package as the Asset Store "My Assets" entry, installed from Meta's package registry so the project restores itself on any PC |
| Project Setup Tool | **Fix All + Apply All** on both tabs. This is scripted in `XR Lab Tools > 1. Configure Project`, so it can be re-run at any time |

Two "Apply All" recommendations are **reverted on purpose** (see `LabProjectConfigurator.cs`):

* **URP Tile-Only Mode.** It removes the normal post-processing stack, which the Week 3 vignette extension needs.
* **Meta XR Operator.** This is an AI-agent bridge that the course doesn't need. Its OpenXR layer can't register on Linux.

**Checkpoint 1 — TODO:** put the instructor's `Week1_LabChecker.cs` into `Assets/Editor/`, then run
*XR Lab > Week 1 Checklist > Run Checks* and attach `Week1_Report_Odina_<timestamp>.txt`.

### Task 2 — Editor orientation table

| Panel / control | Answer |
|---|---|
| **Scene view** | **W** = Move, **E** = Rotate, **R** = Scale (**Q** = View/Hand tool for panning, **T** = Rect tool, **Y** = combined Transform tool). |
| **Game view** | Shows exactly what the active camera renders, i.e. what the player will see. The Scene view is the free editing viewport with gizmos, grid and selection. Use the Scene view to build and arrange; use the Game view to check what the player actually sees, especially in Play Mode. |
| **Hierarchy** | Every GameObject in the open scene(s). Indenting an object under another makes it a **child**: it gets a fold-out arrow under its parent and from then on moves, rotates and scales together with the parent. |
| **Inspector** | **Transform** is always the first component. UI objects show **Rect Transform** instead, which is a Transform subclass. Every GameObject has one and it cannot be removed. |
| **Project window** | New scripts and imported files go into the folder currently selected in the Project window, which is `Assets/` by default. `Assets/` is the project's real folder on disk: everything inside it (scripts, models, scenes, materials) is a project asset that Unity imports and tracks with a `.meta` file. |
| **Console** | Errors are **red** (stop-sign icon), warnings are **yellow** (triangle) and normal `Debug.Log` messages are white/grey. |
| **Play button** | The Editor UI gets a **tint** (Play Mode tint) and the Game view takes focus. Unity does this so you notice you are in Play Mode, because Inspector changes made during Play Mode are thrown away when you stop. |

### If you finish early — three useful packages

1. **XR Hands** (`com.unity.xr.hands`). Gives joint-by-joint hand-tracking data and gestures through OpenXR, needed for controller-free interaction.
2. **AR Foundation** (`com.unity.xr.arfoundation`). A cross-platform AR layer (planes, anchors, raycasts, meshing) for apps that must run on several AR devices.
3. **Netcode for GameObjects** (`com.unity.netcode.gameobjects`). Unity's high-level multiplayer library for synchronising objects and variables between players. We use it in Week 11.

---

## Session 2 — First scene & hands-on

### Task 1 — Scene (done)

`Lab1_Scene.unity` contains:

* No default *Main Camera*.
* **[BuildingBlock] Camera Rig** (Meta Building Block, OVRCameraRig).
* A **Cube** on a small stand and a **Sphere**, a few metres in front of the rig.
* The **Grab Interaction** Building Block installed on the Cube. The build log reports
  *"Grab Interaction block installed on Cube (1 object created)"*.

### Task 2 — Test without a headset

The **Meta XR Simulator runs only on Windows and macOS**, so it could not be used on our Linux lab PC. Its package
(81.0.1) also failed to compile against Meta Core SDK 209, so it was removed from the manifest. Workarounds:

* On Linux, every rig scene has **desktop fallback controls** (`DesktopRigFallbackControls.cs`): hold the right
  mouse button to look around, **WASD** to move, **Q/E** to go down/up.
* **TODO:** test the grab with the Meta XR Simulator on a Windows/macOS PC, or directly on the headset (Task 3).
* **TODO:** Checkpoint, second run of the Week 1 checker, then save the report.

### Task 3 — Hardware verification — TODO (headset)

1. Connect the Quest with USB-C and accept *"Always allow from this computer"*.
2. Go to `File > Build Profiles > Android`, select the headset, then **Build and Run**. Alternatively, press Play with Quest Link on Windows.
3. Check that the cube and sphere are visible and that the cube can be grabbed.
4. Save a headset screenshot (*Meta button > Share > Screenshot*) or a photo as `Docs/img/week01_headset.jpg`.

### Task 4A — Reality–Virtuality Continuum

| Experience | Position | Why? |
|---|---|---|
| Our Lab 1 scene | **Virtual (VR)** | The headset replaces the whole view with a fully computer-generated scene; no real-world imagery is shown. |
| *TODO: demo 1 shown by instructor* | | |
| *TODO: demo 2 shown by instructor* | | |

(Positions on the continuum, from left to right: Real → AR (mostly real + some virtual) → AV (mostly virtual + some real) → Virtual.)

### Task 4B — Device comparison

Values are from the manufacturers' published specs. **Check which Quest model the lab actually uses** and delete the other row.

| Device | Display type | Field of view | Tracking |
|---|---|---|---|
| Meta Quest 3 | 2 × LCD, 2064 × 2208 px per eye, pancake lenses | ≈ 110° H × 96° V | 6DoF **inside-out** (headset cameras); controllers and hands are also tracked by the headset cameras; colour passthrough |
| Meta Quest 3S | 2 × LCD, 1832 × 1920 px per eye, Fresnel lenses | ≈ 96° H × 90° V | 6DoF inside-out; tracking as on Quest 3 |
| Google Cardboard (contrast) | The phone's own screen, split in two, behind simple lenses | ≈ 90° (depends on phone/viewer) | **3DoF** rotation only, from the phone's IMU; no position tracking |

### Notes (optional deliverable)

* The Meta XR Simulator is not available on Linux, so desktop fallback controls and the headset are used instead.
* FBX export later needed a system library that this Linux install lacks (see Week 2), so the ProBuilder route was used.
