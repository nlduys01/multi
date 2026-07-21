# Plan — Feature 001: Customer Notification Preferences

Produced by the **Planning Agent** from `specification.md`,
`architecture.md`, and `contracts.md`. This is the enterprise-level plan;
per-repository execution detail lives in `tasks/*.md` and the machine
handoff contract `work-items.yaml`.

## Sequencing

Contracts must exist before either producer or consumer can be built
independently, so work is sequenced to unblock parallel development as
early as possible:

```
Phase 1 (parallel, unblocked by contracts.md alone)
  CustomerApi:            API-001, API-002, API-003
  NotificationService:    NOTIF-001 (build against contract, mock CustomerApi)

Phase 2 (needs CustomerApi endpoint deployed to a shared test env)
  CustomerPortal:         PORTAL-001, PORTAL-002
  NotificationService:    NOTIF-002 (integration test against real CustomerApi)

Phase 3
  Integration Agent validates Portal → API → Event → NotificationService end to end
  Security Agent reviews auth on the new endpoint + PII in audit log
  QA Agent runs regression + E2E

Phase 4
  Release Agent produces phased rollout (see rollout notes below)
```

## Repository Task Summary

| Repository | Tasks | Depends on |
|---|---|---|
| CustomerApi | 3 (API-001..003) | contracts.md |
| NotificationService | 2 (NOTIF-001..002) | contracts.md; NOTIF-002 also needs CustomerApi deployed |
| CustomerPortal | 2 (PORTAL-001..002) | CustomerApi endpoint available in test env |

Full detail: `tasks/api-tasks.md`, `tasks/notification-tasks.md`,
`tasks/portal-tasks.md`. Machine-readable summary for orchestration:
`work-items.yaml`.

## Rollout Notes (expanded by Release Agent later into `release-plan.md`)
1. Deploy `CustomerApi` change behind a feature flag (endpoint exists but
   unlinked from Portal).
2. Deploy `NotificationService` change (safe no-op until preferences are
   ever set to non-default).
3. Deploy `CustomerPortal` page behind the same feature flag.
4. Enable feature flag for internal test cohort, then general rollout.
5. Monitor audit log volume and notification suppression rate for 1 week.

## Approval
This plan requires human sign-off before any Developer Agent is launched.
See `traceability.md` for the approval record.
