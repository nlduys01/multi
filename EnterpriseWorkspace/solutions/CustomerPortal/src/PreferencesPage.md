# Notification Preferences Page

Implements tasks PORTAL-001 and PORTAL-002 from
`enterprise-features/features/feature-001-customer-notification-preferences/tasks/portal-tasks.md`,
against the contract in
`enterprise-features/features/feature-001-customer-notification-preferences/contracts.md`.

## Location
Account Settings → Notification Preferences.

## Behavior
- On load: `GET /api/customers/{customerId}/notification-preferences`,
  render three toggles (Email, SMS, Push) reflecting the response.
- On save: `PUT /api/customers/{customerId}/notification-preferences`
  with the current toggle state; show a success toast on `200 OK`.
- **PORTAL-002 validation:** at least one channel must remain enabled —
  if the customer attempts to disable all three, block the save and show
  inline error "At least one notification channel must stay enabled."
- **Optimistic UI:** toggles update immediately on click; if the `PUT`
  fails, revert the toggle and show an error toast rather than waiting for
  the response before reflecting the change.

## Component sketch

```
<PreferencesPage customerId={id}>
  <ChannelToggle channel="email" />
  <ChannelToggle channel="sms" />
  <ChannelToggle channel="push" />
  <SaveButton />
</PreferencesPage>
```

This markdown file stands in for the actual front-end component in this
demo — a real Developer Agent run against this repository would produce
the framework-specific component (React/Angular/Blazor, per this
repository's existing stack) plus its unit tests.
