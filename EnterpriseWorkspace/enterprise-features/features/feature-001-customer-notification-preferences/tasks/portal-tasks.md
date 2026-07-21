# CustomerPortal Tasks — Feature 001

Target Repository: `solutions/CustomerPortal`

## PORTAL-001 — Create preferences page
Add a "Notification Preferences" page reachable from account settings,
reading/writing via `../contracts.md`'s REST endpoint.
Dependencies: CustomerApi endpoint (API-001) available in test env.
Status: Done (see `solutions/CustomerPortal/src/PreferencesPage.md`, a
design/markup stub for this demo).

## PORTAL-002 — Client-side validation + optimistic UI
At least one channel must remain enabled; show inline error otherwise.
Reflect save result immediately without full page reload.
Dependencies: PORTAL-001.
Status: Done (documented in
`solutions/CustomerPortal/src/PreferencesPage.md`).
