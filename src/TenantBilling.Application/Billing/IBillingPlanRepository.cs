using TenantBilling.Domain.Billing;

namespace TenantBilling.Application.Billing;

public interface IBillingPlanRepository
{
    Task AddAsync(BillingPlan plan, CancellationToken cancellationToken);

    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);

    Task<BillingPlan?> GetByIdAsync(Guid billingPlanId, CancellationToken cancellationToken);
}
