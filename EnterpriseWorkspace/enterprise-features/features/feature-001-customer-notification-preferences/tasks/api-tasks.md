# CustomerApi Tasks — Feature 001

Target Repository: `solutions/CustomerApi`

## API-001 — Create preference endpoint
Create `GET/PUT /api/customers/{customerId}/notification-preferences` per
`../contracts.md`.
Dependencies: none (contracts.md is sufficient to start).
Status: Done (see `solutions/CustomerApi/src/PreferencesController.cs`).

## API-002 — Add preference persistence
Add `NotificationPreference` entity + EF migration, default
Email=true/SMS=true/Push=false for existing customers.
Dependencies: API-001.
Status: Done (see `solutions/CustomerApi/src/NotificationPreference.cs`).

## API-003 — Publish PreferenceChanged event
Publish `customer.preference-changed.v1` on every successful `PUT`, per
event schema in `../contracts.md`.
Dependencies: API-002.
Status: Done (see `solutions/CustomerApi/src/PreferencesController.cs`,
`PublishPreferenceChanged` method).
