# Player overhead nameplate

## Component
`LegacyRP.Player.LegacyOverheadNameplate`

Displays a player name, optional role label, and optional faction label above a character.

## Visual rules
- Standard player: white name.
- VIP: emerald-green name.
- Ultimate: distinct pale premium name with bold uppercase styling.
- Staff and project-owner roles: red name and red role label.
- Los Diablos: yellow faction label.
- Cobra Kai: green faction label.
- Santos Cartel: red faction label.
- Civil organizations use white faction labels by default.

## Unity setup
1. Add a World Space Canvas or suitable world-space text hierarchy above the character.
2. Add this component to the nameplate root.
3. Assign player-name, role, and faction TMP_Text references.
4. Position the nameplate above the character head and set an appropriate scale.
5. After receiving a validated player identity snapshot from the server, call `ApplyServerIdentity(name, role, faction)`.
6. For remote players, assign the active gameplay camera transform to avoid repeated Camera.main lookup.

## Security
This component is presentation only. Never infer permissions from the displayed role, name color, faction, or client-side values. The server must authorize all staff commands and organization actions independently.
