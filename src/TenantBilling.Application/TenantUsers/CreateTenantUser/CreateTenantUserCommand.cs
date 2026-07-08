using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Application.TenantUsers.CreateTenantUser;

public sealed record CreateTenantUserCommand(
    Guid TenantId,
    string Email,
    string DisplayName,
    TenantUserRole Role);
