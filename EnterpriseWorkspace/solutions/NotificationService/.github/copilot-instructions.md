<!--
Repo-specific customization layer for the generic Developer Agent role.
Auto-loaded by GitHub Copilot for every request made while working inside
this repository. See CustomerApi/.github/copilot-instructions.md for the
full explanation of the composition model.
-->

# NotificationService — Copilot Instructions

## Scope enforcement (read this first)
- You are scoped to **this repository only**. Do not read or write files
  outside `solutions/NotificationService/`, except the read-only
  `enterprise-features/features/<feature-id>/` context files listed under
  `context_files:` in the dispatching `work-items.yaml`.
- Before making any change, check out the branch named in
  `work-items.yaml` → `solutions.NotificationService.branch` (e.g.
  `feature/001-notification-service`). Never commit to `main` directly.
- Implement only the tasks listed under
  `solutions.NotificationService.tasks`, in `depends_on` order. Note some
  tasks depend on task IDs from *other* repositories (e.g. `NOTIF-002`
  depends on `API-001`) — that dependency is informational (don't start
  integration testing until it's satisfied), it does not mean you may edit
  `CustomerApi`.
- If the approved `contracts.md` event schema looks wrong or
  unimplementable, do not improvise — follow the Contract Change Request
  procedure in `agent-framework/agents/DeveloperAgent.md`.

## Repository conventions
- Solution file: `NotificationService.sln`. Source in `src/`, tests in
  `tests/`, docs in `docs/`.
- Preference/cache logic lives in router-style classes (see
  `src/PreferenceChannelRouter.cs`); keep cache TTL and fallback behavior
  configurable via constructor injection, not hardcoded constants scattered
  through the class.
- Any synchronous call back to `CustomerApi` must go through
  `ICircuitBreaker` with an explicit default-safe fallback value — never a
  bare HTTP call.
- One test file per router/handler class; name tests
  `<ClassName>Tests.cs` in `tests/`.

## Build / test (placeholders for this demo)
```
dotnet build NotificationService.sln
dotnet test
```

## PR expectations
- PR title: `[NOTIF-0xx] <task title>`.
- PR description must list which `work-items.yaml` task IDs it closes and
  note any cross-repo dependency it is still waiting on (e.g. "requires
  API-001 deployed to shared test env before NOTIF-002 can be
  integration-tested").
- Do not merge your own PR — human review is required per
  `agent-framework/agents/DeveloperAgent.md` constraints.
