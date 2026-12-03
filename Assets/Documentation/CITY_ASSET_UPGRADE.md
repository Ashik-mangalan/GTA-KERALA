# GTA KERALA City Upgrade (safe branch)

This branch adds an Editor-only prefab replacement utility. It does not alter runtime gameplay scripts.

## What it does
- Adds **GTA KERALA > City Upgrade > Prefab Replacement Tool** to Unity.
- Lets you assign imported building, shop, tree, street-light and bus-shelter prefabs.
- Replaces matching generated greybox children under the selected Veyrapuram City Generator.
- Uses Unity Undo and marks the active scene dirty after replacement.

## Important limitations
- This does not download third-party asset packs automatically.
- It does not include third-party meshes or textures; those must be imported into the Unity project first.
- Prefab dimensions differ between asset packs. Test one category first and adjust its Scale Multiplier.
- Only use assets whose license permits your intended use. Keep the original asset license files.

## Safe workflow
1. Keep the existing project backup.
2. Import a pack into a separate folder under Assets (for example Assets/ThirdParty/KenneyCity).
3. Open the scene and select **Veyrapuram City Generator** in the Hierarchy.
4. Open **GTA KERALA > City Upgrade > Prefab Replacement Tool**.
5. Click **Use Selected Hierarchy Object**.
6. Assign one prefab to one category and click **Replace Matching Greybox Objects**.
7. Inspect the scene before saving. Use Ctrl+Z if the result is unsuitable.

Player movement, vehicle controls, missions, NPC logic and UI are untouched by this utility.
