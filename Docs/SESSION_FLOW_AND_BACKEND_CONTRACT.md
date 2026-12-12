# LEGACY RP MOBILE — Session Flow Contract

This document defines the client navigation contract. It is not a live authentication service.

## Required order

1. **SignedOut** — show login / registration UI.
2. **Authenticated** — entered only after a trusted backend confirms the account session.
3. **ServerSelected** — one of the approved servers: Arabic, Turkish, English.
4. **CharacterSelected** — a character returned by the selected server is selected.
5. **InWorld** — enter gameplay only after the server accepts the character and returns a valid spawn/session response.

## Client implementation

`Assets/Scripts/Core/LegacySession.cs` enforces the local transition order and rejects out-of-order calls. It intentionally stores no password, access token, or payment data.

## Production backend requirements

Before enabling production login:
- Use HTTPS and short-lived, revocable session credentials.
- Verify credentials and account status on the server; never trust a client-side boolean or display name.
- Enforce one-account-per-email and registration rules in the database.
- Return only servers that are actually online and accepting players.
- Load character ownership and character data from the selected server.
- Validate spawn authorization on the server before entering the world.
- Rate-limit login, registration, and recovery endpoints.
- Keep secrets and signing keys out of the Unity client.

## Important status

The session class is a client-side foundation. No production auth endpoint, database, live game server, character persistence, or multiplayer transport is connected by this commit. Do not present the flow as a working online login until those services are implemented and tested.
