# Cross-Repository Feature Workflow

This is the detailed, step-by-step description of how a change that
affects more than one repository is **planned** and then **delegated for
implementation**, using the artifacts in this workspace as the running
example (Feature 001 — Customer Notification Preferences, which touches
`CustomerPortal`, `CustomerApi`, and `NotificationService`).

It also maps each step onto how a real Copilot session (e.g. GitHub
Copilot CLI, or Copilot Chat with multi-root workspace access) can
concretely execute it: a single top-level "orchestrator" agent session
performs the enterprise-level planning steps itself, then **delegates each
repository's implementation to a sub-agent scoped to that repository**
(analogous to launching one background coding agent per solution
repository, each given only that repository plus the approved
specification/contracts as context).

## Step 0 — Open the workspace

```
code enterprise.code-workspace
```

All six repositories (`enterprise-features`, `agent-framework`,
`architecture`, `CustomerPortal`, `CustomerApi`, `NotificationService`) are
now visible to the top-level Copilot session as one logical workspace,
while remaining separate Git repositories with independent history.

## Step 1 — Capture the feature request

A human creates the feature folder and a first-draft problem statement:

```
enterprise-features/features/feature-001-customer-notification-preferences/
```

with a short note: "Customers should be able to choose Email/SMS/Push."

## Step 2 — Requirements Agent

The orchestrator session, acting as the **Requirements Agent**
(`agent-framework/agents/RequirementsAgent.md`), reads:
- the raw request
- `architecture/system-map.md` (for consistent terminology/compliance
  rules)

...and produces:
- `enterprise-features/features/feature-001-.../specification.md`

This document alone is enough for a human Product Owner to confirm scope
before any architecture work starts.

## Step 3 — Architect Agent

Still in the orchestrator session, now acting as the **Architect Agent**
(`agent-framework/agents/ArchitectAgent.md`), it reads:
- `specification.md`
- `architecture/system-map.md`, `architecture/dependency-graph.md`,
  `architecture/ADRs/*`

...and produces:
- `architecture.md` — confirms the three impacted repositories and the
  component-level design in each
- `contracts.md` — the binding REST + event contract that lets
  `CustomerApi` and `NotificationService` be built independently and in
  parallel

**This is the critical seam.** Once `contracts.md` exists and is stable,
repository-scoped agents no longer need to talk to each other — they only
need to conform to the contract.

## Step 4 — Planning Agent

Acting as the **Planning Agent** (`agent-framework/agents/PlanningAgent.md`),
the orchestrator reads `specification.md` + `architecture.md` +
`contracts.md` + `architecture/dependency-graph.md`, and produces:
- `plan.md` — sequencing (what can run in parallel vs. what must wait)
- `tasks/api-tasks.md`, `tasks/portal-tasks.md`,
  `tasks/notification-tasks.md` — human-readable, per-repository task
  breakdowns
- `work-items.yaml` — the **machine-readable handoff contract**. This is
  the single artifact that a real orchestrator (this Copilot session, or a
  CI job) parses to know which repository to dispatch work to, on which
  branch, with which tasks, in which dependency order

The Planning Agent **never writes code** — this constraint is what keeps
the plan trustworthy as a review artifact independent of any particular
implementation attempt.

## Step 5 — Human review and approval (mandatory gate)

A Tech Lead reviews `specification.md`, `architecture.md`, `contracts.md`,
and `plan.md`, then sets:

```yaml
approved_by: <name>
approved_at: <timestamp>
```

in `work-items.yaml`. **Nothing in Step 6 onward may start before this
gate is satisfied.** This mirrors the instructions' emphasis that "the
key architectural principle is: Feature → Specification → Architecture →
Contracts → Plan → Tasks → Implementation", with a human checkpoint
between planning and implementation.

## Step 6 — Fan-out: one Developer Agent per repository

The orchestrator reads `work-items.yaml` and, for each key under
`solutions:`, dispatches a **Developer Agent**
(`agent-framework/agents/DeveloperAgent.md`) scoped to exactly one
repository:

```
work-items.yaml
   ├─ CustomerApi           → Developer Agent, repo=solutions/CustomerApi,          branch=feature/001-customer-api
   ├─ NotificationService   → Developer Agent, repo=solutions/NotificationService,  branch=feature/001-notification-service
   └─ CustomerPortal        → Developer Agent, repo=solutions/CustomerPortal,       branch=feature/001-customer-portal
```

