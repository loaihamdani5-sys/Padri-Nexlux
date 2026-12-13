# Third-person camera setup

## Improvements
- Mobile look input ignores touches that begin over Unity UI when an EventSystem is present.
- A configurable sphere cast pulls the camera closer when geometry blocks the view.
- Camera target can be assigned at runtime with `SetTarget`.
- `SetLookAngles` allows a spawn or character setup system to initialize orbit angles.

## Unity setup
1. Attach `ThirdPersonCamera` to the gameplay camera.
2. Assign the spawned player transform as Target (or call `SetTarget` after spawn).
3. Configure Offset, Look Height, pitch limits, and follow sharpness.
4. Keep camera collision layers limited to world geometry; exclude the player layer to avoid the camera colliding with the character.
5. Ensure an EventSystem is present if `Ignore Touches Over UI` is enabled.
6. Verify all right-side UI controls are excluded from look gestures on a real Android device.

## Notes
Camera collision is a local presentation feature, not a gameplay authority. Mobile gesture behavior must be tested on-device. The editor mouse path does not reproduce multitouch.
