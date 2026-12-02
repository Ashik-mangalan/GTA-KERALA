# GTA KERALA — Region Expansion

## Region scene blockouts

The editor command **Tools → GTA KERALA → World → Generate Five Region Blockouts** creates five separate Unity scenes under `Assets/Scenes/Regions`:

- **Thirumala Coast** — coastal highway, fishing huts, boat silhouettes and lighthouse landmark.
- **Nalloor** — village roads, paddy plots, houses and agricultural landmark.
- **Karthan Industrial Belt** — freight/warehouse blocks and industrial landmark.
- **Meghavan Hills** — hillside rock forms, plantation cottages and viewpoint landmark.
- **Aranyam** — forest canopy and ranger-station landmark.

Each scene is intentionally a greybox content scene. It is separate from the Veyrapuram prototype scene so future additive loading can stream regions without placing the entire world in memory.

## Important limitations

- These scenes are not yet connected by portals or an additive world-streaming controller.
- Props are primitive placeholders; no final meshes, materials, animations, roadsigns, missions or NPC schedules are included yet.
- The preview camera and directional light are for inspecting each blockout.
- Generate the scenes in Unity 6 after importing the repository. This repository action creates the generator source, not the generated Unity scene assets.
- Do not claim runtime or Android performance until the scenes are generated, compiled and profiled in Unity.
