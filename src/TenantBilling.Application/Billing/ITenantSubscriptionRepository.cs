using TenantBilling.Domain.Billing;

namespace TenantBilling.Application.Billing;

public interface ITenantSubscriptionRepository
{
    Task AddAsync(TenantSubscription subscription, CancellationToken cancellationToken);

    Task<TenantSubscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken);
}
