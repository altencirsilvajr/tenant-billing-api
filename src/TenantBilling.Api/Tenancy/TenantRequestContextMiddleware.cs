using Microsoft.AspNetCore.Mvc;
using TenantBilling.Infrastructure.Tenancy;

namespace TenantBilling.Api.Tenancy;

public sealed class TenantRequestContextMiddleware
{
    public const string HeaderName = "X-Tenant-Id";

    private readonly RequestDelegate next;

    public TenantRequestContextMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantRequestContext tenantRequestContext)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out var values))
        {
            if (values.Count != 1 || !Guid.TryParse(values[0], out var tenantId))
            {
                var problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = $"Header '{HeaderName}' must contain a single valid GUID.",
                    Instance = context.Request.Path
                };

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await TypedResults.Problem(problemDetails).ExecuteAsync(context);
                return;
            }

            tenantRequestContext.TenantId = tenantId;
        }

        await next(context);
    }
}
