using System.Text.Json;
using System.Text.Json.Serialization;
using TenantBilling.Api.Components;
using TenantBilling.Api.Endpoints;
using TenantBilling.Api.ProblemDetails;
using TenantBilling.Api.Tenancy;
using TenantBilling.Application;
using TenantBilling.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureHttpJsonOptions(
    options =>
    {
        options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });
builder.Services
    .AddProblemDetails()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(ApiExceptionHandler.HandleAsync));
app.UseMiddleware<TenantRequestContextMiddleware>();

app.UseStaticFiles();
app.UseAntiforgery();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "TenantBilling.Api v1"));
}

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

var api = app.MapGroup("/api");
api.MapTenantEndpoints();
api.MapPlanEndpoints();
api.MapSubscriptionEndpoints();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program;
