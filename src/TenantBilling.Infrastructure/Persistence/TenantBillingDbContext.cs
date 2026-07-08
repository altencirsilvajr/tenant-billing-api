using Microsoft.EntityFrameworkCore;
using TenantBilling.Application.Abstractions;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Billing;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Infrastructure.Persistence;

public sealed class TenantBillingDbContext : DbContext, IUnitOfWork
{
    public TenantBillingDbContext(DbContextOptions<TenantBillingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<TenantUser> TenantUsers => Set<TenantUser>();

    public DbSet<BillingPlan> BillingPlans => Set<BillingPlan>();

    public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();

    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TenantBillingDbContext).Assembly);
    }

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        await SaveChangesAsync(cancellationToken);
    }
}
