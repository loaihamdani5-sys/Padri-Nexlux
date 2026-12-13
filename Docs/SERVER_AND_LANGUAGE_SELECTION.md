# Server and interface-language selection

## Component
`LegacyRP.UI.LegacyServerSelectionController`

This component provides two independent TMP dropdowns:
- **Game server:** Arabic, Turkish, English. Values come from `LegacyServerCatalog.AvailableServers`.
- **Interface language:** Arabic, Turkish, English. Changing this calls `LegacyLocalizationService.SetLanguage` when the localization service exists.

## Unity setup
1. Add a GameObject named `ServerSelectionController` to the server-selection canvas.
2. Attach `LegacyServerSelectionController`.
3. Create two TextMeshPro dropdowns and assign them to `Server Dropdown` and `Language Dropdown`.
4. Create a confirm Button and optional TMP status labels, then assign the fields.
5. After the authentication layer has successfully authenticated the account, call `Initialize(activeSession)` on this component.
6. Subscribe to `ServerConfirmed` to request a server connection through the backend/network layer. Do not treat this event as proof that a server is online or that access is authorized.
7. Subscribe to `InterfaceLanguageChanged` if other UI systems need to refresh.

## Important boundaries
- Server choice and UI language are separate settings; changing one never changes the other.
- The controller does not authenticate accounts, discover live servers, or connect to multiplayer.
- `LegacySession.SelectServer` validates the local flow state and catalog membership only. The server must independently validate account access and availability.
- Arabic right-to-left shaping and glyph support still require a compatible TMP font and text-shaping solution.
- Assigning the TMP references and testing all three languages in the Unity Editor are still required.
