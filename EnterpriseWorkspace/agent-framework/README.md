# agent-framework

Reusable operating model for every enterprise feature. Contains:

- `agents/` — one Markdown file per agent role: Role, Inputs, Outputs,
  Responsibilities, Constraints, Skills used
- `skills/` — reusable capabilities agents can invoke (e.g. generate an
  API, generate tests, generate a Mermaid diagram, write an ADR)
- `workflows/` — end-to-end process descriptions; see
  `workflows/cross-repo-feature-workflow.md` for the detailed description
  of how a change spanning multiple repositories is planned and
  implemented
- `prompts/`, `templates/` — reusable prompt fragments and document
  templates agents fill in

This repository has no dependency on any specific feature or solution — it
is imported as context by every agent run, in every repository.
