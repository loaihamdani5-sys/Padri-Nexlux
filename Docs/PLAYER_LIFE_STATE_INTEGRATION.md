# Player life state integration

## Components
- Add `LegacyPlayerLifeController` to the local player or a persistent gameplay object.
- Assign the local `ThirdPersonController` and `MobilePlayerInputBridge`.
- Assign the component to `LegacyHudSnapshotReceiver.lifeController`.
- Keep the receiver active while the local character is in the world.

## Authoritative flow
1. The authenticated networking adapter validates the server message and confirms it belongs to the selected local character.
2. It passes the monotonically increasing server sequence and `LegacyPlayerHudSnapshot` to `LegacyHudSnapshotReceiver.Receive`.
3. Accepted snapshots update the HUD and life controller. Duplicate or older sequence numbers are rejected.
4. When health reaches the configured death threshold, local movement is disabled and the `LifeStateChanged` event fires.
5. A death-screen button may call `RequestRespawn()`. Subscribe to `RespawnRequested` and send a request through the authenticated backend adapter.
6. Re-enable movement only after a fresh, authenticated server snapshot or authoritative spawn response confirms the character is alive.

## Important
- This is client-side presentation and input gating, not a death/respawn server implementation.
- Never set health to 100 or move the character to a spawn point in response to the local button alone.
- The backend must validate respawn eligibility, cooldowns, location, and character ownership.
- Wire a localized death overlay to `LifeStateChanged`; no overlay or backend transport is created by this component.
- Test death, duplicate snapshots, reconnect, scene changes, and server-approved respawn in Unity before release.
