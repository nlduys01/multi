# EnterpriseWorkspace — Federated Multi-Repo Agentic SDLC Demo

This folder is a working demonstration of how GitHub Copilot (or any agentic
coding assistant) can **plan a change that spans multiple repositories** and
then **delegate the implementation to repository-specific agents**, while
keeping enterprise knowledge in Git and disposable agent "thinking" out of Git.

It implements the **Federated Repository Architecture** described in
`../instructions.txt`, condensed into a single workspace so the whole flow can
be explored and demoed locally.

## Why federated, not a monorepo and not fully independent repos

| Model | Problem |
|---|---|
| Monorepo | Couples independent deployables; hard to give an agent a "safe" boundary; huge blast radius per change |
| Fully independent repos | No shared source of truth for cross-cutting features; no enterprise-level architecture agent has anywhere to work |
| **Federated (this demo)** | One coordinating repo (`enterprise-features`) owns specs/plans; each solution repo owns its own code, tests, CI/CD, versioning |

## Repositories in this workspace

Each top-level folder below is its own **independent Git repository** (run
`git init` inside each if you want real, separate history):

```
EnterpriseWorkspace/
├── enterprise-features/     # System of record: specs, architecture, contracts, plans, tasks (NO production code)
├── agent-framework/         # Reusable agent definitions, skills, workflows shared by every feature
├── architecture/            # Enterprise-wide system map, dependency graph, ADRs (mandatory context for planning)
├── solutions/
│   ├── CustomerPortal/       # Independently deployable .NET solution (+ .github/copilot-instructions.md)
│   ├── CustomerApi/          # Independently deployable .NET solution (+ .github/copilot-instructions.md)
│   └── NotificationService/  # Independently deployable .NET solution (+ .github/copilot-instructions.md)
├── .agent-runtime/           # Agent "brain": sessions, scratchpads, memory, checkpoints — NEVER committed
├── enterprise.code-workspace # Opens all repos together as one logical workspace in VS Code
└── README.md                 # This file
```

`.agent-runtime/` is intentionally excluded from every repo via `.gitignore`
(see `enterprise-features/.gitignore`, `agent-framework/.gitignore`,
`architecture/.gitignore`, and each solution's `.gitignore`). It is the
agentic equivalent of `bin/`, `obj/`, `node_modules/` — runtime state, not
source.

## Opening everything together

Open `enterprise.code-workspace` in VS Code. All six repositories load as one
multi-root workspace: Copilot can read across all of them for planning, while
Git still treats them as fully separate repositories with independent
history, branches, and CI/CD.

## Worked example included in this demo

A concrete cross-repo feature is carried all the way through the pipeline so
you can see every artifact it produces:

**Feature 001 — Customer Notification Preferences**
Customers should be able to choose Email / SMS / Push for notifications.
This touches three repositories: `CustomerPortal` (UI), `CustomerApi`
(persistence + endpoint), `NotificationService` (delivery channel routing).

Walk the artifacts in this order to see the whole plan → delegate →
implement flow:

1. `enterprise-features/features/feature-001-customer-notification-preferences/specification.md`
2. `.../architecture.md` and `.../contracts.md`
3. `.../plan.md` and `.../tasks/*.md` (per-repository task breakdown)
4. `.../work-items.yaml` (machine-readable handoff contract)
5. `.../traceability.md` (feature → task → PR → deployment mapping)
6. `solutions/CustomerApi/src/PreferencesController.cs`,
   `solutions/CustomerPortal/src/PreferencesPage.md`,
   `solutions/NotificationService/src/PreferenceChannelRouter.cs`
   — the implementation each solution's Developer Agent produced, scoped
   strictly to that repository
7. `.agent-runtime/memory/feature-001/state.json` and
   `.agent-runtime/checkpoints/feature-001/checkpoint-1.json` — the
   disposable working memory that let the agents resume/coordinate, none of
   which is committed to any of the repos above

## How a cross-repository change is planned and implemented

See **`agent-framework/workflows/cross-repo-feature-workflow.md`** for the
full, detailed, step-by-step description (this is the core deliverable of
this demo). Short version:

```
Feature request
   ↓  Requirements Agent            (enterprise-features)
specification.md
   ↓  Architect Agent               (enterprise-features + architecture)
architecture.md, contracts.md
   ↓  Planning Agent                (enterprise-features)
plan.md, tasks/*.md, work-items.yaml   ← per-repo task lists, THE handoff artifact
   ↓  HUMAN REVIEW / APPROVAL       (required gate — nothing below runs without sign-off)
   ↓  Orchestrator fans out work_items.yaml per repository
   ├─ Developer Agent → CustomerPortal        (own branch, own PR, own CI)
   ├─ Developer Agent → CustomerApi           (own branch, own PR, own CI)
   └─ Developer Agent → NotificationService   (own branch, own PR, own CI)
   ↓  Test / Integration / Security / QA Agents validate across repos
   ↓  Release Agent produces phased rollout plan
   ↓  traceability.md updated: feature → task → PR → commit → deployment
```

Key rule: **the Planning Agent never writes code.** It only ever produces
`work-items.yaml`, which is the deterministic contract that tells an
orchestrator which Developer Agent to launch in which repository with which
scoped context. Each Developer Agent only ever sees its own solution
repository plus the approved specification/architecture/contracts — never
the whole enterprise.

## Why there's one Developer Agent, not one per solution

`agent-framework/agents/DeveloperAgent.md` defines the Developer Agent role
exactly once and applies it identically to any solution. Repo-specific
knowledge (build/test commands, conventions, PR expectations) instead lives
in each solution's own `solutions/<Repo>/.github/copilot-instructions.md`,
which GitHub Copilot loads automatically whenever an agent works in that
repository. A single Developer Agent run is the composition of the generic
role + that repo's own instructions + the branch/task scope from
`work-items.yaml`. See "Why no per-solution agent files" in
`DeveloperAgent.md` and the "How a Developer Agent is actually scoped to
one repository + branch" section of `cross-repo-feature-workflow.md` for
the full mechanics (working-directory boundary, branch checkout, and
repo-local instructions).
