# Contract Change Request (CCR)

A **Developer Agent must never change the shape of `contracts.md` itself.**
When implementation reveals that the approved contract is wrong, ambiguous,
or unimplementable, the Developer Agent stops work on the affected task,
sets that task's `status: blocked` in `work-items.yaml`, and files a copy of
this template so the **Architect Agent** can adjudicate. This is the
kickback loop that keeps the contract the single, trusted seam between
repositories.

Save filled copies as:
`enterprise-features/features/<feature-id>/contract-change-requests/CCR-<n>.md`

---

## CCR-<n>

- **Feature:** <feature-id>
- **Raised by:** Developer Agent for `<repository>`
- **Date (UTC):** <timestamp>
- **Blocked task id(s):** <e.g. NOTIF-002>   <!-- these are set to status: blocked in work-items.yaml -->
- **Contract section affected:** <e.g. "Event — customer.preference-changed.v1">

### Problem
<What in `contracts.md` cannot be implemented as written, or is ambiguous,
or conflicts with the specification/another repository. Be concrete.>

### Evidence
<Link the specific contract lines, the failing test, or the code path that
exposes the problem. Any transient exploration lives in
`.agent-runtime/scratchpads/`, not here.>

### Proposed change
<The Developer Agent's suggested contract change — for the Architect Agent
to accept, modify, or reject. Do NOT implement this yet.>

### Impact (Developer Agent's best assessment)
- Repositories affected by the proposed change: <list>
- Breaking vs. non-breaking: <breaking requires a new contract version, e.g. v2>

---

## Adjudication (Architect Agent only)

- **Decision:** accepted | modified | rejected
- **Resolution:** <what actually changes in `contracts.md`, or why the
  existing contract stands and how the task should be implemented instead>
- **Contract version after change:** <e.g. unchanged v1 | new v2 with migration window>
- **Re-approval required:** yes/no  <!-- a contract change to an approved feature
  re-enters the Step 5 human approval gate before blocked tasks resume -->
- **Unblocks task id(s):** <ids whose status returns to planned/in-progress>
- **Decided by:** Architect Agent, ratified by <human reviewer>
- **Date (UTC):** <timestamp>
