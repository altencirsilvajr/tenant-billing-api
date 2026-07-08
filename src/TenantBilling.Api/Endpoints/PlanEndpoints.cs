using TenantBilling.Application.Plans.CreateBillingPlan;

namespace TenantBilling.Api.Endpoints;

public static class PlanEndpoints
{
    public static RouteGroupBuilder MapPlanEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost(
                "/plans",
                async (
                    CreateBillingPlanRequest request,
                    CreateBillingPlanUseCase useCase,
                    CancellationToken cancellationToken) =>
                {
                    var result = await useCase.ExecuteAsync(
                        new CreateBillingPlanCommand(
                            request.Code,
                            request.Name,
                            request.MonthlyAmount,
                            request.Currency),
                        cancellationToken);

                    return TypedResults.Created(
                        $"/api/plans/{result.BillingPlanId}",
                        new CreateBillingPlanResponse(
                            result.BillingPlanId,
                            result.Code,
                            result.Name,
                            result.MonthlyAmount,
                            result.Currency));
                })
            .WithName("CreateBillingPlan")
            .WithTags("Plans")
            .WithOpenApi();

        return group;
    }

    public sealed record CreateBillingPlanRequest(
        string Code,
        string Name,
        decimal MonthlyAmount,
        string Currency);

    public sealed record CreateBillingPlanResponse(
        Guid BillingPlanId,
        string Code,
        string Name,
        decimal MonthlyAmount,
        string Currency);
}
