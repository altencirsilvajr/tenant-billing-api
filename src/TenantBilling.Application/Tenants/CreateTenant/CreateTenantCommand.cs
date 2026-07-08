namespace TenantBilling.Application.Tenants.CreateTenant;

public sealed record CreateTenantCommand(string Name, string Slug);
