using Microsoft.EntityFrameworkCore;
using TenantBilling.Application.Billing;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Infrastructure.Persistence.Repositories;

public sealed class TenantSubscriptionRepository : ITenantSubscriptionRepository
{
    private readonly TenantBillingDbContext dbContext;

    public TenantSubscriptionRepository(TenantBillingDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task AddAsync(TenantSubscription subscription, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);

        return dbContext.TenantSubscriptions.AddAsync(subscription, cancellationToken).AsTask();
    }

    public Task<TenantSubscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return dbContext.TenantSubscriptions.SingleOrDefaultAsync(
            subscription => subscription.TenantId == tenantId && subscription.Status == SubscriptionStatus.Active,
            cancellationToken);
    }
}
