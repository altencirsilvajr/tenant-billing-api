using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Billing;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Billing;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.ApplicationTests;

internal sealed class InMemoryApplicationContext :
    ITenantRepository,
    ITenantUserRepository,
    IBillingPlanRepository,
    ITenantSubscriptionRepository,
    IAuditLogRepository,
    ITenantRequestContext,
    IClock,
    IUnitOfWork
{
    public List<Tenant> Tenants { get; } = [];

    public List<TenantUser> TenantUsers { get; } = [];

    public List<BillingPlan> BillingPlans { get; } = [];

    public List<TenantSubscription> TenantSubscriptions { get; } = [];

    public List<AuditLogEntry> AuditEntries { get; } = [];

    public Guid? TenantId { get; set; }

    public DateTimeOffset UtcNow { get; set; } = new(2026, 7, 8, 12, 0, 0, TimeSpan.Zero);

    public int SaveChangesCalls { get; private set; }

    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        Tenants.Add(tenant);
        return Task.CompletedTask;
    }

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken)
    {
        return Task.FromResult(Tenants.Any(tenant => tenant.Slug == slug));
    }

    public Task AddAsync(TenantUser user, CancellationToken cancellationToken)
    {
        TenantUsers.Add(user);
        return Task.CompletedTask;
    }

    public Task<bool> EmailExistsAsync(Guid tenantId, string email, CancellationToken cancellationToken)
    {
        return Task.FromResult(TenantUsers.Any(user => user.TenantId == tenantId && user.Email == email));
    }

    public Task AddAsync(BillingPlan plan, CancellationToken cancellationToken)
    {
        BillingPlans.Add(plan);
        return Task.CompletedTask;
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken)
    {
        return Task.FromResult(BillingPlans.Any(plan => plan.Code == code));
    }

    public Task AddAsync(TenantSubscription subscription, CancellationToken cancellationToken)
    {
        TenantSubscriptions.Add(subscription);
        return Task.CompletedTask;
    }

    public Task<TenantSubscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(TenantSubscriptions.SingleOrDefault(subscription => subscription.TenantId == tenantId));
    }

    public Task AppendAsync(AuditLogEntry entry, CancellationToken cancellationToken)
    {
        AuditEntries.Add(entry);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveChangesCalls++;
        return Task.CompletedTask;
    }

    Task<Tenant?> ITenantRepository.GetByIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Tenants.SingleOrDefault(tenant => tenant.Id == tenantId));
    }

    Task<BillingPlan?> IBillingPlanRepository.GetByIdAsync(Guid billingPlanId, CancellationToken cancellationToken)
    {
        return Task.FromResult(BillingPlans.SingleOrDefault(plan => plan.Id == billingPlanId));
    }
}
