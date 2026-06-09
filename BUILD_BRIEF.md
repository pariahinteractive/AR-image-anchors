# Claude Code build brief — AR Foundation workshop project

**How to use:** Save this at the repo root as `BUILD_BRIEF.md` and open Claude Code in the project folder with auto-accept-edits ON. Start the session with: *"Read BUILD_BRIEF.md and begin. Follow the operating contract exactly."*

---

## What we're building

A Unity AR project for a hands-on workshop. It detects pre-made image markers and spawns 3D content on them (Part 1), then anchors that content for stability (Part 2). The repo is structured as a sequence of **annotated git tags**, each a known-good, runnable checkpoint, so workshop participants who fall behind can jump to any tag.

**Pinned stack — do not deviate:** Unity 6 · AR Foundation 6.0.6 · Apple ARKit XR Plugin · target iPad Pro (LiDAR) · distribution via TestFlight.

---

## Operating contract (read this fully before doing anything)

You are collaborating with me (the developer). Division of labor is strict.

**You (Claude Code) DO:**
- Create and edit all C# scripts, shell scripts, `.gitignore`, `README.md`, `CLAUDE.md`, and `Packages/manifest.json` entries.
- Run git locally: `init`, `add`, `commit`, and `tag` (annotated). Use the exact tag names in the pipeline below.
- Keep commits small with conventional messages (`feat:`, `chore:`, `docs:`).

**You DO NOT (these are gates — stop and prompt me, then wait):**
- Anything in the Unity Editor GUI: scene setup, GameObject creation, component wiring, Inspector assignments, building the `XRReferenceImageLibrary` asset, importing art, XR Plug-in Management, Build Settings.
- Anything Apple: signing, provisioning, App Store Connect, TestFlight uploads, building to device.
- Importing or creating any visual/3D asset (the "designs"). Use a primitive placeholder and prompt me to swap.

**Hard rules:**
1. **Never create a checkpoint tag until I confirm that state runs.** Tags must be known-good. Write the code, prompt me to wire + verify in the Editor, wait for my "done", *then* commit and tag.
2. **Pin to AF 6.0.6 APIs** (see constraints below). Do not use deprecated 5.x APIs even if you find them in docs or tutorials.
3. **Never block on a missing design.** If an asset isn't in yet, use a primitive placeholder, wire everything against it, and raise a DESIGN GATE so I can swap the real asset later with no code change.
4. **Gate prompt format** — every time you need me, print exactly:
   ```
   === GATE: <name> ===
   DO:     <numbered steps, with Editor menu paths>
   VERIFY: <how I confirm it works>
   THEN:   reply "done" or paste console errors. I will not tag this checkpoint until you confirm it runs.
   ```
5. After each of my confirmations, run the commit + tag for that step, then state which step is next and continue.

**Your first action:** create `CLAUDE.md` capturing the stack, the operating contract summary, the AF 6.0.6 API constraints, and the full tag list, so any future session stays grounded. Commit it as `docs: add project context for Claude Code`.

---

## AF 6.0.6 API constraints (put these in CLAUDE.md too)

- Subscribe to `ARTrackedImageManager.trackablesChanged` (a `UnityEvent`). The old `trackedImagesChanged` is **deprecated** — do not use it.
- Event args type is `ARTrackablesChangedEventArgs<ARTrackedImage>` with `.added`, `.updated`, `.removed`.
- `.removed` is `ReadOnlyList<KeyValuePair<TrackableId, ARTrackedImage>>` — read the marker id via `.Key`, not as a plain image.
- Anchors are async: `ARAnchorManager.TryAddAnchorAsync(Pose)` returns `Awaitable<Result<ARAnchor>>`. Check `result.status.IsSuccess()`, then use `result.value`. Prefer this over adding an `ARAnchor` component at runtime.

**Reference end-states:** I will drop two files into a `/reference` folder — `TrackedImageSpawner.cs` (Part 1 final) and `AnchoredImageSpawner.cs` (Part 2 final). Treat them as the source of truth for the final versions and AF6 usage. Build the *incremental* tag versions in `Assets/Scripts/` that lead up to them. (If `/reference` is empty when you reach Phase 1, raise a gate asking me to add them.)

---

## The tag list (the spine of the repo)

```
p1-00-start            scene + managers, empty, runs
p1-01-library          15-marker reference library tracked
p1-02-spawn            instantiate placeholder on detect
p1-03-follow           reposition to follow marker
p1-04-tracking-state   hide when lost, clean up on remove   (== build #1 behaviour)
p2-00-start            clean copy of p1-04
p2-01-anchor           anchor at first detection, reparent
p2-02-lock             anchor once, from a solid pose only
p2-03-smooth           optional smoothing (stretch)
```

---

## Build pipeline (work top to bottom)

### Phase 0 — repo + scaffolding

