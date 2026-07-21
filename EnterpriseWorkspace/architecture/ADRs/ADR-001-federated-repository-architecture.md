# ADR-001: Federated Repository Architecture for Cross-Repo Agentic SDLC

## Status
Accepted

## Context
We need multiple AI coding agents (GitHub Copilot and similar tools) to
plan and implement features that span several independently-deployable
.NET solutions (`CustomerPortal`, `CustomerApi`, `NotificationService`,
and future solutions). We considered three options:

1. **Monorepo** — all code and specs in one repository.
2. **Fully independent repositories** — no coordinating repository at all.
3. **Federated repositories** — a small number of coordinating repositories
   (`enterprise-features`, `agent-framework`, `architecture`) plus
   independent solution repositories, opened together via a multi-root
   VS Code workspace.

## Decision
We adopt option 3, the Federated Repository Architecture.

## Consequences
- Enterprise-level agents (Requirements, Architect, Planning) operate in
  `enterprise-features` and `architecture`, with visibility across all
  solutions, but write no production code.
- Solution-level Developer Agents operate strictly within one solution
  repository at a time, scoped by the `work-items.yaml` handoff contract
  produced by the Planning Agent.
- Each solution repository keeps independent versioning, branching, and
  CI/CD.
- Agent runtime/working-memory state (`.agent-runtime/`) is excluded from
  every repository via `.gitignore`; only durable artifacts (specs,
  architecture, contracts, plans, tasks, code, tests, docs) are committed.
- Cross-repository changes remain traceable end-to-end via
  `traceability.md` in each feature folder.
