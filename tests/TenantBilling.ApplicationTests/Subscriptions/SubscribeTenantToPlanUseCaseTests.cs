using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;
using TenantBilling.ApplicationTests;
using TenantBilling.Domain.Billing;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.ApplicationTests.Subscriptions;

public sealed class SubscribeTenantToPlanUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_should_create_subscription_and_append_tenant_audit()
    {
        var context = new InMemoryApplicationContext();
        var tenant = Tenant.Create("Acme", "acme", context.UtcNow);
        var plan = BillingPlan.Create("growth", "Growth", Money.Create(129.9m, "usd"), context.UtcNow);
        context.TenantId = tenant.Id;
        context.Tenants.Add(tenant);
        context.BillingPlans.Add(plan);

        var useCase = new SubscribeTenantToPlanUseCase(context, context, context, context, context, context, context);

        var result = await useCase.ExecuteAsync(
            new SubscribeTenantToPlanCommand(tenant.Id, plan.Id),
            CancellationToken.None);

        Assert.Equal(tenant.Id, result.TenantId);
        Assert.Single(context.TenantSubscriptions);
        Assert.Single(context.AuditEntries);
        Assert.Equal(tenant.Id, context.AuditEntries.Single().TenantId);
    }

    [Fact]
    public async Task ExecuteAsync_should_reject_second_active_subscription()
    {
        var context = new InMemoryApplicationContext();
        var tenant = Tenant.Create("Acme", "acme", context.UtcNow);
        var plan = BillingPlan.Create("growth", "Growth", Money.Create(129.9m, "usd"), context.UtcNow);
        context.TenantId = tenant.Id;
        context.Tenants.Add(tenant);
        context.BillingPlans.Add(plan);
        context.TenantSubscriptions.Add(TenantSubscription.Start(tenant.Id, plan, context.UtcNow));

        var useCase = new SubscribeTenantToPlanUseCase(context, context, context, context, context, context, context);

        var action = () => useCase.ExecuteAsync(new SubscribeTenantToPlanCommand(tenant.Id, plan.Id), CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(action);
    }
}
