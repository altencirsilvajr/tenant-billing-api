using TenantBilling.Application.Exceptions;

namespace TenantBilling.Application.Tenants;

public static class TenantBoundary
{
    public static void RequireAccess(Guid requestedTenantId, Guid? currentTenantId)
    {
        if (requestedTenantId == Guid.Empty)
        {
            throw new ArgumentException("Requested tenant id is required.", nameof(requestedTenantId));
        }

        if (currentTenantId is null || currentTenantId.Value != requestedTenantId)
        {
            throw new TenantBoundaryViolationException(requestedTenantId, currentTenantId);
        }
    }
}
