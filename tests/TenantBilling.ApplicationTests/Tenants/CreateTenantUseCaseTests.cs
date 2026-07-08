using TenantBilling.Application.Tenants.CreateTenant;
using TenantBilling.ApplicationTests;

namespace TenantBilling.ApplicationTests.Tenants;

public sealed class CreateTenantUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_should_create_tenant_and_append_tenant_scoped_audit()
    {
        var context = new InMemoryApplicationContext();
        var useCase = new CreateTenantUseCase(context, context, context, context);

        var result = await useCase.ExecuteAsync(
            new CreateTenantCommand("Acme Holding", "acme-holding"),
            CancellationToken.None);

        Assert.Equal("acme-holding", result.Slug);
        Assert.Single(context.Tenants);
        Assert.Single(context.AuditEntries);
        Assert.Equal(result.TenantId, context.AuditEntries.Single().TenantId);
        Assert.Equal(1, context.SaveChangesCalls);
    }
}
