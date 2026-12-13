# LEGACY RP MOBILE — Criminal Organizations System

## Initial criminal organizations

| Organization | Stable ID | Tag | Identity |
|---|---|---|---|
| Los Diablos | `legacy_gang_los_diablos` | DIABLOS | Yellow `#FFC70A` |
| Cobra Kai | `legacy_gang_cobra_kai` | COBRA | Green `#20B84B` |
| Santos Cartel | `legacy_gang_santos_cartel` | SANTOS | Red `#DC1728` |

## Included client-side structure

- Dedicated criminal organization catalog and lookup by stable ID.
- Gang-only filtering; player-created families are not treated as criminal gangs.
- Default rank templates: Member, Enforcer, Underboss and Boss.
- Rank permission templates for invitations, roster management, treasury, stash, garage, territories, wars, alliances and audit visibility.
- Request facade for invitations, member removal/promotion/demotion, treasury deposits/withdrawals, stash, garage, territory actions, wars, alliances and leaving an organization.
- Client-side request rejection for unknown organization IDs and invalid targets/amounts.

## Unity files

- `Assets/Scripts/Organizations/LegacyCriminalOrganizationSystem.cs`
- `Assets/Scripts/Organizations/LegacyOrganizationSystem.cs`

Add both components to the same persistent game-services object, or assign the `LegacyOrganizationSystem` reference in the Inspector. Connect its `ActionRequested` event to the authenticated networking adapter. Use backend-provided organization snapshots to populate the UI.

## Important implementation boundary

These files define Unity-side catalog data and request contracts only. They do not create a live gang server, persist members or balances, authorize ranks, open a real stash/garage, capture territory, or resolve wars. The trusted backend must authenticate every request, enforce permissions and balances, validate state transitions, and write immutable audit records. The rank templates in the client are presentation defaults, never a security boundary.

No Unity Editor compile or Android build has been run for this commit.