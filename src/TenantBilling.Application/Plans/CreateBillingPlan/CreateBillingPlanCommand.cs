namespace TenantBilling.Application.Plans.CreateBillingPlan;

public sealed record CreateBillingPlanCommand(
    string Code,
    string Name,
    decimal MonthlyAmount,
    string Currency);
