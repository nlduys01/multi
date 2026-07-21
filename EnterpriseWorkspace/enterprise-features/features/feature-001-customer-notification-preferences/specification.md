# Feature 001 — Customer Notification Preferences

## Feature
Allow customers to choose their preferred notification channel(s): Email,
SMS, Push.

## Goal
Give customers self-service control over how they are contacted, reducing
unwanted notifications and support tickets about "too many texts" /
"missed emails".

## Background
Currently all customers receive Email + SMS for every notification event
(order updates, billing, marketing). There is no way for a customer to opt
out of a specific channel without unsubscribing entirely.

## User Stories

- As a customer, I want to open a "Notification Preferences" page in the
  portal so that I can choose which channels I receive notifications on.
- As a customer, I want my preference to take effect immediately for all
  future notifications.
- As a support agent, I want to see a customer's current preferences so I
  can explain why they did/didn't receive a message.
- As a compliance officer, I want preference changes to be auditable.

## Acceptance Criteria

1. Customer can view current preferences (default: Email + SMS enabled,
   Push disabled) in `CustomerPortal`.
2. Customer can toggle Email / SMS / Push independently and save.
3. `CustomerApi` persists preferences per customer and exposes them via a
   versioned REST endpoint.
4. `NotificationService` reads the current preference before dispatching
   any notification and skips disabled channels.
5. Disabling a channel takes effect within 5 minutes (cache TTL) for
   in-flight notification jobs.
6. All preference changes are logged with customer id, old value, new
   value, timestamp, and actor (self-service vs support-assisted).
7. No channel can be silently force-enabled for marketing without explicit
   consent (ties into existing consent/PII rules in
   `../../../../architecture/system-map.md`).

## Out of Scope
- Per-notification-type granularity (e.g., "SMS for billing only") — future
  feature.
- In-app notification channel — future feature.

## Impacted Repositories (initial assessment, confirmed in architecture.md)

- `CustomerPortal` — new preferences page/UI
- `CustomerApi` — new preference storage + endpoint
- `NotificationService` — must consult preference before send

## Dependencies
- Requires existing Customer Identity service (already available via
  `CustomerApi`).
- Requires existing event bus between `CustomerApi` and
  `NotificationService` (see `architecture/dependency-graph.md`).
