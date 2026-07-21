# Notification Preferences API

`GET/PUT /api/customers/{customerId}/notification-preferences`

See the authoritative contract at
`../../../enterprise-features/features/feature-001-customer-notification-preferences/contracts.md`.
This file is the Documentation Agent's human-facing summary, generated
after the feature shipped.

| Method | Path | Notes |
|---|---|---|
| GET | `/api/customers/{customerId}/notification-preferences` | Returns current Email/SMS/Push flags |
| PUT | `/api/customers/{customerId}/notification-preferences` | Updates flags; publishes `customer.preference-changed.v1` |