In practice with this CLI, this is done by launching one sub-agent per
repository (e.g. via the `task` tool's `general-purpose` agent type, one
per solution, run in parallel), each given:
- the read-only context files listed in `work-items.yaml`'s
  `context_files:` (specification, architecture, contracts)
- write access scoped to a single solution repository only
- its own task list and branch name

Each Developer Agent:
1. Creates its feature branch.
2. Implements its tasks **in `depends_on` order** (e.g. `CustomerApi`
   implements API-001 → API-002 → API-003 in order, since each depends on
   the previous).
3. Writes/updates tests for what it implements.
4. Opens a PR against its own repository's `main` — never against any
   other repository.

Because `CustomerApi`'s and `NotificationService`'s Phase-1 tasks only
depend on `contracts.md` (not on each other's code), those two Developer
Agents can run **fully in parallel**. `CustomerPortal`'s tasks depend on
the `CustomerApi` endpoint being available in a shared test environment,
so its Developer Agent is dispatched slightly later, or dispatched
immediately but told to build against a contract-conformant mock/stub
until the real endpoint is deployed — exactly as sequenced in `plan.md`.

### How a Developer Agent is actually scoped to one repository + branch

Scoping is enforced by **composition of three things**, not by giving the
agent the whole workspace and trusting instructions alone:

1. **Working directory boundary.** The sub-agent's `cwd` is set to a
   single solution folder — e.g. `EnterpriseWorkspace/solutions/CustomerApi`
   — not the workspace root. It is never handed multi-root access. With
   this CLI, that means launching a separate `task` tool invocation (e.g.
   `general-purpose`, one per repository, in parallel) whose prompt
   explicitly states the working directory and forbids reading/writing
   outside it, e.g.:

   ```
   Repository: solutions/CustomerApi (this is your ONLY writable scope)
   Branch: feature/001-customer-api  (from work-items.yaml -> solutions.CustomerApi.branch)
   Tasks: API-001, API-002, API-003  (from work-items.yaml -> solutions.CustomerApi.tasks, in depends_on order)
   Read-only context: enterprise-features/features/feature-001-.../{specification,architecture,contracts}.md
   Do not modify any file outside solutions/CustomerApi/.
   ```

2. **Branch checkout, first action, every time.** Before touching any
   file, the agent runs (conceptually, or literally via its shell tool):
   ```
   cd solutions/CustomerApi
   git checkout -b feature/001-customer-api   # or checkout if it already exists
   ```
   All subsequent commits land on this branch, in this repository, only.
   The branch name is never invented by the agent — it is read verbatim
   from `work-items.yaml`, and validated by the schema's
   `^feature/[0-9]{3}-[a-z0-9-]+$` pattern in
   `enterprise-features/schemas/work-items.schema.json`.

3. **Repo-local instructions auto-load repo-specific behavior.** Because
   each solution has its own `.github/copilot-instructions.md` (see
   `solutions/CustomerApi/.github/copilot-instructions.md`,
   `.../CustomerPortal/...`, `.../NotificationService/...`), the same
   generic `DeveloperAgent.md` role picks up different build commands,
   conventions, and PR expectations automatically depending on which
   repository it's pointed at — without that knowledge ever being
   duplicated into `agent-framework`.

The orchestrator should treat "one repository, one branch, one task
subset" as a hard boundary: if a Developer Agent ever finds itself needing
to touch a second repository to finish a task, that's a sign the task was
scoped wrong by the Planning Agent (a task should never span repositories
— split it, or push the missing piece into `contracts.md` instead).

## Step 6a — Contract-change kickback loop (escalation)

A Developer Agent is forbidden from editing `contracts.md`. But
implementation sometimes reveals that the approved contract is wrong,
ambiguous, or unimplementable. When that happens the Developer Agent does
**not** silently deviate from the contract (which would break the parallel
independence of the other repositories). Instead:

1. It sets the affected task's `status` to `blocked` in `work-items.yaml`.
2. It files a **Contract Change Request** from
   `agent-framework/templates/contract-change-request.md` into
   `enterprise-features/features/<feature-id>/contract-change-requests/CCR-<n>.md`,
   describing the problem, evidence, and a proposed change — without
   implementing it.
3. It continues with any of its own tasks that are **not** blocked by the
   same contract section.
4. The **Architect Agent** (Step 3's role, re-invoked) adjudicates the CCR:
   accept, modify, or reject. If it changes `contracts.md`, that is a
   contract change to an already-approved feature, so it **re-enters the
   Step 5 human approval gate** before any blocked task resumes. Because
   contracts are the seam, a change here may fan back out to *other*
   repositories' Developer Agents too, not just the one that raised it.
5. Once adjudicated (and re-approved if the contract changed), the blocked
   task's `status` returns to `planned`/`in-progress` and its Developer
   Agent resumes.

```
Developer Agent hits a broken contract
   ↓  task status -> blocked, file CCR-<n>.md   (Developer Agent)
   ↓  adjudicate: accept / modify / reject      (Architect Agent)
   ↓  if contracts.md changed -> re-approval    (Step 5 human gate)
   ↓  unblock task(s) across all affected repos
resume implementation
```

This loop is what lets "conform exactly to the contract" and "the contract
was wrong" coexist without any repository silently drifting from the seam.

## Step 7 — Test Agent (per repository)

Optionally, a **Test Agent** runs after (or alongside) each Developer
Agent, deriving additional tests directly from `contracts.md`/
`specification.md` rather than only from the code, to catch gaps the
Developer Agent's own tests missed.

## Step 8 — Integration Agent (cross-repository, read-only)

Once all three repositories' changes are deployed to a shared test
environment, the **Integration Agent** is the one agent explicitly allowed
to reason across repository boundaries: it exercises Portal → API → Event
→ NotificationService end to end and writes
`integration-validation.md`. It does not fix anything itself — any drift
found is routed back to the relevant repository's Developer Agent.

## Step 9 — Security Agent and QA Agent

Run across all three repositories (read-only), producing
`security-review.md` and `qa-report.md`. A failing Security Agent result
blocks Step 10.

## Step 10 — Release Agent

Produces `release-plan.md`, `rollback-plan.md`, `deployment-plan.md`,
sequencing deployment per repository (API → NotificationService → Portal
→ enable flag → monitor, per `plan.md`'s rollout notes), and updates
`traceability.md`'s Deployment Trace section as each phase completes in
each repository's own independent CI/CD pipeline.

## Step 11 — Documentation Agent

Updates each repository's own `docs/` to describe what actually shipped.

## End-to-end summary

```
Feature request
   ↓  Requirements Agent            (enterprise-features)
specification.md
   ↓  Architect Agent               (enterprise-features + architecture, read-only)
architecture.md, contracts.md
   ↓  Planning Agent                (enterprise-features)
plan.md, tasks/*.md, work-items.yaml
   ↓  HUMAN APPROVAL GATE           (work-items.yaml: approved_by/approved_at)
   ↓  Orchestrator fans out per repository
   ├─ Developer Agent → CustomerApi           (own branch, own PR, own CI/CD)
   ├─ Developer Agent → NotificationService   (own branch, own PR, own CI/CD)
   └─ Developer Agent → CustomerPortal        (own branch, own PR, own CI/CD)
   ↺  Contract Change Request loop            (Developer Agent → Architect Agent → re-approval)
   ↓  Test Agent(s) per repository
   ↓  Integration Agent               (cross-repo, read-only)
   ↓  Security Agent + QA Agent       (cross-repo, read-only)
   ↓  Release Agent                   (phased rollout across repositories)
   ↓  Documentation Agent             (per repository)
   ↓  traceability.md finalized: feature → task → PR → commit → deployment
```

## What is committed vs. what is not

Everything above the human approval gate, plus the resulting code/tests/
docs, is committed to the relevant Git repository. All agent working
memory used to get there — sessions, scratchpads, checkpoints, cache,
inter-agent messages — lives in `.agent-runtime/` and is **never**
committed (see the workspace root `README.md` and each repository's
`.gitignore`). This keeps the durable, auditable history in Git limited to
things a human should actually review: specifications, architecture,
contracts, plans, tasks, code, tests, and documentation.
