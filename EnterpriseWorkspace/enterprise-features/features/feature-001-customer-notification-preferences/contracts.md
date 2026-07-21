# Contracts — Feature 001: Customer Notification Preferences

Produced by the **Architect Agent**. This is the binding interface contract
between repositories; Developer Agents in each solution implement against
this file and must not change its shape without re-running the Architect
Agent and re-approving.

## REST API — owned by `CustomerApi`

### `GET /api/customers/{customerId}/notification-preferences`

Response `200 OK`:
```json
{
  "customerId": "guid",
  "email": true,
  "sms": true,
  "push": false,
  "updatedAtUtc": "2026-01-01T00:00:00Z"
}
```

### `PUT /api/customers/{customerId}/notification-preferences`

Request:
```json
{
  "email": true,
  "sms": false,
  "push": true
}
```

Response `200 OK`: same shape as GET, echoing persisted values.
Response `409 Conflict`: if `customerId` does not exist.

## Event — published by `CustomerApi`, consumed by `NotificationService`

Topic: `customer.preference-changed.v1`

```json
{
  "eventId": "guid",
  "customerId": "guid",
  "email": true,
  "sms": false,
  "push": true,
  "changedAtUtc": "2026-01-01T00:00:00Z",
  "actor": "customer | support-agent"
}
```

Consumer contract (`NotificationService`):
- Must update local cache entry for `customerId` within the existing
  message-processing SLA.
- Cache entry TTL: 5 minutes, refreshed on every event.
- On cache miss, `NotificationService` falls back to calling
  `GET /api/customers/{customerId}/notification-preferences` synchronously
  (circuit-broken, default-safe = Email+SMS enabled, Push disabled on
  timeout).

## Versioning
Both the REST contract and the event schema are versioned (`v1`). Any
breaking change requires a `v2` and a documented migration window across
both consumer repositories — this is exactly the kind of change that must
originate here, in `enterprise-features`, not be made unilaterally inside a
single solution repository.
