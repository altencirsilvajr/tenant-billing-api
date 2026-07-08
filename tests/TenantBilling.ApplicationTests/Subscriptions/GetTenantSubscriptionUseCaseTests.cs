using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Subscriptions.GetTenantSubscription;
using TenantBilling.ApplicationTests;
using TenantBilling.Domain.Billing;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.ApplicationTests.Subscriptions;

public sealed class GetTenantSubscriptionUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_should_reject_cross_tenant_access()
    {
        var context = new InMemoryApplicationContext
        {
            TenantId = Guid.NewGuid()
        };

        var useCase = new GetTenantSubscriptionUseCase(context, context);

        var action = () => useCase.ExecuteAsync(new GetTenantSubscriptionQuery(Guid.NewGuid()), CancellationToken.None);

        await Assert.ThrowsAsync<TenantBoundaryViolationException>(action);
    }

    [Fact]
    public async Task ExecuteAsync_should_return_active_subscription_for_current_tenant()
    {
        var tenant = Tenant.Create("Acme", "acme", new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));
        var plan = BillingPlan.Create("starter", "Starter", Money.Create(49.9m, "brl"), contextTime);
        var subscription = TenantSubscription.Start(tenant.Id, plan, contextTime);
        var context = new InMemoryApplicationContext
        {
            TenantId = tenant.Id
        };

        context.Tenants.Add(tenant);
        context.BillingPlans.Add(plan);
        context.TenantSubscriptions.Add(subscription);

        var useCase = new GetTenantSubscriptionUseCase(context, context);

        var result = await useCase.ExecuteAsync(new GetTenantSubscriptionQuery(tenant.Id), CancellationToken.None);

        Assert.Equal(subscription.Id, result.SubscriptionId);
        Assert.Equal("STARTER", result.PlanCode);
        Assert.Equal("BRL", result.Currency);
    }

    private static readonly DateTimeOffset contextTime = new(2026, 7, 8, 12, 0, 0, TimeSpan.Zero);
}
