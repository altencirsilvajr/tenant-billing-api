using Microsoft.EntityFrameworkCore;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Infrastructure.Persistence.Repositories;

public sealed class TenantUserRepository : ITenantUserRepository
{
    private readonly TenantBillingDbContext dbContext;

    public TenantUserRepository(TenantBillingDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task AddAsync(TenantUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);

        return dbContext.TenantUsers.AddAsync(user, cancellationToken).AsTask();
    }

    public Task<bool> EmailExistsAsync(Guid tenantId, string email, CancellationToken cancellationToken)
    {
        return dbContext.TenantUsers.AnyAsync(
            user => user.TenantId == tenantId && user.Email == email,
            cancellationToken);
    }
}
