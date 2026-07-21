<!--
Repo-specific customization layer for the generic Developer Agent role.
GitHub Copilot automatically loads this file as custom instructions for
every Copilot Chat/CLI/coding-agent request made while working inside this
repository — this is the actual mechanism that lets a solution repo add
its own knowledge WITHOUT duplicating agent-framework/agents/DeveloperAgent.md.

Composition model for any agent working in this repo:
  1. agent-framework/agents/DeveloperAgent.md   -> generic role (read-only reference)
  2. THIS FILE                                   -> repo-specific conventions (auto-loaded)
  3. enterprise-features/.../work-items.yaml     -> this dispatch's scope (branch + tasks)
-->

# CustomerApi — Copilot Instructions

## Scope enforcement (read this first)
- You are scoped to **this repository only**. Do not read or write files
  outside `solutions/CustomerApi/`, except the read-only
  `enterprise-features/features/<feature-id>/` context files listed under
  `context_files:` in the dispatching `work-items.yaml`.
- Before making any change, check out the branch named in
  `work-items.yaml` → `solutions.CustomerApi.branch` (e.g.
  `feature/001-customer-api`). Never commit to `main` directly.
- Implement only the tasks listed under `solutions.CustomerApi.tasks` in
  that same file, in `depends_on` order. If a task isn't in that list, it
  is out of scope for this dispatch even if it looks related.
- If the approved `contracts.md` looks wrong or unimplementable, do not
  improvise — follow the Contract Change Request procedure in
  `agent-framework/agents/DeveloperAgent.md` (Responsibilities section)
  instead of deviating.

## Repository conventions
- Solution file: `CustomerApi.sln`. Source in `src/`, tests in `tests/`,
  docs in `docs/`.
- Controllers are thin; persistence goes through an `IPreferenceStore`-style
  interface (see `src/PreferencesController.cs`) so storage can be swapped
  without touching the controller.
- DTOs are immutable `record` types.
- Every endpoint that changes state must publish its domain event via
  `IEventPublisher` in the same method that persists the change — don't
  split "save" and "publish" across commits.
- One test file per controller/router class; name tests
  `<ClassName>Tests.cs` in `tests/`.

## Build / test (placeholders for this demo)
```
dotnet build CustomerApi.sln
dotnet test
```

## PR expectations
- PR title: `[API-0xx] <task title>`.
- PR description must list which `work-items.yaml` task IDs it closes.
- Do not merge your own PR — human review is required per
  `agent-framework/agents/DeveloperAgent.md` constraints.
