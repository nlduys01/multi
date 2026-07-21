# Architecture — Feature 001: Customer Notification Preferences

Produced by the **Architect Agent** from `specification.md` plus enterprise
context in `../../../architecture/system-map.md` and
`architecture-principles.md` (see `agent-framework` / `architecture` repos).

## Impacted Systems

```
CustomerPortal ──(HTTPS)──▶ CustomerApi ──(publishes PreferenceChanged)──▶ EventBus
                                                                              │
                                                                              ▼
                                                                    NotificationService
                                                                    (subscribes, caches
                                                                     preference, filters
                                                                     channel before send)
```

## Design Decisions

1. **Preferences owned by `CustomerApi`.** It already owns the Customer
   aggregate; adding a `NotificationPreference` sub-resource avoids a new
   service and a new source of truth.
2. **Push via event, not polling.** `CustomerApi` publishes a
   `PreferenceChanged` event on the existing event bus so
   `NotificationService` never has to poll for changes — consistent with
   `architecture/architecture-principles.md` ("prefer eventing over
   polling for cross-service state sync").
3. **Local cache with 5-minute TTL** in `NotificationService` to meet
   acceptance criterion 5 without a synchronous call per notification.
4. **No new repository.** All three impacted systems already have
   dedicated repositories; feature is delivered as changes within existing
   solution boundaries — no new deployable unit required.

## Component Changes

| Repository | Component | Change |
|---|---|---|
| CustomerPortal | `PreferencesPage` | New page; calls `GET/PUT /api/customers/{id}/notification-preferences` |
| CustomerApi | `PreferencesController` | New controller implementing the contract in `contracts.md` |
| CustomerApi | `NotificationPreference` entity + migration | New persistence table |
| CustomerApi | Event publisher | Publish `PreferenceChanged` on save |
| NotificationService | `PreferenceChannelRouter` | Subscribes to `PreferenceChanged`, caches per-customer preference, filters channel before dispatch |

## Non-Functional Requirements
- Preference reads must be < 50ms p95 (in-memory cache in
  `NotificationService`, DB index on `CustomerId` in `CustomerApi`).
- Audit log entries are immutable and retained per existing compliance
  policy (see `architecture/system-map.md` § Compliance).

## Risks / Open Questions
- What happens to in-flight notification jobs already queued before a
  preference change lands? Resolved: `NotificationService` re-checks
  preference at send time, not at enqueue time (see `contracts.md`).
