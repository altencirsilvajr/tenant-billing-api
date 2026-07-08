using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Application.Tenants;

public interface ITenantUserRepository
{
    Task AddAsync(TenantUser user, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(Guid tenantId, string email, CancellationToken cancellationToken);
}
