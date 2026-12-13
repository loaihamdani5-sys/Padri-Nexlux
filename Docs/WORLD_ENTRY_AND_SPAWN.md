# World entry and spawn handoff

## Component
`LegacyRP.World.LegacyWorldEntryController`

This component coordinates the local presentation transition after a character has been selected and the authoritative game server has accepted a spawn request.

## Unity setup
1. Add the component to a persistent scene/bootstrap object, not to the player object that it disables.
2. Assign the active `LegacySession`.
3. Assign the player root and its `ThirdPersonController`; assign its `CharacterController` if present.
4. Assign the gameplay camera root, gameplay HUD root, character-selection root, and optional connecting overlay.
5. Keep the player, gameplay camera, and gameplay HUD inactive before world entry. The component also disables them in `Awake`.
6. After `LegacyCharacterSelectionController.CharacterConfirmed`, ask the networking layer to request a spawn from the selected server.
7. Call `BeginSpawnRequest()` to show the connecting overlay.
8. Only after the networking layer verifies the authoritative server response, selected character ownership, and spawn authorization, call `CompleteAuthorizedSpawn(position, rotation)` using the server-provided spawn transform.
9. If the server rejects the request, call `HandleSpawnRejected()`.

## Security and implementation boundaries
- Never call `CompleteAuthorizedSpawn` merely because a local button was pressed or a client-side flag says the player is authorized.
- This component does not connect to a server, validate signatures, load a map, or implement multiplayer replication.
- `LegacySession.EnterWorld()` is local navigation state. The server remains authoritative.
- The player prefab, camera rig, HUD canvas, and scene references must be assigned in Unity and tested on device.
- The spawn position and rotation must come from the server response, not from untrusted client preferences.