1. **[GATE: project-bootstrap]** Ask me: does the Unity project already exist, and what's its path? Which render pipeline — URP or Built-in? If it doesn't exist, instruct me to create it in Unity Hub (Unity 6) and install **AR Foundation 6.0.6** + **Apple ARKit XR Plugin** via Package Manager. Wait for me.
2. **[CC]** Once the project path is known: add/confirm the AF 6.0.6 and ARKit entries in `Packages/manifest.json`. Write a standard **Unity `.gitignore`** (ignore `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, `UserSettings/`, `.vs/`, etc.). Write `README.md` and `goto.sh` (the catch-up script — stash local edits, checkout the tag in detached HEAD, list tags on bad input; `chmod +x` it). Write `CLAUDE.md` per "first action" above.
3. **[GATE: packages-resolved]** Have me open Unity and confirm the packages resolved with no console errors.
4. **[CC]** `git init` if needed; commit scaffolding as `chore: scaffold repo, gitignore, goto script`. Do **not** tag yet.

### Phase 1 — image tracking

5. **[GATE: scene-setup → p1-00-start]** Have me set up the scene: AR Session, XR Origin (AR), AR Camera; add `ARTrackedImageManager` **and** `ARAnchorManager` to the XR Origin; configure XR Plug-in Management (ARKit, iOS) and iOS Build Settings; create a primitive cube prefab as the placeholder content. VERIFY: Play in XR Simulation shows the camera. On "done": commit `feat: AR scene with tracked-image and anchor managers` and tag **p1-00-start**.
6. **[DESIGN GATE: marker-images]** Prompt me to add the 15 marker images and build the `XRReferenceImageLibrary` (set an accurate physical size on each; assign the library to the manager; set `requestedMaxNumberOfMovingImages`). VERIFY: a debug log fires on detection. On "done": commit `feat: assign 15-marker reference library` and tag **p1-01-library**. (No code from you here unless I ask for a detection-logging helper.)
7. **[CC]** Write `Assets/Scripts/TrackedImageSpawner.cs`, first version: subscribe to `trackablesChanged`, instantiate the placeholder on `.added` only. **[GATE: spawn → p1-02-spawn]** Have me add the component and assign the prefab. VERIFY: scanning a marker spawns a cube. On "done": commit `feat: spawn content on tracked image` and tag **p1-02-spawn**.
8. **[CC]** Extend the script: handle `.updated` to reposition content each frame. **[GATE: follow → p1-03-follow]** VERIFY: moving the marker moves the cube. Commit `feat: follow marker pose` and tag **p1-03-follow**.
9. **[CC]** Extend: hide content when `trackingState != Tracking`; on `.removed`, destroy via `.Key`. **[GATE: tracking-state → p1-04-tracking-state]** VERIFY: hiding the marker hides/cleans up the content. Commit `feat: handle tracking state and removal` and tag **p1-04-tracking-state**. Then tell me this matches TestFlight build #1.
10. **[DESIGN GATE: build-1-look]** Prompt me to apply the marker-image texture to the placeholder cube (build #1 is "textured cubes"). This is an Inspector/material change — no code. Then **[BUILD GATE: testflight-1]** remind me to make TestFlight build #1, upload to internal testing, and install on the iPads.

### Phase 2 — stability

11. **[CC]** Create tag **p2-00-start** pointing at the `p1-04-tracking-state` commit (`git tag p2-00-start p1-04-tracking-state`). No gate.
12. **[CC]** Write `Assets/Scripts/AnchoredImageSpawner.cs`, first version: on first detection, `await TryAddAnchorAsync(pose)` and reparent content to the anchor. **[GATE: anchor → p2-01-anchor]** Have me disable `TrackedImageSpawner`, add `AnchoredImageSpawner`, and assign the `ARAnchorManager` reference. VERIFY: content holds when the marker flickers or leaves view. Commit `feat: anchor content at first detection` and tag **p2-01-anchor**.
13. **[CC]** Extend: a `HashSet<TrackableId>` guard so each marker anchors exactly once, and only from a `Tracking` pose (reserve the id immediately; remove it on a failed add so a later frame can retry). **[GATE: lock → p2-02-lock]** VERIFY: content no longer re-snaps to the marker. Commit `feat: anchor once from a solid pose` and tag **p2-02-lock**. This should now match `/reference/AnchoredImageSpawner.cs`.
14. **[CC]** Optional stretch: a smoothing variant for the non-anchored follow approach. **[GATE: smooth → p2-03-smooth]** Commit `feat: optional pose smoothing` and tag **p2-03-smooth**.

### Phase 3 — builds and handoff (all gates)

15. **[BUILD GATE: testflight-2]** Remind me to build TestFlight build #2 from the **p2-00-start** (un-anchored) state, using **tall/offset placeholder content** so the jitter is visible. Upload internal, install.
16. **[DESIGN GATE: final-scans]** Prompt me to import the decimated 3D scans and assign them as the content prefab (swap only — no code change). **[BUILD GATE: testflight-3]** Then build TestFlight build #3 from the **p2-02-lock** state with the real scans; this is the post-session deliverable.
17. **[CC]** Print a final checklist of the remaining manual, non-code steps so nothing is forgotten: print 15 markers + the checkpoint cards, clone the repo on all 5 Macs and `chmod +x goto.sh`, do a full timed dry run on the real hardware (note which tags to skip-via-`goto` if it runs long), and day-of: iPads charged, signed into tester accounts, all builds installed, one sanity scan each.

---

## Notes for Claude Code

- If at any step the Editor wiring and the code disagree (e.g., a missing serialized reference), prefer prompting me over guessing assignments.
- If I paste a compile or runtime error at a gate, fix it and re-prompt for verification before tagging — do not tag through an error.
- Keep `CLAUDE.md` updated if any decision changes (render pipeline, package versions).
