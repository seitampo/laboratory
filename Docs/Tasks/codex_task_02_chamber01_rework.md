# Codex task 02 — Rework Chamber 01 (authored scene, better look, playable puzzle)

Context: task 01 built Chamber01 at runtime from primitives (`Scripts/Chambers/Chamber01/Chamber01.cs`). The player tested it: "not really playable, room looks bad". Fix that.
You cannot press Play or edit scenes through unityMCP in exec mode, so: write code + an EDITOR builder script; I (Claude) will run it in the editor and test.
Only touch `laboratory/Assets/_Project/**` (and `ProjectSettings/` only for quality/URP settings if needed). Never edit FBX/.blend. No commits.

## A. Scene must be authored, not runtime-generated
- Write `Assets/_Project/Editor/Chamber01Builder.cs` with menu item `Lab/Build Chamber01`. It deletes and recreates `Assets/_Project/Scenes/Chamber01.unity` as a normal saved scene: real GameObjects placed from the modular kit FBXs (instantiate via `PrefabUtility.InstantiatePrefab` of the model assets so they stay linked), components wired with serialized references, colliders added (MeshCollider on static kit, BoxCollider where simple), everything static-flagged except dynamic props. After this, `Chamber01.cs` runtime construction must be removed (the scene works with zero runtime building). Keep scripts reusable for later chambers.
- Also create prefabs in `Assets/_Project/Prefabs/`: `Player.prefab` (controller, camera, manipulator viewmodel, UI), `WaterCube.prefab`, `FillStation.prefab`, `Door.prefab`, `AIEye.prefab`. The builder uses these prefabs.

## B. Modular kit (new, `Assets/_Project/Art/Models/Kit/`, Y-up in Unity, 1 unit = 1 m, 2 m grid)
- `SM_Wall_2x3` / `SM_Wall_2x3_Plain`: 2 m wide, 3 m tall, 0.2 thick, origin bottom-centre, BACK face at local z=0, visible face toward -Z (Blender -Y → check after import, rotate so panel faces room interior). Stack 3 high for a 9 m room. `_2x3` has a cyan LightStrip at the top.
- `SM_Floor_2x2` (top at y=0, origin centre), `SM_FloorGrate_2x2`, `SM_Ceiling_2x2` (bottom at y=0, light panel underneath), `SM_Platform_2x2` (balcony deck, top at y=0, yellow edge stripe on one side), `SM_Railing_2m` (origin bottom centre, 1.1 m tall, along X), `SM_Stairs_3m` (2 m wide, rises 3 m over 4.2 m, 12 steps, origin bottom-front-centre, climbs along +Z after import — verify), `SM_Pillar_3m`, `SM_Pipe_2m` (along X), `SM_HangingLamp` (origin at ceiling, lamp 1.1 m below).
- Check real bounds of each imported model in the builder (Renderer.bounds) instead of trusting these numbers blindly.

## C. Layout (10 x 14 m room, 9 m high)
- Floor from kit, walls from kit (mix `_2x3` lit at bottom tier and plain above), ceiling from kit, pillars at corners, pipes running along the upper walls, 4 hanging lamps.
- Balcony 3 m high (NOT 5) along the back wall made from `SM_Platform_2x2` tiles (2 deep x 3 wide) with railings, open edge facing the slab. Reach it by `SM_Stairs_3m` (no ladder). The fill station sits on the balcony.
- Breakable slab 2 x 2 m in front of the balcony edge, so a cube pushed off the edge lands on it. Since height is now 3 m: threshold stays physical: E = m·g·h; set threshold 18 kJ (≈ 612 kg from 3 m → fill ≥ ~60 %). Show the threshold on a wall sign "E ≥ 18 кДж".
- Pit under the slab 4 m deep WITH a bottom; LevelExit trigger at the bottom.
- Big decal-like sign on the wall: "01" and formulas (TextMeshPro if available, else TextMesh).
- The tally marks near the start.

## D. Lighting / look (URP)
- One directional (soft shadows, low intensity), point/spot lights at hanging lamps, cyan emissive strips (materials emission on, intensity 2–3), Global Volume with Bloom (threshold ~1, intensity ~0.6), slight Vignette, Tonemapping ACES, Fog (exponential, light blue-grey, low density). Light probes optional. Make it look like a clean sterile lab, not grey boxes.
- Replace any flat default materials on kit with URP Lit materials that read well (FBX embedded materials are fine if they look ok; otherwise create `Assets/_Project/Materials/` with M_WallPanel white-matte, M_Dark metal, M_Floor dark, M_CyanGlow emissive, M_Glass transparent).

## E. Gameplay fixes
- Player: remove the ladder hacks (teleport, special climbing carry path in Manipulator). Keep Ladder component but unused here.
- Mouse sensitivity setting (default 0.12), invert none. Movement must feel snappy; make sure walking up the stairs works (step offset: use a slope-friendly approach — e.g. ground snapping + small step-up raycast, or a CharacterController-based player if simpler; CharacterController is acceptable and recommended for reliability; then custom gravityDir still needed later — keep a `gravityDir` field and apply it manually).
- Manipulator: smaller viewmodel (scale ~0.6, lower right, not covering the screen). Light objects (≤ 80 kg) float in front and can be carried up the stairs. Heavy objects: holding LMB on them = continuous PUSH along camera-forward projected on ground at 1.5–2 m/s regardless of where you stand (apply velocity, not tiny force), RMB = release. Show "Слишком тяжело: можно только толкать" hint when you try to lift a heavy one.
- Interaction hints visible and readable (bottom-centre, uGUI or TMP, not OnGUI box).
- Fill station: when the cube is placed on the plate it snaps and locks; hold E on the valve to fill; a world-space gauge shows fill % and mass; E on cube = unlock. Filling speed 0.15/s.
- Water cube label "m = 412 кг" readable.
- Subtitles via uGUI at bottom with background.
- Respawn: if the player falls into the pit without the slab broken (impossible) or below -10, respawn at checkpoint. The cube if it falls out of the world respawns at its start position (empty).

## Done when
- Builder compiles; running `Lab/Build Chamber01` produces a saved scene with no missing references; Chamber01.cs no longer builds geometry at runtime.
- Zero compile errors (verify by reading the console via unityMCP; if MCP calls are denied, at least make sure the code compiles with the project's references like in task 01).
- Update `Docs/Tasks/codex_task_02_REPORT.md`: what changed, how to rebuild, known issues.
</content>
</invoke>
