namespace TenantBilling.Application.Plans.CreateBillingPlan;

public sealed record CreateBillingPlanResult(
    Guid BillingPlanId,
    string Code,
    string Name,
    decimal MonthlyAmount,
    string Currency);
