# Roadmaps

Longer-term, multi-feature roadmaps that give the Planning Agent enough
forward context to avoid designing feature-001 in a way that blocks
feature-002.

## Notifications Domain Roadmap (excerpt)

1. **Feature 001 — Customer Notification Preferences** (this demo) — per
   channel opt-in/out.
2. **Feature 002 — Per-notification-type granularity** (future) — e.g.
   "SMS for billing only, Email for everything". Builds directly on the
   `NotificationPreference` entity and `PreferenceChannelRouter` introduced
   in Feature 001; the Architect Agent for Feature 002 should treat those
   as an existing contract to extend, not replace.
3. **Feature 003 — In-app notification channel** (future) — adds a fourth
   channel; the contract in `contracts.md` was intentionally designed as
   an open set of boolean flags to make this additive rather than
   breaking.
