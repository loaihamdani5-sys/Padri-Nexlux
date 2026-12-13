# Mobile movement input integration

## Components
- `MobileJoystick`: reads a pointer drag and exposes a normalized `Vector2`.
- `MobilePlayerInputBridge`: transfers joystick and sprint-hold values to `ThirdPersonController`.
- `MobileHoldButton`: forwards pointer-down/up/exit to the sprint bridge.

## Unity wiring
1. Add an EventSystem to the scene and ensure the Canvas has a GraphicRaycaster.
2. Create a joystick background with a child handle. Attach `MobileJoystick` to the background and assign the RectTransforms if auto-discovery is not suitable.
3. Add `MobilePlayerInputBridge` to an active scene object. Assign the joystick and player controller.
4. Attach `MobileHoldButton` to the sprint UI element and assign the bridge.
5. Ensure the gameplay Canvas and input bridge become active only when the player enters the world.
6. When a player prefab is spawned dynamically, call `SetPlayer(spawnedPlayerController)` on the bridge.

## Safety and current limits
- Input resets when the joystick or bridge is disabled, preventing a stuck movement/sprint state after UI transitions.
- This is local input collection only. It does not implement server-authoritative movement, anti-cheat, or multiplayer synchronization.
- The current third-person controller has no jump action. Add a separate, tested jump mechanic only if it is part of the approved gameplay design.
- Test multitouch movement and sprint on the target Android device; editor mouse behavior is not a substitute for device testing.
