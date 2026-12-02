# Week 10 — Passthrough, Occlusion & Environmental Tags

**Scenes:** `Assets/Scenes/Week10/Lab10_PassthroughOcclusion.unity`, `Assets/Scenes/Week10/Lab10_EnvironmentalTags.unity`
**Shader:** `Assets/Scripts/Week10/DepthOnlyOccluder.shader` (lab code, `XRLab/DepthOnlyOccluder`, Queue Geometry-500, ColorMask 0, ZWrite On) · **Material:** `Assets/Materials/Week10/DepthOnlyOccluderMat.mat`

## Session 1 — Passthrough & depth-only occlusion

### Task 1 — Passthrough setup (done)

All three required pieces are in place:

1. **Feature enabled.**
   * The rig is the Camera Rig Building Block (OVRCameraRig).
   * *Quest Features > Passthrough Support* = **Supported** (OVRProjectConfig).
   * `OVRManager.isInsightPassthroughEnabled` = **on**.
2. **Passthrough layer.** An **OVR Passthrough Layer** component sits on a separate empty GameObject `PassthroughLayer`, not on the rig.
3. **Transparent background.**
   * Every eye camera uses Background Type **Solid Color (0, 0, 0, 0)**.
   * The scene skybox is removed. It would otherwise draw over the passthrough feed.

### Task 2 — Headset checkpoint — prediction (fill in the real result later)

**Prediction:** the passthrough layer is composited **underneath** the app's eye buffers. Wherever our cameras
clear to fully transparent black, the real room shows through, and anything we render (the orange
`PassthroughTestCube`) is drawn on top of it. So we expect to see our real room with the cube floating about 1 m in
front of us. It will also be drawn on top of any real object that is physically closer than the cube, because nothing yet tells the
renderer about the real geometry. Task 3 fixes this.

**Actual result on the headset — TODO.**

### Task 3 — Depth-only occluder (done)

* **Editor test, with no headset needed:** `OcclusionTest_StandInWalls` contains two stand-in walls in front of parts of a test cube.
  * `StandInWall_Opaque` uses a normal material and hides the cube as usual.
  * `StandInWall_DepthOnly` uses `DepthOnlyOccluderMat`. The wall itself is **invisible**, yet the part of the cube behind it is **still hidden**.
* **MRUK route:** `OccluderMaterialSwapper` waits for `SceneLoadedEvent` plus one frame, then swaps the **first wall's**
  EffectMesh renderer to the occluder material. This is the "temporarily swap that renderer's material" option.
* **TODO:** a screenshot of the stand-in test from the Game view → `Docs/img/week10_occluder.png`. In the headset,
  check that a cube placed behind a real wall disappears.
* Note: on Linux the MRUK room doesn't load (no native library), so the MRUK route has to be tested on Windows/macOS or the headset. The stand-in walls work everywhere.

### Reflection (4–6 sentences)

**Why ColorMask 0 matters.**

* `ColorMask 0` makes the occluder write **depth only and no colour**, and its early render queue makes it fill the
  depth buffer before the normal virtual objects draw.
* In passthrough the background is transparent, so a pixel's colour decides what you see. An ordinary opaque
  occluder would paint its own grey/black surface over the camera feed: you would see a fake wall **instead of** the
  real wall, hiding the real room.
* With colour writes off, those pixels stay transparent, so the **real** wall from passthrough stays visible, while
  its depth still makes virtual objects behind it fail the depth test.

**Lighting estimation.** Passthrough already shows real-world lighting on **real** objects for free, because it is
camera footage. What it doesn't do is light our **virtual** objects consistently with the room. Lighting estimation
would have to work out:

* the direction, colour and intensity of the real light sources;
* the ambient light and colour temperature;
* ideally the reflections and the shadows virtual objects should cast onto real surfaces (and receive from them).

Without this, a virtual object lit by Unity's default light looks pasted on.

**Extension — Depth API (research notes):**

* **Hardware.** Meta's Depth API needs a **Quest 3 or Quest 3S**, which provide a real-time environment depth map. It is not available on Quest 2 / Pro.
* **Cost.** Every frame the depth texture must be produced and then sampled by every occluded shader. *Soft*
  occlusion, which blends edges, costs extra GPU time compared to *hard* occlusion.
* **Trade-off.** It handles **dynamic** things for free (people, hands, moved chairs). Our manual depth-only mesh is
  almost free at runtime but only covers the **static** scanned surfaces, with the scan's coarse shape.
* **When to use which.** Manual occluders suit a performance-critical app in a static room. The Depth API suits
  content that must hide correctly behind people or moving objects.

## Session 2 — Environmental info tags

### Tasks 1–3 (done)

* **InfoTag prefab:** a world-space canvas 250 × 110 at scale 0.001 (**25 cm wide**) with a background panel and a TMP_Text.
* **`EnvironmentalTagger.cs`** (lab code), using the same queries as Week 7 (`GetFloorAnchor`, `GetWallAnchors`):
  * a "resource footprint" tag on the **floor**;
  * a "heat loss" tag on **every wall**.
* **Task 3 billboard:** after spawning, `LookAt(main camera)` then `Rotate(0, 180, 0)`, so every tag's text faces the start position.
* **Extension (done):** furniture **volume anchors**, found through the room's anchors with `VolumeBounds`, get a third
  tag type with a placeholder "standby power" message, placed on top of the volume.
* `[DefaultExecutionOrder(100)]` was added for the same MRUK-order reason as in Week 7.

### Results — TODO (Windows/macOS Editor or headset; MRUK doesn't load on Linux)

* How many floor/wall/furniture tags spawned in the test room?
* Optional real-room checkpoint: is the count sensible for your room, and do the tags layer correctly over passthrough?

### Reflection (4–6 sentences)

**Why this differs from point-and-click placement.** Week 7's floor marker went wherever the user pointed. The
tagger decides **what** content belongs **where** by itself, from the room's **semantics**: walls get heat-loss info,
the floor gets footprint info, furniture gets power info. One scene load places several context-appropriate tags with
no user input. That is the core AR pattern: content driven by understanding of the environment, not by coordinates.

**How close to a "Sustainability Overlay".** It is a working skeleton: semantic placement, readable world-space
labels facing the user, and passthrough-ready. The single biggest missing piece is **real data**. The strings are
hardcoded placeholders. A real version needs a live data source (smart-meter or IoT sensor readings, building energy
data, or values computed from measured wall area and insulation) linked to each specific real surface or appliance.
