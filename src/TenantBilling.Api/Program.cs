using TenantBilling.Application;
using TenantBilling.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddProblemDetails()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

app.MapGet(
        "/",
        () => TypedResults.Ok(
            new
            {
                service = "Tenant Billing API",
                framework = "net9.0",
                status = "bootstrapped"
            }))
    .WithName("GetApiInfo");

app.MapGet(
        "/api/health",
        () => TypedResults.Ok(
            new
            {
                status = "ok"
            }))
    .WithName("GetHealth");

app.Run();

public partial class Program;
