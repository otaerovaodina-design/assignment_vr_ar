# Week 11 — Networking Foundations & Shared Avatars (Netcode for GameObjects)

**Scene:** `Assets/Scenes/Week11/Lab11_Networking.unity` · **Packages:** Netcode for GameObjects 2.13.3, Unity Transport
**Desktop build:** *XR Lab Tools > Build Week 11 Desktop (Windows / Linux)* → `XR_Lab1_Odina/Builds/Week11_*`
(this builds **only** this scene, with XR switched off for the desktop instances, and restores the XR settings afterwards)

## Session 1 — Networking foundations

### Tasks 1–4 (done)

* **NetworkManager** with **Unity Transport** on **127.0.0.1 : 7777** (local loopback: no internet, no account).
* **`NetworkLauncherUI`** (lab code): *Start Host* / *Start Client* buttons and a "Connected as: HOST/CLIENT" label.
* **`ColorCube`**, placed in the scene with a **NetworkObject** and **`NetworkColorSync`**:
  * a `NetworkVariable<Color>` that only the **server** writes;
  * *Randomize Color* calls `RandomizeColorServerRpc()` with `RequireOwnership = false`;
  * every instance applies the colour in `OnValueChanged`.
* **Extension (done):** a second `NetworkVariable<float>` for **scale**, plus a *Randomize Scale* button and `RandomizeScaleServerRpc()`. The same server-authoritative pattern applies to a different property.

### How to run the two-instance test

1. Run *XR Lab Tools > Build Week 11 Desktop* for your OS.
2. Start `Lab11` (`.exe` / `.x86_64`) **twice** from the same folder.
3. In window 1 click **Start Host**; in window 2 click **Start Client**.
4. Click **Randomize Color** in either window, several times from the **client**, and watch the host window.

(Alternative: Multiplayer Play Mode / ParrelSync in the Editor.)

### Test evidence (automated, Linux build)

On the lab PC the Linux build was started twice **headless**, using the helper flags in `NetworkAutoStart.cs`
(they do nothing unless passed on the command line):

```
./Lab11.x86_64 -batchmode -nographics -autohost -autoquit 14
./Lab11.x86_64 -batchmode -nographics -autoclient -autorandomize -autoquit 8
```

Log excerpts from that run:

```
HOST   AvatarSpawner: spawned PlayerAvatar for client 0.
HOST   [AutoStart] StartHost -> True
HOST   AvatarSpawner: spawned PlayerAvatar for client 1.
HOST   [AutoStart] client connected: 1 (IsServer=True)
CLIENT [AutoStart] StartClient -> True
CLIENT [AutoStart] RandomizeColorServerRpc sent from client
CLIENT [AutoStart] cube colour is now RGBA(0.543, 0.509, 0.240, 1.000)
HOST   [AutoStart] cube colour is now RGBA(0.543, 0.509, 0.240, 1.000)
CLIENT [AutoStart] avatars in scene: 2
```

The client's request changed the colour **on the server**, and both instances ended up with the same value.
**TODO:** also do the normal two-window test by hand and add a screenshot of both windows → `Docs/img/week11_two_instances.png`.

### What "server-authoritative" means here

The client never sets the colour itself. It **asks** with a ServerRpc, the server picks the value and writes the
NetworkVariable, and NGO sends that one value to everyone, the requesting client included. If two players click at
the same moment, the server processes the requests in order and the last write wins **for everybody**. The copies of
the game can never permanently disagree.

### Reflection (4–6 sentences)

* **TODO (your observation):** did you notice any delay on the client between clicking and the colour change?
* **Where a delay on localhost comes from.** Even with no real network, the change makes a round trip:
  1. The client sends the RPC on its next **network tick** (30 Hz here, so up to about 33 ms of waiting).
  2. The server handles it in its next update and changes the variable.
  3. The server sends the new value on **its** next tick.
  4. The client applies it and the change appears on the next **rendered frame**.
  Transport batching and frame timing on both processes add a few more milliseconds.
