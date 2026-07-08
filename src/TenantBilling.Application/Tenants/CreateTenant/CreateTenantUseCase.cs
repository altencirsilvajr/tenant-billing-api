using System.Text.Json;
using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Application.Tenants.CreateTenant;

public sealed class CreateTenantUseCase
{
    private readonly ITenantRepository tenantRepository;
    private readonly IAuditLogRepository auditLogRepository;
    private readonly IClock clock;
    private readonly IUnitOfWork unitOfWork;

    public CreateTenantUseCase(
        ITenantRepository tenantRepository,
        IAuditLogRepository auditLogRepository,
        IClock clock,
        IUnitOfWork unitOfWork)
    {
        this.tenantRepository = tenantRepository;
        this.auditLogRepository = auditLogRepository;
        this.clock = clock;
        this.unitOfWork = unitOfWork;
    }

    public async Task<CreateTenantResult> ExecuteAsync(
        CreateTenantCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var tenant = Tenant.Create(command.Name, command.Slug, clock.UtcNow);

        if (await tenantRepository.SlugExistsAsync(tenant.Slug, cancellationToken))
        {
            throw new ConflictException($"Tenant slug '{tenant.Slug}' already exists.");
        }

        await tenantRepository.AddAsync(tenant, cancellationToken);
        await auditLogRepository.AppendAsync(
            AuditLogEntry.Append(
                tenantId: tenant.Id,
                eventType: "tenant.created",
                entityType: nameof(Tenant),
                entityId: tenant.Id.ToString("N"),
                actor: "platform",
                payloadJson: JsonSerializer.Serialize(
                    new
                    {
                        tenant.Id,
                        tenant.Name,
                        tenant.Slug
                    }),
                occurredUtc: clock.UtcNow),
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTenantResult(tenant.Id, tenant.Name, tenant.Slug);
    }
}
