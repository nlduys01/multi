# ADRs (enterprise-features)

Enterprise Architecture Decision Records that are specific to individual
features live here, indexed by the feature they were made for. Enterprise-
wide, cross-feature ADRs (e.g., "always use event bus over polling") live
in the `architecture` repository instead, since they apply to all future
features, not just one.

Example: `feature-001-customer-notification-preferences` did not require a
dedicated ADR — its design decisions were small enough to capture directly
in that feature's `architecture.md`. Larger/controversial decisions should
get their own `ADR-NNN-title.md` file here.