* **Across the planet.** Every one of those trips adds real network latency: about 150–300 ms round trip, plus
  **jitter** (uneven delay) and **packet loss** (resends). The client would visibly wait after every click.
* **Why use client-side prediction.** Games often let the client **predict** and show the result immediately, then
  correct it if the server's authoritative answer differs. Responsiveness is kept while the server stays the final
  judge. The cost is occasional visible corrections ("rubber-banding").

## Session 2 — Shared avatars & a shared object

### Tasks 1–3 (done)

* **`PlayerAvatar` prefab** (`Assets/Prefabs/Week11/`):
  * a capsule with a **NetworkObject** and a **NetworkTransform** (Authority Mode **Owner**);
  * **`PlayerAvatarDriver`** (lab code): only `if (IsOwner)` copies `Camera.main`'s pose onto the avatar, and NetworkTransform broadcasts it;
  * a kinematic Rigidbody, so it can push things.
* **Registration and spawning:**
  * The avatar prefab is registered in `Week11NetworkPrefabs.asset`, the only prefab list on the NetworkManager.
  * **`AvatarSpawner`** on the NetworkManager calls `NetworkObject.InstantiateAndSpawn(prefab, NetworkManager, clientId)` from `OnClientConnectedCallback` (and for the host itself).
* **Desktop "view":** `DesktopCameraMover` on the Main Camera. **WASD** moves, **Q/E** go down/up, hold the **right mouse** button to look. Only the focused window reacts.
* **`SharedCrate`:**
  * Rigidbody + NetworkObject + **NetworkRigidbody** (so physics runs on the server only) + **`PushableCrateNetwork`** (lab code);
  * an avatar touching it sends `RequestPushServerRpc(dir)` with **`RequireOwnership = false`**;
  * the server applies the force, and everyone sees the server's result.

**Why IsOwner.** Every instance has a copy of every avatar. If every copy tried to drive the avatar from its own
camera, the instances would fight over it. `IsOwner` makes exactly one instance (the player it represents) write the
pose. NetworkTransform then replicates it through the server to everyone else.

**Extension (done) — player names.**

* `AvatarNameTag` keeps a `NetworkVariable<FixedString64Bytes>`.
* The owning client sets it **once** on spawn via `SetNameServerRpc` ("Player 0", "Player 1").
* A world-space TMP label above each avatar billboards toward the local camera.

### Results — TODO (by hand)

* With two windows, each shows **two avatars**: its own, plus the other one, which moves only when the other window's camera moves. The automated run above already reported `avatars in scene: 2` on the client.
* Push the crate from each window, then from both at once. Do both windows always agree on its final position?
* Optional headset checkpoint (Task 4): did you get to it? → TODO

### Reflection (4–6 sentences)

**From loopback to real shared-room AR, we would need to add:**

1. **A real network path.** A LAN IP or a relay/lobby service instead of 127.0.0.1, so two headsets can connect.
2. **A common coordinate frame.** Each headset tracks itself in its own coordinate system. One user creates a
   spatial anchor at a real point, **shares** it through Meta's anchor-sharing service (Shared Spatial Anchors /
   group sharing), and the other headset downloads it and **relocalises** against the same physical spot.
3. **Anchor-relative syncing.** All networked poses (avatars, crate) must be sent **relative to that shared anchor**
   instead of each app's world origin, so "1 m left of the table" means the same real place on both headsets.
4. **Permissions and scene data.** Headset permissions, plus scene/anchor support, enabled on both devices.

**One networking challenge that grows at metaverse scale:** **state replication and interest management.**

* With 2 players, every update goes to the other player.
* With 200 players worldwide in one persistent space, sending every avatar's pose to everyone grows roughly as
  O(N²) in bandwidth. Players also sit at very different latencies.
* You need relevance filtering (only send what each player can perceive), update-rate scaling with distance,
  sharding across many servers, and conflict resolution for shared objects between far-apart players.
