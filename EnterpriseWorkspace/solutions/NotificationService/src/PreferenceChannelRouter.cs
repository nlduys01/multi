// Implements tasks NOTIF-001 and NOTIF-002 from
// enterprise-features/features/feature-001-customer-notification-preferences/tasks/notification-tasks.md
// per the contract in
// enterprise-features/features/feature-001-customer-notification-preferences/contracts.md
//
// NOTE: This is a demo stub illustrating the shape of the change a
// repository-scoped Developer Agent would produce; it is not a complete,
// compilable project.

namespace NotificationService.Preferences;

public enum Channel { Email, Sms, Push }

public record CachedPreference(bool Email, bool Sms, bool Push, DateTime CachedAtUtc)
{
    public bool IsExpired(DateTime nowUtc, TimeSpan ttl) => nowUtc - CachedAtUtc > ttl;
}

// NOTIF-001: subscribes to customer.preference-changed.v1 and maintains a
// 5-minute-TTL in-memory cache.
public class PreferenceChannelRouter
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    private readonly Dictionary<Guid, CachedPreference> _cache = new();
    private readonly ICustomerApiClient _customerApiClient;
    private readonly ICircuitBreaker _circuitBreaker;

    public PreferenceChannelRouter(ICustomerApiClient customerApiClient, ICircuitBreaker circuitBreaker)
    {
        _customerApiClient = customerApiClient;
        _circuitBreaker = circuitBreaker;
    }

    // Called by the event subscriber when customer.preference-changed.v1 arrives.
    public void OnPreferenceChanged(Guid customerId, bool email, bool sms, bool push, DateTime changedAtUtc)
    {
        _cache[customerId] = new CachedPreference(email, sms, push, changedAtUtc);
    }

    // NOTIF-002: consulted at send time (not enqueue time) before dispatching
    // any notification on the given channel.
    public async Task<bool> ShouldSendAsync(Guid customerId, Channel channel, DateTime nowUtc)
    {
        if (_cache.TryGetValue(customerId, out var cached) && !cached.IsExpired(nowUtc, CacheTtl))
        {
            return IsEnabled(cached, channel);
        }

        // Cache miss/expired: synchronous fallback, circuit-broken.
        // Default-safe on timeout: Email+SMS enabled, Push disabled.
        var fallback = await _circuitBreaker.ExecuteAsync(
            () => _customerApiClient.GetPreferenceAsync(customerId),
            fallbackValue: new CachedPreference(Email: true, Sms: true, Push: false, nowUtc));

        _cache[customerId] = fallback;
        return IsEnabled(fallback, channel);
    }

    private static bool IsEnabled(CachedPreference preference, Channel channel) => channel switch
    {
        Channel.Email => preference.Email,
        Channel.Sms => preference.Sms,
        Channel.Push => preference.Push,
        _ => throw new ArgumentOutOfRangeException(nameof(channel)),
    };
}

public interface ICustomerApiClient
{
    Task<CachedPreference> GetPreferenceAsync(Guid customerId);
}

public interface ICircuitBreaker
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> action, T fallbackValue);
}
