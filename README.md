# GTA KERALA — Unity 6 URP Prototype

A mobile-first 3D open-world game prototype set in Malavara, a fictional Kerala-inspired state. This repository contains Unity C# source and an Editor scene generator. It is not a finished game or prebuilt APK.

## Open the project
1. Install Unity 6.0 LTS with Android Build Support (Android SDK, NDK and OpenJDK).
2. Create a **Universal 3D / URP** project.
3. Copy this repository's `Assets` folder and `Packages/manifest.json` into the new project, replacing the generated manifest only after backing it up.
4. Open **Edit → Project Settings → Player → Other Settings → Configuration** and set **Active Input Handling** to **Input Manager (Old)**. The current runtime HUD uses Unity's legacy uGUI Standalone Input Module. Do not select **Both** for Android.
5. Wait for package resolution and script compilation.
6. Run **Tools → GTA KERALA → Create Prototype Scene**.
7. Open `Assets/Scenes/GTAKerala_Prototype.unity` and press Play.

## Prototype features in source
- Third-person CharacterController movement and follow camera.
- Runtime touch joystick, camera-look zone, run, jump, enter/exit, save and load controls.
- Arcade Rigidbody vehicle prototype with generated placeholder visuals.
- Procedural Veyrapuram road grid, building blocks, markings and street lights.
- District-specific greybox architecture: taller Downtown offices, compact Old Town shopfronts and awnings, Harbour warehouse forms, residential facades and tropical street trees.
- First-pass road infrastructure: continuous sidewalks, raised kerbs, road-edge lines, zebra crossings, central-junction traffic signal assemblies, stop lines, directional road signs and named Veyra Central / Old Town Link bus shelters.
- District landmarks: Veyrapuram Civic Plaza clock tower, Old Town Market Gateway, Harbour Beacon Tower and Residential Green Park.
- City services and businesses: Community Clinic, Malavara Market, Veyra Fuels and Veyra Auto Works, with proximity interaction zones. Malavara Market sells snacks for in-game cash; snack inventory is saved. Vehicles consume fuel while driven, can refuel at Veyra Fuels, and lose condition from hard collisions; Veyra Auto Works repairs vehicle condition. The clinic currently provides location information only.
- Five ambient pedestrian characters across the prototype city (one interaction NPC plus four waypoint walkers). Ambient walkers have basic obstacle sensing, left/right sidestep steering and stop behaviour when blocked. Six traffic vehicle silhouettes (sedan, taxi, delivery van, auto-rickshaw, city bus and motorcycle) follow separate directional lane loops with vehicle-specific speed profiles. Traffic agents use adaptive obstacle-following speed, braking distance and corner-speed reduction. Timed junction signals cycle through green, amber and all-red phases, and traffic agents stop when their approach has no green phase. Full lane-changing, junction reservation and pedestrian-crossing priority are still future work.
- Three-stage Veyrapuram mission sequence with one active objective marker at a time.
- Resident NPC interaction with a short branching-through-lines dialogue sequence.
- Objective navigation HUD showing direction and approximate distance.
- Schematic Veyrapuram world map with live player and active-objective markers; open it using MAP on the mobile HUD.
- Automatic Old Town checkpoint that saves player position and current progress.
- Cash pickup and status HUD.
- JSON save/load for player location, cash, snack inventory, vehicle fuel/condition, multi-stage mission progress, cash pickup state, time and weather; version-1 through version-3 saves remain readable.
- Pause menu with resume, save, load and settings actions.
- Persistent settings: Low/Medium/High graphics preset, shadow toggle, master audio volume and camera-look sensitivity.
- Conservative mobile performance defaults (60 FPS target, no MSAA or real-time shadows).
- Day/night cycle and clear/monsoon/mist fog presets.

## Android build baseline
- Switch Build Profile / Build Settings to Android.
- Use ARM64 and IL2CPP for a release build.
- Set a unique package identifier under Player Settings.
- Start with a conservative render scale, shadows and texture sizes; profile on the actual target phone before increasing quality.
- Use Development Build for initial device testing and inspect the Unity Console / Android log output.

## Controls
- Editor: WASD / arrow keys, Left Shift to run, E near a car to enter or exit, F to interact with nearby NPCs and services.
- Android: left joystick to move, right side drag to rotate camera, RUN / JUMP / ENTER (TALK / USE nearby) buttons, SAVE / LOAD.

## Important status
The Editor menu creates the sample scene locally; generated scene files are not committed automatically. Source changes pushed to GitHub have not been compiled in Unity or tested on a physical Android device in this environment. Treat all gameplay systems as prototypes until those checks pass.


## Latest gameplay systems
- Six ambient vehicle types can be entered and driven; their waypoint AI resumes after the player exits.
- Player health is affected by collisions with traffic vehicles. Snacks restore health, the Community Clinic restores health, and reaching zero health triggers recovery at the starting area.
- Completing each story objective awards ₹150. Player health is stored in save version 5; older save versions remain supported.
- Monsoon weather includes a lightweight rain-particle effect that follows the player; clear and mist presets remain available.

- The introductory Veyrapuram campaign now has six sequential location objectives, including the market, fuel station and workshop.
- A wanted-level system responds to traffic collisions, dispatches one or two pursuing police patrol cars, flashes emergency lights and gradually clears after the player avoids further incidents.
- Player-driven vehicles now have a spatial engine loop whose pitch responds to speed; dispatched police vehicles use flashing lights and a spatial siren.
- Four named resident characters provide district-specific dialogue in Old Town, Harbour, Downtown and Malavara Market.
