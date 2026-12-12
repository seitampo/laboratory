# Codex task 01 — Core systems + Chamber 01 (playable)

Game: «Laboratory Δ», 3D first-person physics puzzle, Unity 6 (6000.7) URP, project at `laboratory/` in this repo.
Input: NEW Input System only (activeInputHandler = 1). Use `Assets/InputSystem_Actions.inputactions` or create your own actions asset.
All new content goes under `laboratory/Assets/_Project/` (Scripts/Core, Scripts/Chambers/Chamber01, Scenes, Prefabs, Materials).
You have the Unity MCP server (unityMCP) connected to the open editor: use it to create the scene, add components, refresh, and READ THE CONSOLE until there are zero compile errors. Do not touch anything outside `laboratory/Assets/_Project/`, `laboratory/ProjectSettings/EditorBuildSettings.asset` and `laboratory/Packages/` (only if you really need a package). Do NOT edit .blend files or FBX files. Do not commit; I review and commit.

Units: 1 unit = 1 m. Models (FBX, already imported, Z-forward, Y-up, origins documented below) live in `Assets/_Project/Art/Models/`.

## 1. Core systems (Scripts/Core, namespace `Lab`)
- `PlayerController`: Rigidbody + CapsuleCollider (h 1.8, r 0.35), mouse look (camera at 1.65 m), WASD walk 4.5 m/s, sprint 7 (Shift), jump 1.2 m (Space), grounded check, no fall damage. Freeze rotation on the rigidbody. Field `Vector3 gravityDir = Vector3.down` used for custom gravity (needed later in chamber 2: disable `useGravity` and apply `gravityDir * 9.81` acceleration yourself).
- `Manipulator` (on camera, shows `Shared/SM_Manipulator.fbx` as a first-person viewmodel bottom-right): LMB grabs a Rigidbody with `Grabbable` within 4 m and holds it 2.2 m in front with a spring/velocity follow (not parenting), so heavy objects lag and can't be lifted: if `rb.mass > grabbable.maxLiftMass` (default 80 kg) the object can only be PUSHED (held point stays at its current height, horizontal follow only, slowed by mass). RMB or LMB again = release, E while holding = throw (impulse 8). Cyan LineRenderer beam from the manipulator emitter to the held object. Crosshair UI dot.
- `Interactable` base + E to interact (raycast 3 m), with a UI hint text ("[E] ...").
- `Door`: two panels (`Door_L`, `Door_R` children of `Shared/SM_Door.fbx`) slide sideways 1.5 m; `StatusLamp` material red/green; `Open()/Close(bool fast)`.
- `ScreenFader` (black overlay, fade in/out), `Checkpoint` (trigger stores respawn pose), `KillZone` (trigger -> fade, respawn at last checkpoint), `Ladder` (trigger volume: while inside, W/S move up/down, gravity off).
- `LevelExit` trigger -> fade -> `SceneManager.LoadScene(next)`.
- `AIVoice` stub: `Say(string id, string subtitle)` shows a subtitle line at the bottom for N seconds (audio clip optional, may be null).
- Simple pause menu on Esc (Resume / Quit), cursor lock handling.

## 2. Chamber 01 «Масса и высота» — scene `Assets/_Project/Scenes/Chamber01.unity`
Story: the player wakes up here. Law: m = ρ·V and E = m·g·h.
Layout (grey-box with Unity primitives + simple materials is fine; white walls, dark floor, 10 x 14 m room, ceiling 9 m, lights cold white):
- Ground floor with a cracked slab 2 x 2 m in the floor (centre of room) over a 4 m drop/pit; below the pit a trigger `LevelExit` -> next scene `Chamber02` (scene may not exist yet; guard with Application.CanStreamedLevelBeLoaded, else just log).
- A balcony 5 m high along one wall (2 x 6 m, railing), reachable by a vertical ladder (use `Ladder`). Balcony edge is directly above the cracked slab horizontally offset ~1 m so a pushed cube falls onto the slab.
- `Chamber01/SM_FillStation.fbx` on the balcony (origin = floor centre of its plate; coupling at ~1.15 m; children `ValveWheel`, `Coupling`).
- `Chamber01/SM_WaterCube.fbx` starts on the ground floor (origin = bottom centre, 1 m cube; child `Water_Level` has origin at its bottom: scale its local Z/Y height to show fill 0..1 — check which axis after import).
- `Shared/SM_AIEye.fbx` on the ceiling (child `Head` should slowly look at the player), `Shared/SM_Door.fbx` as the locked entrance behind the player (stays closed).
Mechanics (Scripts/Chambers/Chamber01):
- `WaterCube`: empty mass 20 kg, volume 1 m³, ρ = 1000 kg/m³, `fill` 0..1, `rb.mass = 20 + fill*1000`. Empty cube is liftable (20 kg), but once fill > 0.06 it exceeds 80 kg and can only be pushed. Show mass on a small world-space label above the cube ("m = 412 kg") while aimed at.
- `FillStation`: when a WaterCube rests on the plate (trigger) the coupling lowers onto it (snap/lock cube position while filling). Holding E on the valve wheel fills (0.1 per second, wheel rotates); releasing stops. E on the coupling/cube releases the lock.
- `BreakableSlab`: on collision with a WaterCube compute E = m·g·h using the cube's fall height (track max height since it left the balcony, or ½ m v² from impact velocity — use ½mv² from `relativeVelocity`, it equals mgh). Threshold 30 kJ (≈ 612 kg from 5 m). Below threshold: crack decal/texture gets stronger, AIVoice says "Недостаточно энергии." Above: replace the slab with ~20 rigidbody chunks (generate procedurally: a grid of small boxes with random jitter, add explosion force), camera shake, dust particles; the pit opens. 
- `TallyMarks`: a wall quad with a scratched tally texture (procedural or simple lines) near the player start.
- AI lines (subtitles only for now): on start "Доброе утро. Начнём урок." ; hint after 60 s "Масса зависит от объёма воды. Энергия — от массы и высоты."; on break "Отлично. Физика не обманывает."
Player start: ground floor facing the slab and the ladder. Add Checkpoint at start, KillZone not needed except below the map (y < -20).
Add `Chamber01` to Build Settings (index 0; keep SampleScene out).

## Done when
- Zero console errors after refresh; pressing Play in Chamber01: you can walk, climb the ladder, carry the empty cube up (or push it), dock it, fill it, push it off the balcony onto the slab, the slab breaks above ~61 % fill and doesn't below, falling into the pit triggers LevelExit.
- Write a short `Docs/Tasks/codex_task_01_REPORT.md`: what you built, file list, how to test, known issues.
</content>
</invoke>
