using TenantBilling.Application.Audit;
using TenantBilling.Domain.Audit;

namespace TenantBilling.Infrastructure.Persistence.Repositories;

public sealed class AuditLogRepository : IAuditLogRepository
{
    private readonly TenantBillingDbContext dbContext;

    public AuditLogRepository(TenantBillingDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task AppendAsync(AuditLogEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);

        return dbContext.AuditLogEntries.AddAsync(entry, cancellationToken).AsTask();
    }
}
