# Task 01 — Laboratory Δ

Implemented Chamber01 «Масса и высота» as a runtime-built scene. Its Chamber01 component creates the room, player, UI, imported models, physics puzzle, effects and exit in Awake. The edit-time hierarchy contains the builder only. Added ground-floor draining with E so a failed heavy drop can be retried.

## Files

Under laboratory/Assets/_Project, including Unity metadata

- Scenes/Chamber01.unity
- Scripts/Core/*.cs — PlayerController, Manipulator, Grabbable, Interactable, Door, Ladder, ScreenFader, Checkpoint, KillZone, LevelExit, AIVoice
- Scripts/Chambers/Chamber01/*.cs — Chamber01, ChamberIntro, WaterCube, FillStation, StationControl, BreakableSlab

laboratory/ProjectSettings/EditorBuildSettings.asset lists Chamber01 at index 0 and excludes SampleScene. No packages or source models changed.

## Test in Unity

1. Refresh assets, open Chamber01 and press Play. Check subtitles, mouse look, WASD, Shift, Space and Esc. Aim at the cube for mass. LMB grabs, LMB again or RMB releases, E throws a liftable cube.
2. Carry the empty cube to the ladder. Hold W to climb, S to descend. Turn right on the balcony, lower the cube onto the plate and release. Hold E on the wheel to fill. Release E to stop. Press E on the cube or coupling to unlock.
3. Stand behind the cube facing the opening toward the entrance. Use LMB to push straight through the gap. Try 55% first. Expect cracks and a subtitle. Drain the grounded cube with E and repeat at 70%. Expect fragments, dust, shake and an open pit. Jump in. Without Chamber02 the exit logs completion and returns to spawn.

## Verification and outstanding checks

Unity’s bundled Roslyn compiler passed all 17 scripts with and without UNITY_EDITOR against the project references. Checked scene GUIDs, input action names and build settings. The imported Water_Level height axis is local Y. At 5 m, ideal energies are 27.96 kJ at 55% and 35.32 kJ at 70%. Actual collisions use half the mass times relative speed squared against 30 kJ.

**Pending editor verification.** unityMCP returned zero console errors but reported unimported changes. Interactive approval was unavailable for scene editing, refresh and Play. Desktop control was denied and a temporary batch editor could not connect to Unity licensing. The unsaved Untitled scene was preserved. Post-import console status, FBX object bindings, visual alignment and the playable route still need a live test.
