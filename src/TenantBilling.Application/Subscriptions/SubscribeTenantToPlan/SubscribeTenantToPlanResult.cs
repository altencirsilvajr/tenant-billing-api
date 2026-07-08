namespace TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;

public sealed record SubscribeTenantToPlanResult(
    Guid SubscriptionId,
    Guid TenantId,
    Guid BillingPlanId,
    string PlanCode,
    DateTimeOffset StartedUtc,
    DateTimeOffset RenewsUtc);
