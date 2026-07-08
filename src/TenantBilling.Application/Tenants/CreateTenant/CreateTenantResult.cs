namespace TenantBilling.Application.Tenants.CreateTenant;

public sealed record CreateTenantResult(Guid TenantId, string Name, string Slug);
