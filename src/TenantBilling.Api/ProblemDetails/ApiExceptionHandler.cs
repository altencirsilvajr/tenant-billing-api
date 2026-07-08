using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TenantBilling.Application.Exceptions;

namespace TenantBilling.Api.ProblemDetails;

public static class ApiExceptionHandler
{
    public static Task HandleAsync(HttpContext context)
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Instance = context.Request.Path
        };

        switch (exception)
        {
            case ConflictException conflictException:
                problemDetails.Status = StatusCodes.Status409Conflict;
                problemDetails.Title = "Conflict";
                problemDetails.Detail = conflictException.Message;
                break;

            case EntityNotFoundException notFoundException:
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Title = "Not Found";
                problemDetails.Detail = notFoundException.Message;
                break;

            case TenantBoundaryViolationException tenantBoundaryViolationException:
                problemDetails.Status = StatusCodes.Status403Forbidden;
                problemDetails.Title = "Tenant Boundary Violation";
                problemDetails.Detail = tenantBoundaryViolationException.Message;
                problemDetails.Extensions["requestedTenantId"] = tenantBoundaryViolationException.RequestedTenantId;
                problemDetails.Extensions["currentTenantId"] = tenantBoundaryViolationException.CurrentTenantId;
                break;

            case ArgumentException argumentException:
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Bad Request";
                problemDetails.Detail = argumentException.Message;
                break;

            default:
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                problemDetails.Title = "Internal Server Error";
                problemDetails.Detail = "An unexpected error occurred.";
                break;
        }

        context.Response.StatusCode = problemDetails.Status.Value;

        return TypedResults.Problem(problemDetails).ExecuteAsync(context);
    }
}
