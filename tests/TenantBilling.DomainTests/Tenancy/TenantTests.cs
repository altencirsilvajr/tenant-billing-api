using TenantBilling.Domain.Tenancy;

namespace TenantBilling.DomainTests.Tenancy;

public sealed class TenantTests
{
    [Fact]
    public void Create_should_normalize_slug()
    {
        var tenant = Tenant.Create(
            name: "Acme Holding",
            slug: "Acme-Holding",
            createdUtc: new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal("Acme Holding", tenant.Name);
        Assert.Equal("acme-holding", tenant.Slug);
    }
}
