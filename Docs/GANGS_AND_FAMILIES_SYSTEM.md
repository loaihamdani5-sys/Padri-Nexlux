# LEGACY RP MOBILE — Gang & Family Organization System

## Organization types
- **Gang**: criminal organizations such as Los Diablos, Cobra Kai and Santos Cartel.
- **Family**: player-created social/family groups with their own identity, ranks and roster. A family is not automatically a criminal gang.

## Planned organization features
- Organization profile: name, tag, description, logo, color and member limit.
- Roster: online/offline members, join date, contribution and rank.
- Custom ordered ranks with explicit permissions.
- Invitations, acceptance/decline, promotion, demotion, removal and ownership transfer.
- Shared treasury with deposit/withdraw requests and an audit ledger.
- Shared stash and vehicle garage access requests.
- Territories, reputation, levels, rivalries, wars and alliances for gangs.
- Family page, family membership and family permissions; optional alliance/social links.
- Staff review for creation, renaming, logo and disband requests.
- Audit history for membership, rank, treasury, war and ownership changes.

## Initial LEGACY criminal organizations
- Los Diablos — yellow.
- Cobra Kai — green.
- Santos Cartel — red.

Families are player-created and receive their own approved name, tag and color. Do not silently classify a family as a gang.

## Added file
`Assets/Scripts/Organizations/LegacyOrganizationSystem.cs`

This is a Unity client-side request/snapshot contract. It can display authoritative organization snapshots and emit requests for a backend/network adapter. It does **not** create real organizations, save members, move money, grant ranks, capture territories or start wars on its own.

## Required backend contract
The backend must authenticate the account and character, verify organization membership and rank permissions, enforce member limits and treasury balances, prevent self-promotion/owner lockout, validate target IDs and amounts, rate-limit requests, and write immutable audit records. Never trust client-side permissions, balance, owner ID, rank, territory state or war results.

## Unity wiring
1. Add `LegacyOrganizationSystem` to a persistent game services object.
2. Set the local character ID only after the backend confirms the selected character.
3. Subscribe the network adapter to `ActionRequested` and send each request to the authenticated backend.
4. Pass only backend-verified organization snapshots to `ApplyAuthoritativeSnapshot`.
5. Build separate UI tabs for Gangs and Families, plus Overview, Members, Ranks, Treasury, Properties, Territory/War (gangs), Alliances and Audit Log.
6. Do not show actions unless the server-provided permissions allow them; the backend must still enforce permissions independently.

## Reference research
- QBCore qb-management: https://github.com/QBCore-FiveM/qb-management (GPL-3.0; job/gang management reference).
- tomic_territories: https://github.com/tomiichx/tomic_territories (GPL-3.0; territory control reference).
- XS-CriminalTablet: https://github.com/XyraL/XS-CriminalTablet (QBox/QBCore criminal tablet reference; inspect its current license before reuse).
