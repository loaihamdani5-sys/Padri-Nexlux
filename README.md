# LEGACY RP MOBILE

Unity-based Android roleplay game client foundation. This repository is separate from the FiveNet administration backend.

## Approved product direction
- Android, landscape orientation, third-person open-world RP.
- Visual identity: crimson red, black and metallic silver.
- Supported server choices: Arabic, Turkish, English.
- Supported UI languages: Arabic, Turkish, English.
- Core flow: account authentication (server-authoritative) -> server selection -> character selection/customization -> world spawn.
- Planned HUD: minimap, health/armour, phone, inventory, interaction/emote wheel, vehicle request, text and voice chat.
- Planned day/night cycle only; no dynamic weather and no story mode.
- Civilian factions: Police, Army, Hospital, Government, Media, FBI.
- Criminal factions: Los Diablos (yellow), Cobra Kai (green), Santos Cartel (red).
- VIP overhead name: emerald; Ultimate: distinct premium treatment; staff: red.
- Initial beta target: 100 concurrent players, subject to backend and hosting capacity.

## Current repository status
This is the initial Unity client foundation, not a finished game or a release APK. It contains starter gameplay and configuration code. It does not yet contain the production map, character models, vehicle models, animations, audio, final UI art, multiplayer transport, voice provider, or a configured Android signing pipeline.

## Unity setup
1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open this repository folder in Unity Hub.
3. Create/open the project and allow Unity to import packages.
4. In the Unity menu, run **LEGACY RP > Build Prototype Scene**. This creates `Assets/Scenes/LEGACY_Prototype.unity` with a temporary capsule player, third-person camera, touch joystick, sprint hold button, and day/night controller.
5. Open the generated scene and press Play to check the local greybox controls. Then switch to Android and test on a physical device.
6. The generated ground and capsule are placeholders only. Replace them with the approved, legally usable map, character, and vehicle assets before production. See `Docs/FIVEM_ASSET_IMPORT_PIPELINE.md` and `Assets/Art/README.md`.

## Security boundary
The client UI is never the authority for permissions, currency, purchases, bans, inventory, or player identity. The server must authenticate every request and enforce role permissions. Never ship API secrets or admin credentials in the APK.

## Next production gates
1. Import licensed map/character/vehicle assets and build the original peninsula world.
2. Add a dedicated authoritative multiplayer server and reconnect/session handling.
3. Implement account, character, inventory, vehicles, factions, economy and moderation APIs.
4. Add mobile UI, localization, voice/chat moderation, performance profiling and device testing.
5. Configure signing, privacy disclosures, crash reporting and release pipeline.
