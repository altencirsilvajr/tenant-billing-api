using System.Text.Json;
using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Exceptions;
using TenantBilling.Application.Tenants;
using TenantBilling.Domain.Audit;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Application.TenantUsers.CreateTenantUser;

public sealed class CreateTenantUserUseCase
{
    private readonly ITenantRepository tenantRepository;
    private readonly ITenantUserRepository tenantUserRepository;
    private readonly IAuditLogRepository auditLogRepository;
    private readonly ITenantRequestContext tenantRequestContext;
    private readonly IClock clock;
    private readonly IUnitOfWork unitOfWork;

    public CreateTenantUserUseCase(
        ITenantRepository tenantRepository,
        ITenantUserRepository tenantUserRepository,
        IAuditLogRepository auditLogRepository,
        ITenantRequestContext tenantRequestContext,
        IClock clock,
        IUnitOfWork unitOfWork)
    {
        this.tenantRepository = tenantRepository;
        this.tenantUserRepository = tenantUserRepository;
        this.auditLogRepository = auditLogRepository;
        this.tenantRequestContext = tenantRequestContext;
        this.clock = clock;
        this.unitOfWork = unitOfWork;
    }

    public async Task<CreateTenantUserResult> ExecuteAsync(
        CreateTenantUserCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        TenantBoundary.RequireAccess(command.TenantId, tenantRequestContext.TenantId);

        var tenant = await tenantRepository.GetByIdAsync(command.TenantId, cancellationToken);

        if (tenant is null)
        {
            throw new EntityNotFoundException("Tenant", command.TenantId.ToString("N"));
        }

        var user = TenantUser.Create(
            command.TenantId,
            command.Email,
            command.DisplayName,
            command.Role,
            clock.UtcNow);

        if (await tenantUserRepository.EmailExistsAsync(user.TenantId, user.Email, cancellationToken))
        {
            throw new ConflictException($"Tenant user '{user.Email}' already exists for tenant '{tenant.Slug}'.");
        }

        await tenantUserRepository.AddAsync(user, cancellationToken);
        await auditLogRepository.AppendAsync(
            AuditLogEntry.Append(
                tenantId: user.TenantId,
                eventType: "tenant-user.created",
                entityType: nameof(TenantUser),
                entityId: user.Id.ToString("N"),
                actor: $"tenant:{user.TenantId:N}",
                payloadJson: JsonSerializer.Serialize(
                    new
                    {
                        user.Id,
                        user.TenantId,
                        user.Email,
                        user.Role
                    }),
                occurredUtc: clock.UtcNow),
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTenantUserResult(
            user.Id,
            user.TenantId,
            user.Email,
            user.DisplayName,
            user.Role);
    }
}
