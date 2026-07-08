using TenantBilling.Domain.Billing;

namespace TenantBilling.DomainTests.Billing;

public sealed class BillingPlanTests
{
    [Fact]
    public void Create_should_normalize_code_and_keep_monthly_price()
    {
        var plan = BillingPlan.Create(
            code: "starter-br",
            name: "Starter Brasil",
            monthlyPrice: Money.Create(49.9m, "brl"),
            createdUtc: new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal("STARTER-BR", plan.Code);
        Assert.Equal(49.90m, plan.MonthlyPrice.Amount);
        Assert.Equal("BRL", plan.MonthlyPrice.Currency);
    }
}
