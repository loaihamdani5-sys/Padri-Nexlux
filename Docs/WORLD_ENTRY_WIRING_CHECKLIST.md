# LEGACY RP MOBILE — World Entry Wiring Checklist

This checklist describes the Unity Inspector references required by
`LegacyWorldEntryController`. The controller coordinates local presentation;
it does not authenticate a player, connect to a server, or provide multiplayer.

## Required references

On the GameObject containing `LegacyWorldEntryController`, assign:

- **Session** — the active `LegacySession` component.
- **Player Root** — the local player root GameObject.
- **Player Controller** — the `ThirdPersonController` on the player.
- **Character Controller** — the player's `CharacterController`.
- **Gameplay Camera** — the `ThirdPersonCamera` component.
- **Mobile Input Bridge** — the `MobilePlayerInputBridge` that reads the movement joystick.
- **Gameplay Camera Root** — the camera rig GameObject to enable after spawn.
- **Gameplay HUD Root** — the gameplay HUD GameObject.
- **Character Selection Root** — the character selection screen root.
- **Connecting Overlay** — the connecting/loading overlay.

## Spawn sequence

1. Complete character selection and move the session to
   `LegacyFlowState.CharacterSelected`.
2. Call `BeginSpawnRequest()` while the networking client requests a spawn.
3. Validate the server response and selected-character ownership in the
   networking/backend layer. Never trust a client-provided spawn position.
4. Call `CompleteAuthorizedSpawn(position, rotation)` with the accepted
   server spawn transform.
5. World entry assigns the player as the camera target, gives the player
   controller the gameplay camera transform, assigns the player to the mobile
   input bridge, then enables gameplay camera and HUD.
6. If the server rejects the request, call `HandleSpawnRejected()`.

## Important setup notes

- The `ThirdPersonCamera` component should be on the active camera transform
  (or the transform whose forward direction should drive player movement).
- Set the camera collision layer mask to exclude the local player's layer,
  otherwise its sphere cast may collide with the player capsule.
- Keep the player root inactive before authorized spawn. The controller is
  disabled during the selection flow.
- Ensure the mobile input bridge references the movement joystick. Sprint
  buttons should call `SetSprint(true)` on pointer down and
  `SetSprint(false)` on pointer up/cancel.
- The player controller and camera use local input only. Position, identity,
  permissions, and spawn authorization must be validated and replicated by
  trusted server/network code.

## Verification status

The wiring code has been committed, but it has not yet been opened, compiled,
or play-tested in the Unity Editor. Inspector assignment and Android multi-touch
testing remain required.
