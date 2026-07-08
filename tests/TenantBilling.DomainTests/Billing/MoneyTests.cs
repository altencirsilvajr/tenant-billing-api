using TenantBilling.Domain.Billing;

namespace TenantBilling.DomainTests.Billing;

public sealed class MoneyTests
{
    [Fact]
    public void Create_should_reject_non_positive_amount()
    {
        var action = () => Money.Create(0m, "USD");

        var exception = Assert.Throws<ArgumentOutOfRangeException>(action);

        Assert.Equal("amount", exception.ParamName);
    }
}
