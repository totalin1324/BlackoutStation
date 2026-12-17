# Blackout Station

A 3D third-person stealth escape game made in Unity 6 (URP).
Final project for **3D Game Basics** — single-person project by Choi Junghyun (5764250).

> Hide in the dark and slip past the drones — until you turn the power back on and become the one being hunted.

## Download & Play

- **Windows build:** [`Build/BlackoutStation_Windows.zip`](Build/BlackoutStation_Windows.zip) → download, unzip, run `BlackoutStation.exe`.
- **Gameplay video:** https://youtu.be/lcn1xG1aLY8
- **Project report:** [`Docs/BlackoutStation_Report_5764250.docx`](Docs/BlackoutStation_Report_5764250.docx)

## Goal

Collect **2 power cells**, restart the **generator**, and reach the **EXIT**.
Getting caught by a drone sends you back to the last checkpoint. Too many catches = game over.

## Controls

| Key | Action |
| --- | --- |
| WASD | Move |
| Left Shift | Run |
| Space | Jump |
| Mouse | Look (third-person camera) |
| E | Use switch / generator |
| Left Click | Energy shot (stuns a drone, limited ammo) |

## Level flow

1. **Start room** — controls sign; press the switch to open the door.
2. **Main room (blackout)** — sneak past the patrolling drone, pick up 2 power cells, start the generator.
3. **Power ON** — lights switch, the exit door opens, the alarm calls the corridor drones toward you and they get faster.
4. **Dark corridor** — hide behind pillars and time your moves against crossing patrols.
5. **Switch room** — a locked door blocks the corridor; press the switch guarded by a drone.
6. **EXIT** — escape. Result screen with RETRY / TITLE.

## Skills used (one skill = one script)

| ID | Skill | Script | How it is used |
| --- | --- | --- | --- |
| 13 | Character controller | `PlayerMovement.cs` | CharacterController walk / run / jump |
| 21 | Follow camera + obstacles | `ThirdPersonCamera.cs` | Mouse orbit; raycast pulls the camera in front of walls |
| 14 | Raycast / trigger interaction | `PlayerInteraction.cs` | SphereCast to use switches & generator, trigger to pick up cells |
| 05 | Interactive environment | `WallSwitch.cs`, `Door.cs` | Switch opens a door, indicator light red → green |
| 26 | Enemy detection | `DroneSensor.cs` | View angle + distance + line-of-sight raycast; shorter range in dark zones |
| 27 | NavMesh patrol & chase | `DroneMovement.cs` | NavMeshAgent following waypoints, chase speed |
| 28 | Finite state machine | `DroneFSM.cs` | Patrol → Suspicious → Chase → Search, Stunned; flashlight color shows state |
| 17 | Projectile | `PlayerShooter.cs`, `EnergyShot.cs` | Energy shot stuns drones, limited ammo |
| 36 | Dynamic lighting | `PowerManager.cs` | Power ON switches lights, opens doors, turns off dark zones, alarm |
| 41 | HUD | `HUD.cs` | Power cells, ammo, alert state, power, catch count |
| 45 | Checkpoint / respawn | `RespawnManager.cs` | Respawn at last checkpoint, catch count → game over |
| 31 | Animator | `PlayerAnimation.cs` | Idle / Walk / Run cross-fade by real speed |

Also: title scene, clear / game-over screens (`TitleMenu.cs`, `GameFlow.cs`), sound effects & footsteps (`SoundManager.cs`, `Footsteps.cs`), exit trigger (`ExitZone.cs`).

All tunable values are public and editable in the Inspector.

## Opening the project

1. Unity **6000.6.0f1** (Unity 6, URP).
2. Open this folder in Unity Hub.
3. Open `Assets/Scenes/TitleScene.unity` and press Play (build order: TitleScene → SampleScene).

## Credits

- 3D models: [Kenney Space Station Kit](https://kenney.nl/) (CC0)
- Character & animations: Mixamo
- Sound effects: synthesized for this project
- AI assistance (Claude) was used for writing code; game design, level design and testing by the author.
