# Network and security integration

The Unity client must connect to a dedicated authoritative game server. FiveNet remains the staff/admin web backend and is not the realtime game simulation server.

## Server-side authority
- Authentication, session revocation, account policy and character ownership.
- Server-side player movement, vehicle simulation and anti-cheat validation.
- Inventory, Legacy Coin ledger, VIP/Ultimate entitlements and purchases.
- Faction membership and permissions.
- Moderation actions and immutable punishment audit records.
- Project Owner and staff hierarchy. The client only displays role styling.

## Planned REST integration targets
- POST /api/v1/auth/register
- POST /api/v1/auth/login
- POST /api/v1/auth/refresh
- GET /api/v1/servers
- GET /api/v1/characters
- POST /api/v1/characters
- POST /api/v1/sessions
- GET /api/v1/player/profile

These are interface targets, not live endpoints. Confirm actual backend routes and schemas before wiring the client.

## Realtime integration
Deploy a dedicated authoritative multiplayer stack before production networking. Define versioned messages for player state, vehicles, chat, voice signaling and world events. Never trust client-supplied money, permissions, inventory, damage, or moderation decisions.
