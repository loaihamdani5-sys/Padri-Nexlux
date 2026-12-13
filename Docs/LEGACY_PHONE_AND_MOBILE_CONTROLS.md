# LEGACY RP MOBILE — Phone & Mobile Controls

## Direction
The phone uses a bespoke LEGACY visual identity: matte black surfaces, crimson accents, metallic silver details, compact typography and clear touch targets. Do not copy another game's artwork, logos or exact screen layouts.

A useful FiveM reference is **Sky Phone**: https://github.com/sky-systems/sky_phone
It demonstrates a broad RP phone feature set (calls, messages, contacts, banking, garage, housing, services, news, marketplace, maps, camera and gallery). It is a FiveM resource, not a Unity package; its Lua/NUI/server integration cannot be dropped into this Unity Android client. Use it only as a feature reference and verify its license before reusing any code or assets.

## Added Unity files
- `Assets/Scripts/UI/LegacyMobilePhoneController.cs`: phone open/close, home/app panel navigation, back behavior and gameplay-input lock while the phone is open.
- `Assets/Scripts/UI/LegacyMobileActionButton.cs`: multitouch press/release events for sprint, jump, crouch, attack, aim, interaction, reload and vehicle controls.
- Existing `MobileJoystick.cs` and `MobilePlayerInputBridge.cs`: movement joystick and sprint input.

## Unity Inspector wiring
1. Create a Canvas in Landscape mode and a phone root panel. Give it a black background, crimson header/accent and silver icons/text.
2. Add a home panel with app icons. Create separate panel GameObjects for Contacts, Messages, Calls, Bank, Wallet, Map, Garage, Jobs, Services, Market, News, Camera, Gallery and Settings.
3. Add `LegacyMobilePhoneController` to a UI manager. Assign Phone Root, Home Panel, App Title, Input Bridge and each app panel entry.
4. Connect the HUD phone button to `OpenPhone` (or `TogglePhone`). Connect the close button to `ClosePhone`, the back button to `Back`, and each home icon to its matching Open... method.
5. Add `LegacyMobileActionButton` to each touch button. Set its action and assign the input bridge/life controller. Subscribe gameplay handlers to Pressed/Released for actions other than sprint.
6. Ensure each gameplay button uses a raycastable Graphic and the Canvas has a GraphicRaycaster and EventSystem with the Input System UI module or Standalone Input Module appropriate to the project.

## App and server integration status
The controller only navigates UI panels. Calls, SMS, banking, wallet transactions, GPS routing, garage spawning, camera capture, social accounts, marketplace, push notifications and cloud persistence are NOT implemented by these UI scripts. They require authenticated backend endpoints and server-authoritative validation. Never trust client-supplied cash, phone numbers, player identity or transaction results.

## Mobile input notes
- Use separate pointer IDs so the joystick, camera and action buttons can be held simultaneously.
- Keep touch targets large and away from Android system gesture edges.
- Test on device for multi-touch, safe areas, orientation and frame-time.
- Existing joystick and camera components still need scene-level wiring and Android device testing.
