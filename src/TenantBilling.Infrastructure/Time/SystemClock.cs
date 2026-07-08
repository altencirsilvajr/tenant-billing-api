using TenantBilling.Application.Abstractions;

namespace TenantBilling.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
