using TenantBilling.Domain.Tenancy;

namespace TenantBilling.DomainTests.Tenancy;

public sealed class TenantUserTests
{
    [Fact]
    public void Create_should_keep_tenant_boundary_and_normalize_email()
    {
        var tenantId = Guid.NewGuid();

        var user = TenantUser.Create(
            tenantId,
            email: "Owner@Acme.io",
            displayName: "Acme Owner",
            role: TenantUserRole.Owner,
            createdUtc: new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal(tenantId, user.TenantId);
        Assert.Equal("owner@acme.io", user.Email);
        Assert.Equal(TenantUserRole.Owner, user.Role);
    }
}
