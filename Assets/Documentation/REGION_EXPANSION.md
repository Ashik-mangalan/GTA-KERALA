# GTA KERALA — Region Expansion

## Generate the five regions

In Unity 6, import the repository and run these editor commands in order:

1. **Tools → GTA KERALA → Create Prototype Scene** — creates Veyrapuram, adds the world streamer and the first Coast exit gate, and registers the prototype scene in Build Settings.
2. **Tools → GTA KERALA → World → Generate Five Region Blockouts** — creates the five region scenes, reusable material assets, transition gates and Build Settings entries.
3. Open **Tools → GTA KERALA → Validate Prototype Scene**, then run Play Mode and check the Console.

The five separate scenes are:

- **Thirumala Coast** — coastal highway, fishing huts, boat silhouettes and lighthouse landmark.
- **Nalloor** — village roads, paddy plots, houses and agricultural landmark.
- **Karthan Industrial Belt** — freight/warehouse blocks and industrial landmark.
- **Meghavan Hills** — hillside rock forms, plantation cottages and viewpoint landmark.
- **Aranyam** — forest canopy and ranger-station landmark.

The regions are separate additive scenes. Each has two inter-region gates; Thirumala Coast and Aranyam also have gates back to Veyrapuram. The player remains in the prototype/bootstrap scene while region content is loaded and unloaded.

## Current implementation limits

- Region geometry is still greybox art made from Unity primitives. These are not finished GTA-scale environments.
- Region portals currently detect the player on foot; vehicle-aware transitions are not implemented.
- Region missions, region-specific NPC schedules, traffic networks and pedestrians are not yet populated.
- Additive loading, trigger behaviour, scene unloading, camera follow and save/load across region transitions have not been tested in Unity Play Mode.
- Android memory, loading time, thermal behaviour and frame rate have not been profiled.
- Generated scene and material assets are created when the editor menu is run. The source-code commit alone does not contain generated Unity scene files.
