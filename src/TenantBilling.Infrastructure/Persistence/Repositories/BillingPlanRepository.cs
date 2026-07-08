using Microsoft.EntityFrameworkCore;
using TenantBilling.Application.Billing;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Infrastructure.Persistence.Repositories;

public sealed class BillingPlanRepository : IBillingPlanRepository
{
    private readonly TenantBillingDbContext dbContext;

    public BillingPlanRepository(TenantBillingDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task AddAsync(BillingPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);

        return dbContext.BillingPlans.AddAsync(plan, cancellationToken).AsTask();
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken)
    {
        return dbContext.BillingPlans.AnyAsync(plan => plan.Code == code, cancellationToken);
    }

    public Task<BillingPlan?> GetByIdAsync(Guid billingPlanId, CancellationToken cancellationToken)
    {
        return dbContext.BillingPlans.SingleOrDefaultAsync(
            plan => plan.Id == billingPlanId,
            cancellationToken);
    }
}
