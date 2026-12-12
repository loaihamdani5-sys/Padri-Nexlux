# Approved world, character and vehicle asset direction

Status: APPROVED AS THE TARGET CONTENT DIRECTION. This document does not claim that source assets have been imported or that a playable build exists.

## Map
Use the user's previously referenced FiveM map/resource as the primary map reference and, where its licence and source files permit, as the source for conversion into Unity. Preserve its recognizable layout and intended roleplay locations rather than replacing it with an unrelated procedural city.

Unity import pipeline depends on the actual source formats:
- YMAP/YTYP/YBN/YDR/YDD/YTD and related GTA/FiveM resource files require a compatible extraction/conversion workflow.
- Rebuild or convert terrain, roads, buildings, collision, materials, props, interiors and LODs into Unity-supported assets.
- Keep original asset attribution and licence terms. Do not redistribute assets unless their licence permits it.
- If the source is not legally reusable or is incomplete, recreate the layout with original/licensed assets rather than shipping copyrighted game files.

## Player characters
Use realistic, modern RP-style human characters, with male/female options, rigged skeletons, facial/body customization where supported, and compatible locomotion/idle/emote animations. Character clothing should support the project's approved cultural and civilian styles. Import only assets with redistribution rights.

## Vehicles
Use realistic, optimized RP vehicles: civilian cars, motorcycles, emergency/police vehicles, army vehicles and service vehicles. Configure mobile-friendly meshes, LODs, colliders, wheels, lights, audio and handling. Use licensed models or models created for this project.

## Unity conversion requirements
- Convert source geometry/materials/textures into Unity URP-compatible assets.
- Rebuild collisions and navigation surfaces.
- Create LOD groups and mobile texture compression.
- Validate scale, pivots, wheel positions, skeleton rigs and animation retargeting.
- Profile memory, draw calls and GPU cost on the target Android device.

## Source asset inventory required before import
Record each asset's source path, file type, licence/permission, conversion status, Unity destination, and optimization status. Never treat a GitHub link or a FiveM resource name alone as proof that its contents are available or licensed.
