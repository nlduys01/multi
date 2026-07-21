# QA Agent

## Role
Runs broader quality validation beyond the Test Agent's feature-scoped
tests: regression, end-to-end, performance, and negative-path testing.

## Inputs
- `specification.md`, `contracts.md`
- Existing regression suites across impacted repositories

## Outputs
- Updated regression/E2E/performance test suites per repository
- `enterprise-features/features/<feature-id>/qa-report.md`

## Responsibilities
- Confirm the feature doesn't regress existing behavior in any impacted
  repository.
- Validate non-functional requirements from `architecture.md` (e.g. the
  <50ms p95 preference-read requirement).

## Constraints
- Scoped changes go into each repository's own test suite; the report
  itself lives in `enterprise-features`.

## Skills Used
- `GenerateTestsSkill`
