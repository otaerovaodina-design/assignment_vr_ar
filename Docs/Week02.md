# Week 2 — Transform Puzzle & Asset Pipeline

**Scene:** `Assets/Scenes/Week02/Lab2_TransformPuzzle.unity`

## Session 1 — Transform puzzle

### Task 1 — The table (done)

`Table` is an empty GameObject at world (0, 0, 0). All values below are **local** to `Table`.

| Child | Primitive | Local position | Local rotation | Local scale |
|---|---|---|---|---|
| TableTop | Cube | (0, 0.75, 0) | (0, 0, 0) | (1.2, 0.05, 0.8) |
| Leg_FL | Cylinder | (0.55, 0.375, 0.35) | (0, 0, 0) | (0.05, 0.375, 0.05) |
| Leg_FR | Cylinder | (0.55, 0.375, −0.35) | (0, 0, 0) | (0.05, 0.375, 0.05) |
| Leg_BL | Cylinder | (−0.55, 0.375, 0.35) | (0, 0, 0) | (0.05, 0.375, 0.05) |
| Leg_BR | Cylinder | (−0.55, 0.375, −0.35) | (0, 0, 0) | (0.05, 0.375, 0.05) |
| Sign | Cube | (0, 0.9, 0) | **(0, 45, 0)** | (0.3, 0.3, 0.02) |

(A Unity cylinder is 2 units tall, so a Y scale of 0.375 gives a 0.75 m leg reaching up to the table top.)

**TODO:** run *XR Lab > Week 2 Checklist > Part A* with the instructor's `Week2_LabChecker.cs` and attach the report.
If the checker expects different numbers from the lab diagram, change them in the Inspector or in `LabSceneBuilder.Week02()`.

### Task 2 — Hierarchy experiments

**1. Moving `Table` by +2 on X.** The whole table (top, legs and sign) moved 2 m along X as one piece. None of the
children's own Transform values changed, because they are stored relative to `Table`. Only `Table`'s Position X
changed. Ctrl+Z put it back.

**2. Reparenting.** These values were recorded when the scene was built. The script does exactly what a Hierarchy drag does: `SetParent(newParent, worldPositionStays: true)`.

| | Parent | Cube local position | Cube world position |
|---|---|---|---|
| Before | Parent_A at (−3, 0, 1) | **(0.5, 0, 0)** | (−2.5, 0, 1) |
| After drag onto Parent_B | Parent_B at (−1, 0, 2) | **(−1.5, 0, −1)** | (−2.5, 0, 1) (unchanged) |

The cube **stayed put** visually; only the numbers in the Inspector changed.

**3. What does "local" mean?** A local position is an offset **from the parent's origin**, expressed in the parent's
own axes. When we reparent, Unity keeps the object where it is in the world and recalculates the offset from the
new parent: −2.5 − (−1) = −1.5 on X and 1 − 2 = −1 on Z. That is why the numbers change but the cube doesn't move.

**If you finish early — scaling the parent ×2.** TableTop's and the legs' own local numbers did **not** change, but
the whole table became twice as big. A child's world size is its local scale multiplied by every parent's scale,
and its local position is scaled the same way, so scaling `Table` scales every child without touching them.

---

## Session 2 — Asset pipeline (ProBuilder fallback)

There is no 3ds Max on the Linux lab PC, so we used the sheet's **ProBuilder fallback**.

| Step | What was done |
|---|---|
| Model | **Crate** (0.3 m box, edges bevelled 1.5 cm, pivot at the bottom) and **Stool** (cylinder seat + 3 cylinder legs) built with **ProBuilder** from primitives. The editable ProBuilder originals are in `Assets/Models/ProBuilderSource/`. |
| Export / import | Mesh exported to a model file in **`Assets/Models/`** (`Crate.obj`, `Stool.obj`). FBX export through Unity's FBX Exporter wasn't possible on this machine: its Autodesk native library needs `libxml2.so.2`, which this Linux system doesn't have. OBJ goes through the same Model importer. |
| Scale | Model tab **Scale Factor = 1**, Convert Units on. Imported size: Crate **0.30 × 0.30 × 0.30 m**, Stool **0.36 × 0.48 × 0.36 m**, so 1 Unity unit = 1 m. |
| Prefab | `Assets/Prefabs/Crate.prefab`, `Assets/Prefabs/Stool.prefab` |
| Placement | Crate on the table top at (0.35, 0.775, 0.1), which is the "roughly (0, 0.8, 0)" asked for. Stool next to the table (extension: second prop through the same pipeline). |

**TODO:** run *XR Lab > Week 2 Checklist > Part B* and attach the report. Note: if the checker looks specifically for
an `.fbx` in `Assets/Models`, show the instructor this section. The ProBuilder route is the sheet's own fallback.

### Task 3 — Break it, then fix it

* Set the Crate model's **Scale Factor to 0.01**. The crate becomes about 3 mm across and practically disappears on the table.
  **TODO:** screenshot → `Docs/img/week02_wrong_scale.png`.
* **One-sentence answer:** if an imported prop looks comically huge or tiny, look at the model's **Scale Factor /
  Convert Units** in the import settings (and the modelling tool's unit setup), not at the Transform. Errors of
  exactly ×100 or ×0.01 almost always mean a centimetre-versus-metre unit mismatch.
* Set it back to 1 and Apply. The crate is 0.3 m again.

**TODO:** screenshot of the finished scene (table + prop) from the Scene view → `Docs/img/week02_scene.png`.
