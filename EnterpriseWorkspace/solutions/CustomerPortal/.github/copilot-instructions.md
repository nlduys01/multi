<!--
Repo-specific customization layer for the generic Developer Agent role.
Auto-loaded by GitHub Copilot for every request made while working inside
this repository. See CustomerApi/.github/copilot-instructions.md for the
full explanation of the composition model.
-->

# CustomerPortal — Copilot Instructions

## Scope enforcement (read this first)
- You are scoped to **this repository only**. Do not read or write files
  outside `solutions/CustomerPortal/`, except the read-only
  `enterprise-features/features/<feature-id>/` context files listed under
  `context_files:` in the dispatching `work-items.yaml`.
- Before making any change, check out the branch named in
  `work-items.yaml` → `solutions.CustomerPortal.branch` (e.g.
  `feature/001-customer-portal`). Never commit to `main` directly.
- Implement only the tasks listed under `solutions.CustomerPortal.tasks`,
  in `depends_on` order. `PORTAL-001` depends on `API-001` (informational
  only — do not start building against the live `CustomerApi` endpoint
  until it's confirmed available in the shared test environment; build
  against a contract-conformant mock in the meantime if dispatched early).
- If the approved `contracts.md` REST shape looks wrong or
  unimplementable, do not improvise — follow the Contract Change Request
  procedure in `agent-framework/agents/DeveloperAgent.md`.

## Repository conventions
- Solution file: `CustomerPortal.sln`. Source in `src/`, tests in
  `tests/`, docs in `docs/`.
- New pages go under Account Settings navigation, following the pattern in
  `src/PreferencesPage.md`.
- Always implement optimistic UI + revert-on-failure for toggle-style
  controls, not a "wait for the response" pattern.
- Client-side validation errors are inline, next to the control — never a
  blocking modal.

## Build / test (placeholders for this demo)
```
dotnet build CustomerPortal.sln
dotnet test
```

## PR expectations
- PR title: `[PORTAL-0xx] <task title>`.
- PR description must list which `work-items.yaml` task IDs it closes.
- Do not merge your own PR — human review is required per
  `agent-framework/agents/DeveloperAgent.md` constraints.
