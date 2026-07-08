using Microsoft.Extensions.DependencyInjection;
using TenantBilling.Application.Plans.CreateBillingPlan;
using TenantBilling.Application.Subscriptions.GetTenantSubscription;
using TenantBilling.Application.Subscriptions.SubscribeTenantToPlan;
using TenantBilling.Application.Tenants.CreateTenant;
using TenantBilling.Application.TenantUsers.CreateTenantUser;

namespace TenantBilling.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateTenantUseCase>();
        services.AddScoped<CreateTenantUserUseCase>();
        services.AddScoped<CreateBillingPlanUseCase>();
        services.AddScoped<SubscribeTenantToPlanUseCase>();
        services.AddScoped<GetTenantSubscriptionUseCase>();

        return services;
    }
}
