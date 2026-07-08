using TenantBilling.Domain.Billing;

namespace TenantBilling.DomainTests.Billing;

public sealed class TenantSubscriptionTests
{
    [Fact]
    public void Start_should_snapshot_plan_and_schedule_renewal()
    {
        var tenantId = Guid.NewGuid();
        var plan = BillingPlan.Create(
            code: "growth",
            name: "Growth",
            monthlyPrice: Money.Create(129.99m, "usd"),
            createdUtc: new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));
        var startedUtc = new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero);

        var subscription = TenantSubscription.Start(tenantId, plan, startedUtc);

        Assert.Equal(tenantId, subscription.TenantId);
        Assert.Equal(plan.Id, subscription.PlanSnapshot.BillingPlanId);
        Assert.Equal("GROWTH", subscription.PlanSnapshot.PlanCode);
        Assert.Equal(startedUtc.AddMonths(1), subscription.RenewsUtc);
        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
    }
}
