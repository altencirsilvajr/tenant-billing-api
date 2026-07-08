using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Application.TenantUsers.CreateTenantUser;

public sealed record CreateTenantUserResult(
    Guid UserId,
    Guid TenantId,
    string Email,
    string DisplayName,
    TenantUserRole Role);
