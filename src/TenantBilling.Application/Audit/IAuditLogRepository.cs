using TenantBilling.Domain.Audit;

namespace TenantBilling.Application.Audit;

public interface IAuditLogRepository
{
    Task AppendAsync(AuditLogEntry entry, CancellationToken cancellationToken);
}
