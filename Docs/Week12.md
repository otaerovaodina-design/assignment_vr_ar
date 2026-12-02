# Week 12 — Preparing & Running a Playtest

**Scene:** `Assets/Scenes/Week12/Lab12_Playtest.unity` · **Scripts:** `Assets/Scripts/Week12/`
**Forms:** [`Week12_SUS_and_Comfort_Form.md`](Week12_SUS_and_Comfort_Form.md) · **Scoring sheet:** `XR_Lab1_Odina/Week12_SUS_Scoring.csv`

> The sheet says to run this on the team's **own** project. `Lab12_Playtest` is a small stand-in scene with three
> tasks, so the whole pipeline (logging, tasks, struggle detection) can be shown and practised. To use it in your own
> project, copy the `GameManager` object, or just `InteractionLogger` + `PlaytestTask`, and wire your own interactions.

## Session 1 — Preparing to evaluate

### Task 1 — Things that feel obvious to us (suspicions to check)

Draft for the stand-in scene; replace it with your own project's list.

1. The lamp's colour is changed from the **panel's "Change Color" button**, not by touching the lamp itself.
2. The crate has to be **grabbed with the grip button**; pointing the trigger at it does nothing.
3. The green zone is **about 7 m away, ahead and to the right**. You have to notice it and then travel there (teleport or thumbstick); a first-time user may not know how to move.

### Task 2 — Instrumentation (done)

* **`InteractionLogger`** (lab code) is on `GameManager`. It writes `Timestamp,ElapsedSec,EventType,Detail` rows to
  `Application.persistentDataPath/PlaytestLog_<yyyyMMdd_HHmmss>.csv` and prints *"Playtest log file: …"* on Play.
* **Task chain, `PlaytestTask`:** `PickUpCrate` → `PaintTheLamp` → `ReachGreenZone`.
  * The first starts on scene load. Completing one logs `TaskComplete` and starts the next.
  * Completion triggers:
    * crate *Select Entered*;
    * the *Change Color* button's On Click;
    * `TaskTriggerZone` (player within 1 m of the zone centre).
* **Verified on the lab PC:** a Play-mode run created
  `~/.config/unity3d/Odina/XR_Lab1_Odina/PlaytestLog_20261202_143945.csv`, containing:
  ```
  Timestamp,ElapsedSec,EventType,Detail
  14:39:45,0.0,TaskStart,PickUpCrate
  ```
* **Log location per platform:**
  * Windows: `%USERPROFILE%\AppData\LocalLow\Odina\XR_Lab1_Odina\`
  * Linux: `~/.config/unity3d/Odina/XR_Lab1_Odina/`
  * Quest: `/sdcard/Android/data/com.Odina.XR_Lab1_Odina/files/`. Copy it off with
    `adb pull /sdcard/Android/data/com.Odina.XR_Lab1_Odina/files/ .`
* **Extension (done) — `StruggleDetector`** logs `Struggle` rows automatically:
  * **idle**: the player stays within 0.5 m for more than 10 s without making progress;
  * **repeated press**: the same control used 3 times within 2 s. The *Change Color* button reports to `RegisterPress("ChangeColorButton")`.

### Task 3 — Task list (stand-in scene; replace it with your own project's tasks)

| # | Task (goal, not steps) | Success criteria | Time (s) |
|---|---|---|---|
| 1 | Launch the app and get into the first interactive scene. | Reaches the scene without asking what to click. | |
| 2 | Pick up the wooden crate on the table. | The crate is held in the hand (log: `TaskComplete,PickUpCrate`). | |
| 3 | Change the colour of the hanging lamp. | The lamp changes colour (log: `TaskComplete,PaintTheLamp`). | |
| 4 | Find the green area on the floor and stand in it. | Player within 1 m of its centre (log: `TaskComplete,ReachGreenZone`). | |

### Task 4 — Instruments (done)

The standard, unmodified SUS wording plus the 3-item comfort check are in
[`Week12_SUS_and_Comfort_Form.md`](Week12_SUS_and_Comfort_Form.md). Print one copy per tester.
`Week12_SUS_Scoring.csv` computes nothing by itself; it is a column layout, and the scoring rule is in the form.

**What SUS measures and what it doesn't.** SUS measures **perceived usability**: a single 0–100 number for how easy
and pleasant the system felt overall, comparable across studies because the wording never changes. It does **not**
tell you *what* is wrong or *where*, and it doesn't measure task success, performance or sickness. That's what the
log and the think-aloud notes are for. The 3-item comfort check is quick triage. It is **not** a substitute for the
validated SSQ (16 symptoms, before and after exposure, with weighted sub-scores). The SSQ is the right tool for longer VR sessions.

### Task 5 — Practice round — TODO (with another student)

Notes: where they hesitated, controls they tried that don't exist, anything they found surprisingly fast.

### Reflection (4–6 sentences) — TODO after the practice round

Prompts:

* Did the practice round confirm any of the Task 1 suspicions?
* SUS gives one comparable number; think-aloud gives specific "why" observations. The specific observations are
  what usually change the next build. A real project wants both: the number to track progress between iterations and
  compare against benchmarks (68 is roughly the average), and the observations to know what to fix.

## Session 2 — Running the playtest — TODO (all real data)

**Nothing in this section may be invented. It comes from the session with a tester from another team.**

* **Ground rules to read out:** *"Please think out loud as you go. Tell me what you're trying to do and why, even if it
  seems obvious. I won't be able to help or answer questions until we're done."*
* **SUS score:**
  * odd items: response − 1;
  * even items: 5 − response;
  * sum (0–40) × 2.5 gives the score from 0 to 100.
  * Write the raw responses and the score in `Week12_SUS_Scoring.csv`.
* **Comfort check:** the three 1–5 ratings.
* **Log excerpt:**
  * time per task (`TaskStart` → `TaskComplete` for the same task) and the number of `Struggle` rows;
  * compare against your hand-written notes and write down any discrepancy.

### Findings & action plan

| # | Issue | Quadrant (Quick Win / Major Project / Fill-in / Thankless) | Planned action |
|---|---|---|---|
| 1 | | | |
| 2 | | | |
| 3 | | | |
| 4 | | | |
| 5 | | | |

### Reflection (4–6 sentences) — TODO

* The single biggest gap between what you expected and what the tester did.
* What made staying silent hard, and whether it is more about practice or about clear ground rules set in advance.
