namespace TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;

public sealed record SubscribeTenantToPlanCommand(Guid TenantId, Guid BillingPlanId);
