# Week 7 — Tracking Fundamentals & Spatial Anchors

**Scenes:** `Assets/Scenes/Week07/Lab7_Tracking.unity`, `Assets/Scenes/Week07/Lab7_SpatialAnchors.unity`

## Session 1 — Tracking fundamentals

### Tasks 1–2 — Live pose readout (done)

* A world-space canvas in front of the start position holds **PoseReadoutText** (TMP).
* `PoseReadout.cs` (lab code) prints the XR camera's live `position` and `eulerAngles` every frame.
* Self-check: rotating changes only yaw/pitch/roll; moving changes only x/y/z. The script reads the **camera**
  transform, not the rig.

### Task 3 — 3DoF simulator (done)

* **Markers:** Marker_Near at **0.5 m**, Marker_Mid at **2 m**, Marker_Far at **4 m**, all at 1.2 m height.
* `ThreeDofSimulator.cs` is on the XR Origin. Toggle **Simulate 3Dof** in the Inspector during Play Mode.
* Extension of the lab code: if *Camera Pose Driver* is assigned, it also switches the camera's
  `TrackedPoseDriver` to **Rotation Only**. That removes real head translation as well, so you get a true 3DoF
  feel in the headset, not just a frozen rig.

**Marker table — TODO (fill in from your own test):**

| Marker | 6DoF (normal) | 3DoF simulated: what broke |
|---|---|---|
| Marker_Near (0.5 m) | | |
| Marker_Mid (2 m) | | |
| Marker_Far (4 m) | | |

**Use-case answer (2–3 sentences).** The near marker shows the limitation most clearly. Motion parallax from small
head movements is largest for close objects, so when it disappears the near cube looks "glued" to the head and you
can't lean around it. The 4 m marker barely changes even in 6DoF.

* **3DoF is fine** for seated, distant content: 360° video, a virtual cinema screen, a seated flight-sim cockpit view
  where nothing is within arm's reach.
* **3DoF is unacceptable** for anything room-scale or hand-based: walking around a training scenario, picking up
  objects, or MR content anchored to a real table. There the content must stay put while the head moves through space.

### Inside-out tracking and SLAM (own words)

The headset's own cameras look **outwards** at the room. **SLAM** (Simultaneous Localisation And Mapping) picks out
distinctive visual features (corners, edges, texture), builds a map of where they are in 3D, and every frame works
out the headset pose that best explains where those features appear in the camera images. At the same time it
keeps adding to the map. The **IMU** (gyroscope and accelerometer) fills in between camera frames at a very high rate.
Together they give 6DoF without external base stations. The cost: tracking degrades when the cameras can't see good
features (darkness, blank walls, a hand covering a camera, very fast motion).

### Task 4 — Tracking-loss detector (done)

* `TrackingLossDetector.cs` warns when the camera moves faster than `maxPlausibleSpeed = 8 m/s`.
* **`TeleportTestKey`** on the rig: **F9** teleports the rig 10 m sideways in one frame (press again to come back) and must trigger the warning; normal movement must not.
* **Extension (done):**
  * The detector also flags rotation faster than **720°/s**. **F10** spins the rig 180° in one frame to test this.
  * Why the two failures differ. Rotation is measured **directly by the IMU's gyroscope** and stays reliable even
    when the cameras are blind, so a rotational jump usually means a sensor glitch or a re-centre. Position has to be
    **computed from camera feature matching**, so positional jumps come from vision failures: occlusion, darkness,
    motion blur, or relocalising to the wrong place.

## Session 2 — Spatial anchors (MRUK)

### Tasks 1–3 (done)

* **MRUK prefab:** Scene Data Source = **Prefab** (a built-in synthetic sample room). Switch it to **Device** on the headset.
* **EffectMesh prefab:** mesh visualisation on, **colliders on**, so raycasts can hit the walls, floor and furniture.
* **SceneQuery.cs** (lab code): on `SceneLoadedEvent`, logs the wall count and puts a **FloorMarker** disc on the floor anchor.
  * Fix: we added `[DefaultExecutionOrder(100)]`. MRUK has no execution order, so the lab's `OnEnable` could run
    before `MRUK.Awake` and throw a NullReferenceException. Our smoke test caught exactly this.
* **SurfacePlacer.cs:**
  * Raycasts from the centre-eye camera against the EffectMesh colliders.
  * Trigger: **P**, **left mouse** or the **right index trigger**.
  * Places **PlacedContent** rotated with `FromToRotation(up, hit.normal)` and offset 1 cm, so it sits flush on floors and walls.

### Task 4 — Persistence (done in code)

* `AnchorPersistence.cs`:
  * Lab code: `SaveAnchorAsync` → UUID in PlayerPrefs → `LoadUnboundAnchorsAsync` → `BindTo`.
  * Our addition: a wait until the new `OVRSpatialAnchor` is actually **created** before saving it.
* `SurfacePlacer` calls `CreateAndSaveAnchor`. `AnchorStartupLoader.Start()` calls `LoadSavedAnchor()` once.
* **Extension (multi-anchor, done):**
  * `MultiAnchorPersistence.cs` keeps a **comma-separated list of UUIDs** in PlayerPrefs.
  * To use it, assign the `Anchors` object's *Multi Anchor Persistence* to **both** `SurfacePlacer.multiAnchorPersistence`
    and `AnchorStartupLoader.multiAnchorPersistence`, and clear the single-anchor field in the loader.

### Results — TODO

* **This step can't be run on Linux.** MRUK's native room library ships only for Android, Windows and macOS, so
  the synthetic room does not load in the Linux Editor. Our smoke test shows `MRUK.LoadSceneFromPrefabSharedLib`
  failing for this reason. Run the scene on a **Windows/macOS Editor** or on the **headset**.
* **Wall count:** what did `GetWallAnchors()` report for the test room, and did it match what you see? → TODO
* **Real-room checkpoint (optional):** switch to *Device*, run Space Setup, place an anchor, fully close the app,
  reopen it and confirm the anchor is in the same physical spot. → TODO

### Reflection (4–6 sentences)

**MRUK's scene model** answers *"what is in this room?"*: semantic planes and volumes (floor, walls, table) with their
sizes and positions, recognised from a room scan. **An OVRSpatialAnchor** answers *"where exactly is MY thing?"*: one
precise pose that the headset can find again later, saved under a UUID.

You genuinely need both for a good placement feature:

* Scene understanding tells you *where content may go* (snap to the floor or a wall).
* The anchor *remembers that exact spot* across sessions, which scene understanding alone doesn't do for your own content.
* An anchor alone would persist the point but wouldn't know it is on a wall.

For a reloaded anchor to reappear in the right place minutes or days later, the headset has to **relocalise**:

* It must recognise the same room from its stored map of visual features and recover the same coordinate frame.
* That needs a persistent tracking map, a room that hasn't changed too much (lighting, moved furniture), and enough distinctive features.
* Any drift or a wrong match would shift the content.
