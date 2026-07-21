# CustomerApi

Independently deployable .NET solution owning the Customer aggregate,
identity, and (as of Feature 001) notification preferences.

- `src/` — implementation
- `tests/` — unit/integration tests
- `docs/` — API documentation, kept in sync by the Documentation Agent

This repository only ever receives implementation tasks scoped to itself,
dispatched via `enterprise-features/features/<feature>/work-items.yaml`.
It never receives the whole enterprise workspace as editable context.

See `src/PreferencesController.cs` and `src/NotificationPreference.cs` for
the Feature 001 implementation (tasks API-001..003 in
`enterprise-features/features/feature-001-customer-notification-preferences/tasks/api-tasks.md`).
