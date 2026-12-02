# Week 5 — Interaction Modalities & Spatial Menu

**Scenes:** `Assets/Scenes/Week05/Lab5_InteractionModalities.unity`, `Assets/Scenes/Week05/Lab5_SpatialMenu.unity`
**Data file:** `XR_Lab1_Odina/Week5_Results.csv`

## Session 1 — Direct vs. Ray

### Task 1 — Two zones (done)

* The rig is the XR Interaction Toolkit Starter Assets **XR Origin (XR Rig)**. Each hand has a **Near-Far Interactor**
  (the direct grab/poke part) and a ray, so both modalities are available. The XR Interaction Simulator drives it in the Editor.
* **NearTarget:** 15 cm cube at **0.45 m** in front of the origin (chest height).
* **FarTarget:** 35 cm cube at **3 m**.
* Each target has an **XR Simple Interactable**.

### Task 2 — One script, four events (done)

`InteractionFeedback.cs` is on both targets, with **8 persistent wirings** (4 per object):

| Event | Method | Visual |
|---|---|---|
| Hover Entered | `OnHoverStart()` | yellow |
| Hover Exited | `OnHoverEnd()` | back to the original colour |
| Select Entered | `OnSelected(...)` | cyan |
| Select Exited | `OnDeselected()` | back to the original colour |

**Extension (done):** an overload `OnSelected(SelectEnterEventArgs args)` logs which interactor did the selecting,
e.g. `FarTarget was selected by interactor: <interactor GameObject name> (NearFarInteractor)`, where the type name shows the class of the interactor. So the Console shows whether
a selection came from the direct or the ray part of the rig.

### Task 3 — Honest comparison — TODO (headset)

Write what **actually** happened. The "expected" column is only the prediction to compare against.

| Target | Interactor | Expected | What actually happened |
|---|---|---|---|
| NearTarget | Direct | Easy, natural | |
| NearTarget | Ray | Works, but awkward to aim at something already in reach | |
| FarTarget | Direct | Impossible: the hand can't get 3 m away | |
| FarTarget | Ray | Works; hover feedback shows what will be selected | |

**Recommendation (2–3 sentences) — TODO, based on your own experience.** Prompts:

* Ray is for things **out of reach** or many small targets (menus, picking a distant object, a teleport target).
* Direct is for things you would **physically handle** (picking up a tool, pressing a big button, throwing).
* Give one example app feature for each.

## Session 2 — Spatial menu

### Task 1 & 2 — Menu (done)

* **SpatialMenuCanvas:** World Space, 400 × 300, scale 0.001, so it is **40 cm × 30 cm**, 1.5 m in front of the start position at 1.4 m height.
* It has a **Tracked Device Graphic Raycaster**. The EventSystem uses an **XR UI Input Module**.
* Buttons are wired through `MenuActions` in each **On Click ()** list:

| Button | Method |
|---|---|
| ChangeColorButton | `ChangeColor` |
| SpawnObjectButton | `SpawnObject` |
| ResetSceneButton | `ResetScene` |

### Task 3 — Three attachment modes (done)

The same canvas switches between modes **without manual re-parenting**, using `MenuAttachmentSwitcher`:

| Key | Mode | How it works |
|---|---|---|
| **F1** | World-locked | The canvas stays at its scene position. |
| **F2** | Hand-locked | It becomes a child of the rig's **Left Controller**, offset 12 cm up/forward and tilted 30°. |
| **F3** | Head-locked | `HeadLockedMenu.cs` (the lab code) follows the camera. |
| **F4** | Summoned (extension) | World-locked, but **F5** or the left controller's **Menu** button moves it in front of the player. |

(F-keys are used because the XR Interaction Simulator already uses letters and digits.)

**TODO (headset):** about 30 s per mode, then record comfort and findability in `Week5_Results.csv`.
Use **1 = very good … 5 = very bad** for both.

### Reflection (3–5 sentences) — TODO after testing

Address these:

* Which mode did the group actually prefer?
* Did head-locked feel "busy" because it never leaves the view? Lecture prediction: head-locked UI can feel
  oppressive and cause discomfort, because the content doesn't behave like a real object when the head moves.
* Which mode would you ship for the final project's main menu? The summoned/hybrid mode is a common
  compromise: world-stable while in use, but always reachable.
