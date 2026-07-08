using TenantBilling.Application.Abstractions;

namespace TenantBilling.Infrastructure.Tenancy;

public sealed class TenantRequestContext : ITenantRequestContext
{
    public Guid? TenantId { get; set; }
}
