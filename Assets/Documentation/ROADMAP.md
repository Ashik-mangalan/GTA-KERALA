# Development Roadmap

## Source prototypes added
- [x] Unity C# player controller and third-person follow camera.
- [x] Runtime Android HUD: movement joystick, camera-look zone, run, jump, and enter/exit controls.
- [x] Arcade Rigidbody vehicle prototype with automatic placeholder vehicle visuals.
- [x] Veyrapuram grid-city greybox generator.
- [x] Waypoint-based pedestrian walker and traffic agent scripts.

## Remaining work
1. Create and commit a real Unity 6 URP project shell, scene, prefabs and sample routes.
2. Compile all scripts in Unity and fix any compiler/runtime issues.
3. Build a first playable Veyrapuram district with player, vehicle and ambient NPC/traffic routes.
4. Add proper vehicle models, animations, collision-safe camera, pedestrian avoidance and traffic signals.
5. Add mission framework, save/load, audio, day/night and weather.
6. Expand to the six Malavara regions only after the first district meets performance targets.

## Quality gates
- No feature is complete until it compiles and works in Unity.
- Test on target Android hardware and profile CPU, GPU, memory and frame time.
- Preserve a known-good build before major changes.
- Keep the first mobile district small and optimized before expanding the world.
