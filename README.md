# GTA KERALA — Unity 6 Starter
A Unity 6 URP source foundation for the fictional Kerala-inspired state of Malavara.

## Create the prototype scene
1. Install Unity Hub and Unity 6 LTS with Android Build Support.
2. Create a **3D (URP)** project and ensure the **Unity UI (uGUI)** package is installed.
3. In **Project Settings → Player → Other Settings → Active Input Handling**, select **Both** (or Input Manager (Old)) so the included uGUI Standalone Input Module receives touch events.
4. Copy this repository's `Assets` folder into the Unity project.
5. Wait for Unity to compile, then use **Tools → GTA KERALA → Create Prototype Scene**. This creates and saves `Assets/Scenes/GTAKerala_Prototype.unity` with a player, camera, Veyrapuram greybox, drivable placeholder car, pedestrian route and traffic route.
6. Press Play. Use WASD/arrow keys in the Editor, E near the car to enter/exit, and the runtime HUD for touch controls. On Android, build with the Android platform selected.

## Current prototypes
- Third-person CharacterController movement and follow camera.
- Runtime joystick, camera-look area, run/jump and vehicle enter/exit controls.
- Arcade Rigidbody vehicle with generated placeholder body if no model exists.
- Grid-based Veyrapuram greybox generator.
- Waypoint pedestrian and traffic agents.

This is still a prototype source project, not a finished open-world game or APK. The scene-generation script must be run inside Unity Editor. Code and scene have not yet been compiled or device-tested. Validate in Unity and on target Android hardware before treating any feature as complete.
