using TenantBilling.Application.Exceptions;
using TenantBilling.Application.TenantUsers.CreateTenantUser;
using TenantBilling.ApplicationTests;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.ApplicationTests.TenantUsers;

public sealed class CreateTenantUserUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_should_reject_cross_tenant_access()
    {
        var tenant = Tenant.Create("Acme", "acme", new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));
        var context = new InMemoryApplicationContext
        {
            TenantId = Guid.NewGuid()
        };

        context.Tenants.Add(tenant);

        var useCase = new CreateTenantUserUseCase(context, context, context, context, context, context);

        var action = () => useCase.ExecuteAsync(
            new CreateTenantUserCommand(tenant.Id, "owner@acme.io", "Acme Owner", TenantUserRole.Owner),
            CancellationToken.None);

        await Assert.ThrowsAsync<TenantBoundaryViolationException>(action);
    }

    [Fact]
    public async Task ExecuteAsync_should_create_tenant_user_inside_boundary()
    {
        var tenant = Tenant.Create("Acme", "acme", new DateTimeOffset(2026, 7, 8, 12, 0, 0, TimeSpan.Zero));
        var context = new InMemoryApplicationContext
        {
            TenantId = tenant.Id
        };

        context.Tenants.Add(tenant);

        var useCase = new CreateTenantUserUseCase(context, context, context, context, context, context);

        var result = await useCase.ExecuteAsync(
            new CreateTenantUserCommand(tenant.Id, "owner@acme.io", "Acme Owner", TenantUserRole.Owner),
            CancellationToken.None);

        Assert.Equal(tenant.Id, result.TenantId);
        Assert.Single(context.TenantUsers);
        Assert.Single(context.AuditEntries);
    }
}
