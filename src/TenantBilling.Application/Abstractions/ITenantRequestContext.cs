namespace TenantBilling.Application.Abstractions;

public interface ITenantRequestContext
{
    Guid? TenantId { get; }
}
