using TenantBilling.Application.Tenants.CreateTenant;
using TenantBilling.Application.TenantUsers.CreateTenantUser;
using TenantBilling.Domain.Tenancy;

namespace TenantBilling.Api.Endpoints;

public static class TenantEndpoints
{
    public static RouteGroupBuilder MapTenantEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost(
                "/tenants",
                async (
                    CreateTenantRequest request,
                    CreateTenantUseCase useCase,
                    CancellationToken cancellationToken) =>
                {
                    var result = await useCase.ExecuteAsync(
                        new CreateTenantCommand(request.Name, request.Slug),
                        cancellationToken);

                    return TypedResults.Created(
                        $"/api/tenants/{result.TenantId}",
                        new CreateTenantResponse(result.TenantId, result.Name, result.Slug));
                })
            .WithName("CreateTenant")
            .WithTags("Tenants")
            .WithOpenApi();

        group.MapPost(
                "/tenants/{tenantId:guid}/users",
                async (
                    Guid tenantId,
                    CreateTenantUserRequest request,
                    CreateTenantUserUseCase useCase,
                    CancellationToken cancellationToken) =>
                {
                    var result = await useCase.ExecuteAsync(
                        new CreateTenantUserCommand(
                            tenantId,
                            request.Email,
                            request.DisplayName,
                            request.Role),
                        cancellationToken);

                    return TypedResults.Created(
                        $"/api/tenants/{tenantId}/users/{result.UserId}",
                        new CreateTenantUserResponse(
                            result.UserId,
                            result.TenantId,
                            result.Email,
                            result.DisplayName,
                            result.Role));
                })
            .WithName("CreateTenantUser")
            .WithTags("Tenants")
            .WithOpenApi();

        return group;
    }

    public sealed record CreateTenantRequest(string Name, string Slug);

    public sealed record CreateTenantResponse(Guid TenantId, string Name, string Slug);

    public sealed record CreateTenantUserRequest(
        string Email,
        string DisplayName,
        TenantUserRole Role);

    public sealed record CreateTenantUserResponse(
        Guid UserId,
        Guid TenantId,
        string Email,
        string DisplayName,
        TenantUserRole Role);
}
