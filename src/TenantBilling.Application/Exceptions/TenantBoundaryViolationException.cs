namespace TenantBilling.Application.Exceptions;

public sealed class TenantBoundaryViolationException : Exception
{
    public TenantBoundaryViolationException(Guid requestedTenantId, Guid? currentTenantId)
        : base("The current tenant context cannot access the requested tenant resource.")
    {
        RequestedTenantId = requestedTenantId;
        CurrentTenantId = currentTenantId;
    }

    public Guid RequestedTenantId { get; }

    public Guid? CurrentTenantId { get; }
}
