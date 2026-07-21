// Implements task API-002 from
// enterprise-features/features/feature-001-customer-notification-preferences/tasks/api-tasks.md
//
// Default for existing customers: Email=true, Sms=true, Push=false
// (see specification.md acceptance criterion 1).
//
// NOTE: This is a demo stub; the EF Core migration itself is omitted.

namespace CustomerApi.Domain;

public record NotificationPreference
{
    public required Guid CustomerId { get; init; }
    public bool Email { get; init; } = true;
    public bool Sms { get; init; } = true;
    public bool Push { get; init; } = false;
    public DateTime UpdatedAtUtc { get; init; } = DateTime.UtcNow;
}
