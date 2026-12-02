# GTA KERALA — Unity 6 Starter
A Unity 6 URP source foundation for the fictional Kerala-inspired state of Malavara.

## Setup
1. Install Unity Hub and Unity 6 LTS with Android Build Support.
2. Create a **3D (URP)** project and ensure the **Unity UI (uGUI)** package is installed.
3. In **Project Settings → Player → Other Settings → Active Input Handling**, select **Both** (or Input Manager (Old)) so the included uGUI Standalone Input Module receives touch events.
4. Copy this repository's `Assets` folder into the Unity project.
5. Create a scene, add a Plane, add a Capsule with CharacterController, attach `GtaKeralaPlayerController` and `GtaKeralaMobileHud` to the player.
6. Add a Camera, attach `GtaKeralaFollowCamera`, and assign the player to its `target` field. Ensure the camera is tagged MainCamera.
7. Create a vehicle GameObject with a visible mesh, Collider and Rigidbody; attach `GtaKeralaVehicle`. Keep the Rigidbody non-kinematic.
8. Press Play. In the Editor, the HUD is shown by default; disable `Show In Editor` on the HUD if you prefer keyboard-only testing. Press E near a vehicle or use ENTER/EXIT. The joystick steers and accelerates the vehicle; RUN boosts acceleration; JUMP exits.

The runtime HUD creates a left movement joystick, right-side camera-look zone, run button, jump/exit button, and enter/exit button. Vehicle handling is an arcade Rigidbody prototype, not a finished vehicle simulation.

This is source code, not a finished game or APK. It has not yet been compiled or device-tested. Validate in Unity and on target Android hardware before treating controls or vehicles as complete.
