# Development Roadmap

## Source prototypes added
- [x] Player movement and third-person follow camera.
- [x] Runtime Android HUD: movement joystick, camera-look zone, run, jump, and enter/exit controls.
- [x] Arcade Rigidbody vehicle prototype with placeholder vehicle visuals.
- [x] Veyrapuram grid-city greybox generator.
- [x] Waypoint pedestrian and traffic agent scripts.
- [x] Unity Editor menu tool to generate a first prototype scene.

## Remaining work
1. Run the scene generator in Unity 6 URP and resolve all compile/runtime errors.
2. Validate touch controls and vehicle enter/exit on an Android device.
3. Improve vehicle handling, pedestrian collision/avoidance, traffic spacing and traffic signals.
4. Replace primitive buildings and vehicles with optimized modular art assets.
5. Add missions, save/load, audio, day/night, weather and more districts.
6. Expand to all six Malavara regions only after Veyrapuram meets performance targets.

## Quality gates
- No feature is complete until it compiles and works in Unity.
- Test on target Android hardware and profile CPU, GPU, memory and frame time.
- Preserve a known-good build before major changes.
- Keep the first mobile district small and optimized before expanding the world.
