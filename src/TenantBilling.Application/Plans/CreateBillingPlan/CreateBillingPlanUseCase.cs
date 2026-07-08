using System.Text.Json;
using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Billing;
using TenantBilling.Application.Exceptions;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Billing;

namespace TenantBilling.Application.Plans.CreateBillingPlan;

public sealed class CreateBillingPlanUseCase
{
    private readonly IBillingPlanRepository billingPlanRepository;
    private readonly IAuditLogRepository auditLogRepository;
    private readonly IClock clock;
    private readonly IUnitOfWork unitOfWork;

    public CreateBillingPlanUseCase(
        IBillingPlanRepository billingPlanRepository,
        IAuditLogRepository auditLogRepository,
        IClock clock,
        IUnitOfWork unitOfWork)
    {
        this.billingPlanRepository = billingPlanRepository;
        this.auditLogRepository = auditLogRepository;
        this.clock = clock;
        this.unitOfWork = unitOfWork;
    }

    public async Task<CreateBillingPlanResult> ExecuteAsync(
        CreateBillingPlanCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var plan = BillingPlan.Create(
            command.Code,
            command.Name,
            Money.Create(command.MonthlyAmount, command.Currency),
            clock.UtcNow);

        if (await billingPlanRepository.CodeExistsAsync(plan.Code, cancellationToken))
        {
            throw new ConflictException($"Billing plan code '{plan.Code}' already exists.");
        }

        await billingPlanRepository.AddAsync(plan, cancellationToken);
        await auditLogRepository.AppendAsync(
            AuditLogEntry.Append(
                tenantId: null,
                eventType: "billing-plan.created",
                entityType: nameof(BillingPlan),
                entityId: plan.Id.ToString("N"),
                actor: "platform",
                payloadJson: JsonSerializer.Serialize(
                    new
                    {
                        plan.Id,
                        plan.Code,
                        plan.Name,
                        Amount = plan.MonthlyPrice.Amount,
                        plan.MonthlyPrice.Currency
                    }),
                occurredUtc: clock.UtcNow),
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateBillingPlanResult(
            plan.Id,
            plan.Code,
            plan.Name,
            plan.MonthlyPrice.Amount,
            plan.MonthlyPrice.Currency);
    }
}
