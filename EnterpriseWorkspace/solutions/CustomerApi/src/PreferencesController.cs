// Implements tasks API-001 and API-003 from
// enterprise-features/features/feature-001-customer-notification-preferences/tasks/api-tasks.md
// per the contract in
// enterprise-features/features/feature-001-customer-notification-preferences/contracts.md
//
// NOTE: This is a demo stub illustrating the shape of the change a
// repository-scoped Developer Agent would produce; it is not a complete,
// compilable project.

using Microsoft.AspNetCore.Mvc;

namespace CustomerApi.Controllers;

[ApiController]
[Route("api/customers/{customerId:guid}/notification-preferences")]
public class PreferencesController : ControllerBase
{
    private readonly IPreferenceStore _store;
    private readonly IEventPublisher _eventPublisher;

    public PreferencesController(IPreferenceStore store, IEventPublisher eventPublisher)
    {
        _store = store;
        _eventPublisher = eventPublisher;
    }

    // GET /api/customers/{customerId}/notification-preferences
    [HttpGet]
    public async Task<ActionResult<NotificationPreferenceDto>> Get(Guid customerId)
    {
        var preference = await _store.GetAsync(customerId);
        if (preference is null)
        {
            return NotFound();
        }

        return Ok(NotificationPreferenceDto.From(preference));
    }

    // PUT /api/customers/{customerId}/notification-preferences
    [HttpPut]
    public async Task<ActionResult<NotificationPreferenceDto>> Put(
        Guid customerId,
        [FromBody] NotificationPreferenceUpdateRequest request)
    {
        var existing = await _store.GetAsync(customerId);
        if (existing is null)
        {
            // Contract: 409 Conflict if customerId does not exist.
            return Conflict();
        }

        var updated = existing with
        {
            Email = request.Email,
            Sms = request.Sms,
            Push = request.Push,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _store.SaveAsync(updated);
        await PublishPreferenceChanged(updated, actor: "customer");

        return Ok(NotificationPreferenceDto.From(updated));
    }

    // API-003: publish customer.preference-changed.v1 on every successful save.
    private Task PublishPreferenceChanged(NotificationPreference preference, string actor)
    {
        var evt = new PreferenceChangedEvent(
            EventId: Guid.NewGuid(),
            CustomerId: preference.CustomerId,
            Email: preference.Email,
            Sms: preference.Sms,
            Push: preference.Push,
            ChangedAtUtc: preference.UpdatedAtUtc,
            Actor: actor);

        return _eventPublisher.PublishAsync("customer.preference-changed.v1", evt);
    }
}

public record NotificationPreferenceUpdateRequest(bool Email, bool Sms, bool Push);

public record NotificationPreferenceDto(Guid CustomerId, bool Email, bool Sms, bool Push, DateTime UpdatedAtUtc)
{
    public static NotificationPreferenceDto From(NotificationPreference p) =>
        new(p.CustomerId, p.Email, p.Sms, p.Push, p.UpdatedAtUtc);
}

public record PreferenceChangedEvent(
    Guid EventId,
    Guid CustomerId,
    bool Email,
    bool Sms,
    bool Push,
    DateTime ChangedAtUtc,
    string Actor);

public interface IPreferenceStore
{
    Task<NotificationPreference?> GetAsync(Guid customerId);
    Task SaveAsync(NotificationPreference preference);
}

public interface IEventPublisher
{
    Task PublishAsync(string topic, object payload);
}
