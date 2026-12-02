# Week 6 — Third-Person Controller & VR Locomotion

**Scenes:** `Assets/Scenes/Week06/Lab6_ThirdPerson.unity` (desktop), `Assets/Scenes/Week06/Lab6_VRLocomotion.unity`
**Data file:** `XR_Lab1_Odina/Week6_Results.csv`

## Session 1 — Third-person controller (desktop, no headset)

### Task 1 — Scene (done)

* A 40 m **Ground** plane, two ramps, three steps of increasing height and three low walls, all on the **Ground** layer (layer 8).
* **Player:** a capsule with a Rigidbody, **mass 5**, rotation frozen on X/Y/Z.
* **Crates:** `Crate_Light` (1 kg), `Crate_Medium` (5 kg) and `Crate_Heavy` (20 kg), each with a Rigidbody.

### Task 2 & 3 — Controller and camera (done)

* `ThirdPersonController`:
  * Input is read in `Update()`; motion is applied in `FixedUpdate()`.
  * `jumpRequested` hands the jump from `Update()` to `FixedUpdate()`.
  * Ground check: `Physics.CheckSphere` against the Ground mask.
  * Movement is camera-relative (`cameraTransform.forward/right`, flattened).
* `OrbitCamera` is on Main Camera and follows in `LateUpdate()`.
* Controls: **mouse** orbits, **WASD** moves, **Space** jumps, **Left Shift** dashes (extension).

### Why input in Update() but physics in FixedUpdate()?

`Update()` runs once per rendered frame, and that is where a key press is reliably detected (`GetKeyDown` is true
for exactly one frame). `FixedUpdate()` runs at the fixed physics rate (50 Hz by default), independently of the frame
rate. Changing a Rigidbody there keeps the physics stable and frame-rate independent. If you applied forces in
`Update()`, the result would depend on fps. If you read `GetKeyDown` in `FixedUpdate()`, you would miss presses on
frames where no physics step ran. Hence the `jumpRequested` hand-off.

### Task 4 — Physics tuning — TODO (run it, then record)

**Linear Damping.** The scene ships with **1.0**. Two notes for the write-up:

* **What damping does.** Linear Damping reduces a Rigidbody's velocity a little every physics step, roughly
  `v ← v · (1 − damping · Δt)`. A higher value means the object loses speed faster after forces stop pushing it.
* **Important for this controller.** The lab's controller **overwrites** the horizontal velocity every
  `FixedUpdate()`: `rb.linearVelocity = (moveDir·speed, vy, …)`. When you release the keys, `moveDir` is zero, so the
  horizontal velocity is set to 0 in the very next physics step. The capsule should therefore **not slide**, whatever
  the damping value. Damping only affects motion the script doesn't override, for example being knocked by a crate
  or the vertical fall.
* **TODO:** check this in Play Mode and record what you saw. If it does slide, record the damping value that stops it within about 0.5 s.

**Crate-push table.** Fill it in from what actually happens in Play Mode.

| Object | Mass (kg) | What happened when Player pushed it |
|---|---|---|
| Crate_Light | 1 | |
| Crate_Medium | 5 | |
| Crate_Heavy | 20 | |

A hint for interpreting the results: because the controller re-sets the player's velocity every physics step, the
player behaves like an object with almost unlimited pushing force. So even the 20 kg crate may slowly get pushed. Write down what you observe.

### Extension — Dash (done)

* **Left Shift** multiplies the move speed ×3 for **0.2 s**, with a **2 s** cooldown.
* Both are timed with `Time.time` (seconds), not frames. A frame-counted dash would last a different real
  duration on a faster or slower PC (the Week 4 `deltaTime` lesson again).

## Session 2 — VR locomotion & comfort

### Tasks 1–4 (done)

* **Rig:** XR Interaction Toolkit Starter Assets **XR Origin (XR Rig)**. Its Locomotion system contains the
  **Teleportation Provider**, **Continuous Move Provider** and **Continuous Turn Provider**.
* **Movement settings:** smooth motion and smooth turn are switched **on** in `ControllerInputActionManager`
  (`m_SmoothMotionEnabled` / `m_SmoothTurnEnabled`). This gives both teleport and continuous movement side by side.
* **Ground:** has a **Teleportation Area**.
* **Comfort vignette:**
  * `ComfortVignetteCanvas` is a **Screen Space – Camera** canvas (render camera = XR camera) with a **CanvasGroup** and four dark, semi-transparent edge bars.
  * `ComfortVignette.cs` (lab code) measures the origin's speed. It fades in above `speedThreshold = 0.05 m/s` and fades out when you stop.
  * **Extension (done):** with `proportional = true`, the alpha is `Mathf.InverseLerp(0.3, 2.5, speed)`, so the vignette gets stronger the faster you move.
* **TestCrate:** 25 cm cube, Rigidbody **mass 2**, **XR Grab Interactable** (throwable).

### Why continuous movement is riskier than teleport (concept)

With continuous movement, the eyes see sustained self-motion while the **vestibular system** (inner ear) feels none.
That **visual–vestibular mismatch** is the main cause of VR sickness, and peripheral vision is especially sensitive
to optic flow. A vignette narrows the field of view during movement, cutting the peripheral motion signal.

Teleport moves you in **one frame**. There is no continuous optic flow for the brain to interpret as
self-motion, so there is nothing for the inner ear to disagree with. The vignette's brief flash on teleport is a
single-frame speed spike, not sustained motion, so it carries no comparable risk.

### Task 5 — Comfort comparison — TODO (headset)

Record each condition **immediately** after testing it in `Week6_Results.csv`:

* teleport only
* continuous with vignette ON
* continuous with vignette OFF (disable the `ComfortVignette` component)
* optional: continuous with the proportional vignette

### Reflection (4–6 sentences) — TODO (use your ratings)

* Which condition was most comfortable, and does it match the vection/mismatch prediction above?
* Did the vignette noticeably help?
* Did you notice the flash on teleport? (The explanation is above.)
* Would you offer a choice of locomotion? A common argument for "yes, with comfortable defaults": comfort tolerance
  varies a lot between people (Week 3 showed this), so teleport plus an optional continuous mode with a vignette serves the most players.
