using System.Text.Json;
using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Billing;
using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;

public sealed class SubscribeTenantToPlanUseCase
{
    private readonly ITenantRepository tenantRepository;
    private readonly IBillingPlanRepository billingPlanRepository;
    private readonly ITenantSubscriptionRepository tenantSubscriptionRepository;
    private readonly IAuditLogRepository auditLogRepository;
    private readonly ITenantRequestContext tenantRequestContext;
    private readonly IClock clock;
    private readonly IUnitOfWork unitOfWork;

    public SubscribeTenantToPlanUseCase(
        ITenantRepository tenantRepository,
        IBillingPlanRepository billingPlanRepository,
        ITenantSubscriptionRepository tenantSubscriptionRepository,
        IAuditLogRepository auditLogRepository,
        ITenantRequestContext tenantRequestContext,
        IClock clock,
        IUnitOfWork unitOfWork)
    {
        this.tenantRepository = tenantRepository;
        this.billingPlanRepository = billingPlanRepository;
        this.tenantSubscriptionRepository = tenantSubscriptionRepository;
        this.auditLogRepository = auditLogRepository;
        this.tenantRequestContext = tenantRequestContext;
        this.clock = clock;
        this.unitOfWork = unitOfWork;
    }

    public async Task<SubscribeTenantToPlanResult> ExecuteAsync(
        SubscribeTenantToPlanCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        TenantBoundary.RequireAccess(command.TenantId, tenantRequestContext.TenantId);

        var tenant = await tenantRepository.GetByIdAsync(command.TenantId, cancellationToken);

        if (tenant is null)
        {
            throw new EntityNotFoundException("Tenant", command.TenantId.ToString("N"));
        }

        var plan = await billingPlanRepository.GetByIdAsync(command.BillingPlanId, cancellationToken);

        if (plan is null)
        {
            throw new EntityNotFoundException("BillingPlan", command.BillingPlanId.ToString("N"));
        }

        var activeSubscription = await tenantSubscriptionRepository.GetActiveByTenantIdAsync(
            command.TenantId,
            cancellationToken);

        if (activeSubscription is not null)
        {
            throw new ConflictException($"Tenant '{tenant.Slug}' already has an active subscription.");
        }

        var subscription = TenantSubscription.Start(command.TenantId, plan, clock.UtcNow);

        await tenantSubscriptionRepository.AddAsync(subscription, cancellationToken);
        await auditLogRepository.AppendAsync(
            AuditLogEntry.Append(
                tenantId: command.TenantId,
                eventType: "tenant.subscription-started",
                entityType: nameof(TenantSubscription),
                entityId: subscription.Id.ToString("N"),
                actor: $"tenant:{command.TenantId:N}",
                payloadJson: JsonSerializer.Serialize(
                    new
                    {
                        SubscriptionId = subscription.Id,
                        subscription.TenantId,
                        BillingPlanId = plan.Id,
                        plan.Code
                    }),
                occurredUtc: clock.UtcNow),
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SubscribeTenantToPlanResult(
            subscription.Id,
            subscription.TenantId,
            subscription.PlanSnapshot.BillingPlanId,
            subscription.PlanSnapshot.PlanCode,
            subscription.StartedUtc,
            subscription.RenewsUtc);
    }
}
