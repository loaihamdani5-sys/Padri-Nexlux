# FiveM Source Asset Intake and Unity Conversion Plan

## Current repository audit

The accessible repositories were checked for FiveM game-asset formats and common interchange formats.

- `Padri-Nexlux`: Unity starter project only; no source map, character, or vehicle model files were found.
- `-LEGACY-FIVENET`: administration/web application and live-map UI code; no game-world asset files were found.
- No `.ymap`, `.ytyp`, `.ydr`, `.ydd`, `.yft`, `.ytd`, `.ybn`, `.fbx`, `.obj`, `.gltf`, `.glb`, `.blend`, or Unity package files were found in either repository.

The live-map UI in FiveNet is not a 3D world map and cannot be used as the game's terrain or city geometry.

## Approved direction

LEGACY RP MOBILE should preserve the layout and recognizable district/building placement of the referenced FiveM map as closely as the source files and asset licenses permit. Characters and vehicles should use a consistent realistic roleplay style. Do not replace the requested source map with the temporary procedural peninsula greybox.

## Required source package

When the original map resource is available, retain its original folder structure and include, where applicable:

- `fxmanifest.lua` and any readme/license files.
- `stream/*.ymap`, `*.ytyp`, `*.ydr`, `*.ydd`, `*.yft`, `*.ytd`, `*.ybn`, `*.ycd`, and related files.
- Any referenced dependencies, custom props, interiors, collision, and LOD assets.
- Character/ped model files and metadata.
- Vehicle model files, textures, handling/vehicle metadata, and dependencies.

Do not assume a single YMAP contains the geometry. YMAP files place archetypes; the referenced models, textures, collision, and interior definitions may be separate files.

## Unity conversion workflow

1. Inventory the complete resource and record file names, sizes, hashes, dependencies, and license/permission evidence.
2. Reject or quarantine encrypted/escrowed assets and any files whose license does not permit extraction, conversion, modification, or redistribution in a standalone mobile game.
3. Open permitted source assets with compatible GTA/FiveM tooling (for example CodeWalker and Sollumz) and export supported geometry/materials to interchange formats such as FBX or glTF where technically possible.
4. Convert map placements into Unity transforms. Convert or rebuild collisions, interior room connectivity, portals, LODs, and navigation separately; these are not guaranteed to survive a mesh export.
5. Import meshes and textures into Unity URP. Rebuild shaders/materials for URP; do not expect GTA shaders to work in Unity.
6. Create Unity prefabs for buildings, props, characters, and vehicles. Rebuild vehicle physics, suspension, wheels, lights, doors, and damage behavior using Unity components.
7. Validate scale, orientation, pivots, collisions, walkable surfaces, interiors, occlusion, and LOD transitions.
8. Optimize for the target Android device: texture atlases, compressed textures, mesh LODs, occlusion culling, static batching where appropriate, and streamed world sectors.
9. Compare the Unity scene against permitted reference screenshots/video and the source map to preserve district layout and landmark placement.
10. Test on-device before calling the map or assets complete.

## Mobile performance acceptance

- Stream the world by sectors instead of loading the entire city at once.
- Use mobile-friendly texture sizes and GPU compression supported by target devices.
- Provide LODs for buildings, props, and vehicles.
- Keep collision meshes simpler than render meshes.
- Profile CPU, GPU, memory, draw calls, and loading on the target Android device.
- Do not claim a 100-player multiplayer capacity based on a local Unity scene; that requires separate server and load testing.

## Licensing and provenance gate

FiveM/GTA asset formats are not automatically licensed for use in an independent Unity game. Use only assets created by the project, explicitly licensed for this use, or accompanied by written permission from the rights holder. Keep a provenance record for each imported asset. Do not bypass escrow, encryption, access controls, or creator restrictions.

## Current status

This plan is committed, but the source map, character models, and vehicle models have not yet been located in the connected GitHub repositories. No conversion or import is claimed to have occurred. The next technical step is to place the complete, legally usable source resource in the project intake area and run the inventory/conversion workflow above.
