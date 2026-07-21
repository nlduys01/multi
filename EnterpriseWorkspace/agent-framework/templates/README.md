# Templates

Document templates agents fill in (e.g. `specification-template.md`,
`architecture-template.md`, `adr-template.md`). Mostly empty in this demo —
populate as the agent framework matures.

- `contract-change-request.md` — filed by a Developer Agent when the
  approved `contracts.md` proves wrong or unimplementable, and adjudicated
  by the Architect Agent. This is the kickback loop that keeps the contract
  the single trusted seam between repositories (see
  `workflows/cross-repo-feature-workflow.md`, Step 6a).
