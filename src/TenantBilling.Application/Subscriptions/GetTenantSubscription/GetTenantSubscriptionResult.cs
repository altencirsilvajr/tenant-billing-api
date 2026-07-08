namespace TenantBilling.Application.Subscriptions.GetTenantSubscription;

public sealed record GetTenantSubscriptionResult(
    Guid SubscriptionId,
    Guid TenantId,
    Guid BillingPlanId,
    string PlanCode,
    string PlanName,
    decimal MonthlyAmount,
    string Currency,
    string Status,
    DateTimeOffset StartedUtc,
    DateTimeOffset RenewsUtc);
