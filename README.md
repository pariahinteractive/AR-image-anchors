# kinfolk × ONX — AR Foundation Workshop

Hands-on Unity AR workshop. Detects image markers and spawns 3D content on them (Part 1), then anchors that content for stability (Part 2).

## Stack

| | |
|---|---|
| Engine | Unity 6 (6000.0.x) |
| AR SDK | AR Foundation 6.0.6 |
| Platform plugin | Apple ARKit XR Plugin 6.0.6 |
| Render pipeline | Built-in |
| Target device | iPad Pro (LiDAR) |
| Distribution | TestFlight |

## Checkpoint tags

```
p1-00-start            scene + managers, empty, runs
p1-01-library          15-marker reference library tracked
p1-02-spawn            instantiate placeholder on detect
p1-03-follow           reposition to follow marker
p1-04-tracking-state   hide when lost, clean up on remove
p2-00-start            clean copy of p1-04
p2-01-anchor           anchor at first detection, reparent
p2-02-lock             anchor once, from a solid pose only
p2-03-smooth           optional smoothing (stretch)
```

## Jumping to a checkpoint

If you fall behind during the workshop, stash your edits and jump to any known-good tag:

**Mac / Git Bash:**
```bash
./goto.sh p1-02-spawn
```

**Windows (Command Prompt / PowerShell):**
```bat
goto p1-02-spawn
```

Run with no argument to list all available tags. Both scripts check out the tag in detached HEAD — your stashed changes are safe.

## Reference scripts

`reference/` contains the finished end-state scripts for each phase. They are the source of truth for AF 6.0.6 API usage. Do not edit them — the working copies live in `My project/Assets/Scripts/`.
