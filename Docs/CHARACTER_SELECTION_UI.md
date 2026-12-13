# Character selection UI

## Component
`LegacyRP.UI.LegacyCharacterSelectionController`

The controller displays character profiles passed into `Initialize` by the account/backend layer. It creates a `LegacyCharacterProfile` and calls `LegacySession.SelectCharacter` after the player confirms.

## Unity setup
1. Add the component to the character-selection Canvas.
2. Assign a TMP_Dropdown, a confirm Button, and optional detail/status TMP_Text fields.
3. After successful authentication and server selection, request the account's character list from the backend.
4. Convert the verified response to `CharacterOption` entries and call `Initialize(activeSession, profiles)`.
5. Subscribe to `CharacterConfirmed` to move to the next client screen or request the authoritative spawn/character session from the backend.

## Security and current limitations
- The character list must come from a trusted backend response. Do not treat Inspector data or client-side selection as proof of ownership.
- The controller does not create characters, save them, customize appearance, or spawn a player.
- `LegacySession.SelectCharacter` is local flow state only. The backend must revalidate account ownership and server membership.
- The gender label follows the selected interface language (Arabic, Turkish, or English).
- The UI still needs to be assembled and tested in the Unity Editor.
