using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TenantBilling.Application.Abstractions;
using TenantBilling.Application.Audit;
using TenantBilling.Application.Billing;
using TenantBilling.Application.Tenants;
using TenantBilling.Infrastructure.Persistence;
using TenantBilling.Infrastructure.Persistence.Repositories;
using TenantBilling.Infrastructure.Tenancy;
using TenantBilling.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;

namespace TenantBilling.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TenantBilling");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<TenantBillingDbContext>(
            options =>
            {
                options.UseNpgsql(connectionString);
                options.UseSnakeCaseNamingConvention();
            });

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<TenantBillingDbContext>());
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<ITenantUserRepository, TenantUserRepository>();
        services.AddScoped<IBillingPlanRepository, BillingPlanRepository>();
        services.AddScoped<ITenantSubscriptionRepository, TenantSubscriptionRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IClock, SystemClock>();
        services.AddScoped<TenantRequestContext>();
        services.AddScoped<ITenantRequestContext>(serviceProvider => serviceProvider.GetRequiredService<TenantRequestContext>());

        return services;
    }
}
