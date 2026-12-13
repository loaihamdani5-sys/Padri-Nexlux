# LEGACY RP MOBILE — Original RP GRAND-Inspired City Map

Status: first Unity greybox generator added. This is an original layout prototype inspired by the broad mobile roleplay-city feel of RP GRAND. It does not contain extracted RP GRAND map data, textures, models, or proprietary assets.

## Included files

- `Assets/Scripts/World/LegacyCityMapBlockout.cs` — generates a configurable low-cost blockout with a road grid, ground and placeholder buildings.
- `Assets/Editor/LegacyInspiredCityMapBuilder.cs` — adds the Unity menu command:
  `LEGACY RP > World > Build RP City Map Blockout`.

## Intended district layout

1. Downtown: central landmark, offices, apartments and commercial blocks.
2. Government quarter: presidential/government complex, courthouse and municipal services.
3. Emergency services: police headquarters, hospital and FBI-style office.
4. Industrial zone: warehouses, workshops, freight yards and vehicle depots.
5. Residential districts: apartment blocks, villas, shops, parking and neighborhood roads.
6. Criminal territory placeholders: distinct neighborhoods for Los Diablos, Cobra Kai and Santos Cartel.
7. Coastal expansion: beach road, marina and optional port area to be built as a separate art pass.

The current generator creates only neutral geometry placeholders. District identity, signs, interiors, traffic, vegetation, NPCs, water, terrain, navigation and final art are not included yet.

## Unity steps

1. Pull the latest `main` branch.
2. Open the project in the configured Unity 2022.3 editor and wait for compilation.
3. Open a test scene and choose `LEGACY RP > World > Build RP City Map Blockout`.
4. Save the scene under a development name; do not overwrite a production scene.
5. Replace placeholder blocks with original or properly licensed optimized assets.
6. Add colliders/navigation, LODs, occlusion, mobile texture compression and streaming by district.
7. Profile on the target Android device before expanding density.

## Mobile performance direction

- Keep the first pass as a greybox and avoid high-resolution textures.
- Split the eventual world into streamable districts.
- Use LOD groups, occlusion culling and baked lighting where practical.
- Avoid one combined high-poly mesh for the entire city.
- Keep collision meshes simpler than render meshes.

## Legal and technical boundary

Do not copy or redistribute RP GRAND proprietary map files or assets. Use RP GRAND only as a high-level design reference. All production buildings, props, vehicles, textures and audio must be original or licensed for the intended use and distribution.

This commit is source code and documentation only. It is not a finished city map, imported art pack, playable scene or tested Android build.