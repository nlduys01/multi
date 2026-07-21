# NotificationService Tasks — Feature 001

Target Repository: `solutions/NotificationService`

## NOTIF-001 — Consume PreferenceChanged + cache
Subscribe to `customer.preference-changed.v1`, maintain a 5-minute-TTL
in-memory cache of `{customerId -> {email, sms, push}}`.
Dependencies: none (can be built against the contract with a mocked
publisher).
Status: Done (see
`solutions/NotificationService/src/PreferenceChannelRouter.cs`).

## NOTIF-002 — Filter channel at send time
Before dispatching any notification, consult the cache (fallback:
synchronous GET to CustomerApi, circuit-broken, default-safe on timeout)
and skip disabled channels.
Dependencies: NOTIF-001; integration testing requires CustomerApi's
endpoint (API-001) deployed to a shared test environment.
Status: Done (see
`solutions/NotificationService/src/PreferenceChannelRouter.cs`,
`ShouldSend` method).
