# Week 3 — Stereo, Layers, Vection & Distance Judgment

**Scenes:** `Assets/Scenes/Week03/Lab3_StereoLayers.unity`, `Assets/Scenes/Week03/Lab3_Vection.unity`
**Data file:** `XR_Lab1_Odina/Week3_Results.csv` (project root, next to `Assets/`)

## Session 1 — Stereo layers

### Why does a stereo headset render two camera views?

Our eyes are about 6–7 cm apart, so each eye sees the world from a slightly different position. The brain fuses the
two images and uses the small differences between them (**binocular disparity**) together with the eyes' convergence
to perceive depth. A headset therefore renders the scene twice, from two cameras one interpupillary distance apart,
and shows each image to only one eye. A single camera produces one flat image: both eyes get identical pictures and
you lose stereo depth, which is the strongest depth cue at arm's length. You keep only the monocular cues (size,
occlusion, perspective, motion parallax).

### Task 1 — XR Origin configuration (done)

The scene uses the **Camera Rig Building Block**. On the rig root we have:

* **XR Origin** component: **Tracking Origin Mode = Floor**, **Camera = CenterEyeAnchor**, Camera Floor Offset Object = TrackingSpace.
* **OVRManager:** Tracking Origin Type = **Floor Level**. Meta's own rig reads this setting, so both components agree.

**TODO:** screenshot of the XR Origin Inspector → `Docs/img/week03_xr_origin.png`, then *Week 3 Checklist > Part A*.

### Task 2 — Scale Reference Kit (done)

| Object | Scale | Position (world) | Size |
|---|---|---|---|
| Ref_Cube1m | (1, 1, 1) | Z = 2 (standing on the floor) | 1 m cube |
| Ref_Human1_7m | (1, 0.85, 1) | Z = 5 | 1.7 m tall capsule |
| Ref_Sphere30cm | (0.3, 0.3, 0.3) | Z = 10 | 30 cm sphere |

### Task 3 — Monocular rig: Layers & Culling Masks (done)

* User layers: **LeftEyeOnly = 6**, **RightEyeOnly = 7** (plus `Ground = 8`, used in Week 6).
* `Ref_Cube1m` is on **LeftEyeOnly**.
* OVRCameraRig **Use Per Eye Cameras = on**:
  * **RightEyeAnchor** camera: Culling Mask excludes *LeftEyeOnly*.
  * **LeftEyeAnchor** camera: Culling Mask includes it.
* **Extension (done):** `Ref_Human1_7m` is on **RightEyeOnly**, and the LeftEyeAnchor camera excludes that layer.
* `PerEyeCameraToggle`: **F6** or the right-controller **B** button switches per-eye cameras on/off, for an A/B comparison.

**Headset — TODO:** confirm the cube is seen by the left eye only (close one eye, then the other). If both eyes
still see everything, per-eye cameras are not active in that SDK/render mode: press **B** to toggle and note the
result. **Extension write-up — TODO (2–3 sentences)** on whether two single-eye objects are more or less
disorienting than one. Things to think about: *binocular rivalry*, when each eye gets a different object and the
brain alternates between them, versus one object simply missing from one eye.

## Session 2 — Vection & distance judgment

### Task 1 — Vection rig (done, no scripting)

* `VectionCylinder`: a 10 × 10 × 10 cylinder around the player with a **double-sided striped material**.
* Clips (all set to Loop, keyframing `localEulerAngles.y` from 0 to 360):
  * `Rotate_Slow`: 36 s, 10°/s
  * `Rotate_Medium`: 12 s, 30°/s
  * `Rotate_Fast`: 6 s, 60°/s
* `VectionCylinder.controller`:
  * Int parameter **Speed**.
  * Transitions conditioned on Speed so that **0 → Slow, 1 → Medium, 2 → Fast** (from every other state).
  * No exit time, so a switch is immediate.
* Test: in Play Mode, select the cylinder → Animator window → Parameters → change *Speed*.
* **Extension:** the object `Vignette_Extension (enable for Fast_Vignette)` holds a URP Volume with a Vignette
  override. It is disabled; enable it for the **Fast_Vignette** row.

### Task 2 & 3 — Comfort experiment and distance guesses — TODO (headset, real data)

Fill in `Week3_Results.csv`. **Do not guess the numbers here; they must come from the headset session.**

* Comfort scale: **1 = fine … 5 = need to stop**.
* `Actual_m` is already filled in (distance along Z from the XR Origin: 2, 5 and 10 m).
* `AbsError_m` = |Guess − Actual|.
* Add one block of rows per group member.

### Reflection (3–5 sentences) — TODO after the experiment

Points to cover, using **your own** data:

* Did comfort get worse roughly in proportion to speed, or was there a **threshold** (for example, fine at 10°/s and suddenly bad at 30°/s)?
* Vergence–accommodation conflict: in the headset the eyes always **focus** at the fixed optical distance of the
  lenses but **converge** at the virtual distance. The two disagree more for near objects, while far objects lose
  binocular disparity.
* Distance task: was the error bigger for the **far** objects (5 m, 10 m)? That is what we'd predict, because
  stereo/vergence cues weaken quickly with distance and you have to rely on familiar size (the 1.7 m "human" helps,
  the 30 cm sphere less so).
* (Optional) Fast vs Fast_Vignette: did the smaller field of view reduce vection?
