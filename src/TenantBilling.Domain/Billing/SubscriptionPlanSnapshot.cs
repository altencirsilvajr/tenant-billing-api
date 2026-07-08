namespace TenantBilling.Domain.Billing;

public sealed record SubscriptionPlanSnapshot
{
    public Guid BillingPlanId { get; init; }

    public string PlanCode { get; init; } = string.Empty;

    public string PlanName { get; init; } = string.Empty;

    public Money MonthlyPrice { get; init; } = default!;

    public static SubscriptionPlanSnapshot From(BillingPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        return new SubscriptionPlanSnapshot
        {
            BillingPlanId = plan.Id,
            PlanCode = plan.Code,
            PlanName = plan.Name,
            MonthlyPrice = plan.MonthlyPrice
        };
    }
}
