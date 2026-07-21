# Preference-Aware Notification Dispatch

`NotificationService` now consults the customer's notification preference
(sourced from `CustomerApi` via the `customer.preference-changed.v1` event,
cached for 5 minutes) before dispatching on any channel. See
`../../../enterprise-features/features/feature-001-customer-notification-preferences/contracts.md`
for the authoritative event schema.
