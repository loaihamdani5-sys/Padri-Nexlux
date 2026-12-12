# Unity scene setup

This is code-first scaffolding. The repository does not yet contain the production art or completed scenes.

## Bootstrap scene
1. Create a scene named Bootstrap.
2. Create an empty object named GameBootstrap and attach GameBootstrap.cs.
3. Create a directional light and attach DayNightCycle.cs to a separate WorldClock object. Assign the light and configure the ambient gradient.
4. Create an empty object named Peninsula and attach PeninsulaWorldGenerator.cs. Assign original licensed land and water materials. The generated mesh is a greybox terrain starting point, not a finished city map.
5. Create a Player capsule with CharacterController and ThirdPersonController.cs.
6. Create a Main Camera and attach ThirdPersonCamera.cs. Assign the player transform as target and set the player controller camera transform.
7. Add a Canvas in landscape mode, create a joystick background and handle, attach MobileJoystick.cs, and feed its Value into the player controller from a small UI bridge script.
8. Build and profile on the target Android device before adding high-cost shaders, shadows, crowds or traffic.

## Required production art
Import properly licensed original assets for the city skyline, roads, buildings, interiors, player bodies, clothing, animations, vehicles, police/army/emergency vehicles, UI icons, audio and loading artwork. Do not copy GTA assets or maps.
