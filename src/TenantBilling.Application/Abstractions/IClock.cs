namespace TenantBilling.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
