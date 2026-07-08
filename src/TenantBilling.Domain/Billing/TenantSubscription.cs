using TenantBilling.Domain.Abstractions;

namespace TenantBilling.Domain.Billing;

public sealed class TenantSubscription : ITenantOwned
{
    private TenantSubscription()
    {
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public SubscriptionPlanSnapshot PlanSnapshot { get; private set; } = default!;

    public SubscriptionStatus Status { get; private set; }

    public DateTimeOffset StartedUtc { get; private set; }

    public DateTimeOffset RenewsUtc { get; private set; }

    public static TenantSubscription Start(
        Guid tenantId,
        BillingPlan plan,
        DateTimeOffset startedUtc)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant id is required.", nameof(tenantId));
        }

        ArgumentNullException.ThrowIfNull(plan);

        return new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            PlanSnapshot = SubscriptionPlanSnapshot.From(plan),
            Status = SubscriptionStatus.Active,
            StartedUtc = startedUtc,
            RenewsUtc = startedUtc.AddMonths(1)
        };
    }
}
