# Enterprise System Map

## Systems / Repositories

| System | Repository | Owns | Deploys independently |
|---|---|---|---|
| CustomerPortal | `solutions/CustomerPortal` | Customer-facing web UI | Yes |
| CustomerApi | `solutions/CustomerApi` | Customer aggregate, identity, preferences, billing | Yes |
| NotificationService | `solutions/NotificationService` | Outbound Email/SMS/Push dispatch | Yes |
| Reporting *(referenced, not built in this demo)* | `solutions/Reporting` | Analytics/BI feeds | Yes |

## Compliance
Any system that stores or transmits customer PII (all of the above) must:
- Log all changes to PII or PII-adjacent preferences with actor + timestamp
  (see Feature 001's audit requirement, acceptance criterion 6).
- Never send PII to a channel the customer has not consented to.

## How this file is used
The Architect Agent for every feature is required to read this file before
producing `architecture.md`, so that a feature touching, say,
`NotificationService`, is designed consistently with how `CustomerPortal`
and `CustomerApi` already integrate with it — rather than each feature
reinventing the integration pattern.
