# architecture

Enterprise architecture repository. Mandatory context for every Architect
Agent and Planning Agent run, regardless of which feature or repository is
involved. Prevents individual features from making locally-optimal
decisions that break enterprise-wide consistency.

Contains:
- `system-map.md` — high-level map of all systems/repositories and how
  they relate
- `dependency-graph.md` — which repository depends on which (and on which
  external infrastructure)
- `ADRs/` — enterprise-wide architecture decision records that apply
  across all features (as opposed to feature-specific ADRs, which live in
  `enterprise-features/ADRs/`)

No production code lives here either — this is knowledge, not
implementation.
