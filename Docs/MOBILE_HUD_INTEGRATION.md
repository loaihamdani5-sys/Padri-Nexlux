# LEGACY RP MOBILE — Mobile HUD integration

This commit adds a reusable HUD presentation layer; it does not claim that the game world, minimap, phone, inventory, or multiplayer services are complete.

## Unity setup
1. Create a Canvas using Screen Space - Overlay and set Canvas Scaler to Scale With Screen Size (reference 1920×1080, Match 0.5).
2. Add identity labels for player name, selected server, and cash.
3. Add three Slider controls for health, armor, and stamina. Set their visual fill images and place them in the HUD layout.
4. Add optional numeric labels and a low-health warning object.
5. Add LegacyMobileHudController to a HUD root and wire the serialized references in the Inspector.
6. Connect phone, inventory, interaction, vehicle, and map buttons to the matching public On...Button methods. Subscribe to the corresponding C# events from the owning feature controllers.

## Runtime contract
- Call ApplySnapshot with a validated snapshot from the game session/network layer.
- Call SetVitals for validated vitals-only updates.
- Cash, identity, health, armor, and stamina in this class are display state, not authoritative game state.
- Never trust client-submitted cash, health, armor, inventory, or punishment state. The server must validate and persist those values.
- The map button is only an event hook; an actual minimap camera/render texture and map UI still need to be integrated.
- Buttons raise events only. They do not fabricate phone, inventory, vehicle, or interaction functionality.

## Current limitation
This is a code foundation for the HUD. A production scene, licensed character/map/vehicle assets, backend, and multiplayer transport are still required before an installable production APK can be produced.
