using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Billing;
using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Tenants;

namespace TenantBilling.Application.Subscriptions.GetTenantSubscription;

public sealed class GetTenantSubscriptionUseCase
{
    private readonly ITenantSubscriptionRepository tenantSubscriptionRepository;
    private readonly ITenantRequestContext tenantRequestContext;

    public GetTenantSubscriptionUseCase(
        ITenantSubscriptionRepository tenantSubscriptionRepository,
        ITenantRequestContext tenantRequestContext)
    {
        this.tenantSubscriptionRepository = tenantSubscriptionRepository;
        this.tenantRequestContext = tenantRequestContext;
    }

    public async Task<GetTenantSubscriptionResult> ExecuteAsync(
        GetTenantSubscriptionQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        TenantBoundary.RequireAccess(query.TenantId, tenantRequestContext.TenantId);

        var subscription = await tenantSubscriptionRepository.GetActiveByTenantIdAsync(
            query.TenantId,
            cancellationToken);

        if (subscription is null)
        {
            throw new EntityNotFoundException("TenantSubscription", query.TenantId.ToString("N"));
        }

        return new GetTenantSubscriptionResult(
            subscription.Id,
            subscription.TenantId,
            subscription.PlanSnapshot.BillingPlanId,
            subscription.PlanSnapshot.PlanCode,
            subscription.PlanSnapshot.PlanName,
            subscription.PlanSnapshot.MonthlyPrice.Amount,
            subscription.PlanSnapshot.MonthlyPrice.Currency,
            subscription.Status.ToString(),
            subscription.StartedUtc,
            subscription.RenewsUtc);
    }
}
