using TenantBilling.Application.Plans.CreateBillingPlan;
using TenantBilling.ApplicationTests;

namespace TenantBilling.ApplicationTests.Plans;

public sealed class CreateBillingPlanUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_should_create_global_plan_and_append_platform_audit()
    {
        var context = new InMemoryApplicationContext();
        var useCase = new CreateBillingPlanUseCase(context, context, context, context);

        var result = await useCase.ExecuteAsync(
            new CreateBillingPlanCommand("starter", "Starter", 49.9m, "brl"),
            CancellationToken.None);

        Assert.Equal("STARTER", result.Code);
        Assert.Single(context.BillingPlans);
        Assert.Single(context.AuditEntries);
        Assert.Null(context.AuditEntries.Single().TenantId);
    }
}
