# enterprise-features

System-of-record repository for cross-cutting enterprise features.

**No production code lives here.** This repository only contains:

- `features/<feature-id>/` — one folder per enterprise feature:
  `specification.md`, `architecture.md`, `contracts.md`, `plan.md`,
  `tasks/*.md` (per-solution task breakdown), `work-items.yaml`
  (machine-readable handoff contract), `traceability.md`
- `ADRs/` — enterprise-wide architecture decision records
- `roadmaps/` — longer-term feature roadmaps

Enterprise-level agents (Requirements, Architect, Planning) operate here.
Once a plan is approved, `work-items.yaml` is the contract that dispatches
implementation tasks to the relevant solution repositories
(`../solutions/CustomerPortal`, `../solutions/CustomerApi`,
`../solutions/NotificationService`), where solution-scoped Developer Agents
take over.

See `../agent-framework/workflows/cross-repo-feature-workflow.md` for the
full process description.
