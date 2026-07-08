namespace TenantBilling.Domain.Abstractions;

public interface ITenantOwned
{
    Guid TenantId { get; }
}
