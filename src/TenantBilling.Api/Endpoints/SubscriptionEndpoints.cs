using TenantBilling.Application.Subscriptions.GetTenantSubscription;
using TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;

namespace TenantBilling.Api.Endpoints;

public static class SubscriptionEndpoints
{
    public static RouteGroupBuilder MapSubscriptionEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost(
                "/tenants/{tenantId:guid}/subscriptions",
                async (
                    Guid tenantId,
                    SubscribeTenantToPlanRequest request,
                    SubscribeTenantToPlanUseCase useCase,
                    CancellationToken cancellationToken) =>
                {
                    var result = await useCase.ExecuteAsync(
                        new SubscribeTenantToPlanCommand(tenantId, request.BillingPlanId),
                        cancellationToken);

                    return TypedResults.Created(
                        $"/api/tenants/{tenantId}/subscriptions/current",
                        new SubscribeTenantToPlanResponse(
                            result.SubscriptionId,
                            result.TenantId,
                            result.BillingPlanId,
                            result.PlanCode,
                            result.StartedUtc,
                            result.RenewsUtc));
                })
            .WithName("SubscribeTenantToPlan")
            .WithTags("Subscriptions")
            .WithOpenApi();

        group.MapGet(
                "/tenants/{tenantId:guid}/subscriptions/current",
                async (
                    Guid tenantId,
                    GetTenantSubscriptionUseCase useCase,
                    CancellationToken cancellationToken) =>
                {
                    var result = await useCase.ExecuteAsync(
                        new GetTenantSubscriptionQuery(tenantId),
                        cancellationToken);

                    return TypedResults.Ok(
                        new GetTenantSubscriptionResponse(
                            result.SubscriptionId,
                            result.TenantId,
                            result.BillingPlanId,
                            result.PlanCode,
                            result.PlanName,
                            result.MonthlyAmount,
                            result.Currency,
                            result.Status,
                            result.StartedUtc,
                            result.RenewsUtc));
                })
            .WithName("GetCurrentTenantSubscription")
            .WithTags("Subscriptions")
            .WithOpenApi();

        return group;
    }

    public sealed record SubscribeTenantToPlanRequest(Guid BillingPlanId);

    public sealed record SubscribeTenantToPlanResponse(
        Guid SubscriptionId,
        Guid TenantId,
        Guid BillingPlanId,
        string PlanCode,
        DateTimeOffset StartedUtc,
        DateTimeOffset RenewsUtc);

    public sealed record GetTenantSubscriptionResponse(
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
}
