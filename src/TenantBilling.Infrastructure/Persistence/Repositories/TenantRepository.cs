using Microsoft.EntityFrameworkCore;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Infrastructure.Persistence.Repositories;

public sealed class TenantRepository : ITenantRepository
{
    private readonly TenantBillingDbContext dbContext;

    public TenantRepository(TenantBillingDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);

        return dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();
    }

    public Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return dbContext.Tenants.SingleOrDefaultAsync(tenant => tenant.Id == tenantId, cancellationToken);
    }

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken)
    {
        return dbContext.Tenants.AnyAsync(tenant => tenant.Slug == slug, cancellationToken);
    }
}
