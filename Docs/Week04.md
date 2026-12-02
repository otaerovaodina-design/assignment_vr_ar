# Week 4 — First Scripts: Lifecycle & Grab Events

**Scenes:** `Assets/Scenes/Week04/Lab4_Lifecycle.unity`, `Assets/Scenes/Week04/Lab4_Grab.unity`
**Scripts:** `Assets/Scripts/Week04/Spin.cs`, `Bobber.cs`, `Pulser.cs`, `GrabFeedback.cs`

## Session 1 — MonoBehaviour lifecycle

* **Task 1:** `Spin.cs` (the lab's code). It logs once in `Start()` and rotates in `Update()` using `degreesPerSecond * Time.deltaTime`.
  The `Degrees Per Second` slider and `Is Spinning` both work live in Play Mode.
* **Task 2:** `Bobber.cs` is on the **same cube**. Two independent components run together without knowing about each other.
* **Extension:** `Pulser.cs` animates `localScale` with `Mathf.Sin(Time.time * speed)`.
  * Speeds are tuned to a 2:1 ratio with the bob (bob 2 rad/s, pulse 4 rad/s), so the combined motion repeats regularly and looks deliberate rather than chaotic.
  * The cube spins at 45°/s.

### Task 3 — Find the bug (answer)

`Update()` runs **once per rendered frame**, and the frame rate differs between machines; on one machine it can
also drop from moment to moment (for example 144 fps on a gaming PC, 72 fps on a Quest, 30 fps when the scene gets
heavy). Without `Time.deltaTime`, the cube turns a fixed number of degrees **per frame**, so its real speed is
`degreesPerSecond × fps`: twice as fast on a machine rendering twice as many frames, and jerky when the frame rate
fluctuates. Multiplying by `Time.deltaTime` (the seconds since the last frame) turns that into degrees **per second**, the same on every machine.

**TODO:** a 10–15 s screen recording/GIF of the cube spinning and bobbing → `Docs/img/week04_spin_bob.gif`.

## Session 2 — Grab events

* `GrabCube` has a **Rigidbody**, a **Box Collider** and an **XR Grab Interactable**.
* Its **Select Entered** event is wired to `GrabFeedback.OnGrabbed()` and **Select Exited** to `GrabFeedback.OnReleased()` (persistent listeners, visible in the Inspector).
* `GrabFeedback` turns the cube green while it is held, restores the original colour on release and logs an increasing grab count.
* In the Editor, use the **XR Interaction Simulator**. It is added to Play Mode automatically. Grab with the simulated controller's grip.

### Task 3 — Break the undo (answer)

With *Select Exited* unwired, the cube **stays green after it is released**, because nothing ever sets the colour
back. If `OnReleased()` were still wired, it would have run at the moment of release and restored the cube's
original material colour (the grab counter is unaffected either way).

### Task 4 — Headset — TODO

Build and Run to the Quest, grab with a controller or hand, and confirm the colour change and the increasing count.
In the headset the count is visible in Logcat (Meta Quest Developer Hub).

**TODO:** a GIF of grab and release with the Console visible → `Docs/img/week04_grab.gif`.
