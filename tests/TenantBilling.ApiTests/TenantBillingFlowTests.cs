using System.Net;
using System.Net.Http.Json;
using TenantBilling.ApiTests.Infrastructure;

namespace TenantBilling.ApiTests;

public sealed class TenantBillingFlowTests
{
    [Fact]
    public async Task Tenant_can_create_user_subscribe_and_query_current_subscription()
    {
        using var factory = new TenantBillingApiFactory();
        using var client = factory.CreateClient();

        var tenant = await CreateTenantAsync(client, "Acme", "acme");
        var plan = await CreatePlanAsync(client, "starter", "Starter", 49.9m, "BRL");

        using var createUserRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/tenants/{tenant.TenantId}/users")
        {
            Content = JsonContent.Create(
                new
                {
                    email = "owner@acme.io",
                    displayName = "Acme Owner",
                    role = "owner"
                })
        };
        createUserRequest.Headers.Add("X-Tenant-Id", tenant.TenantId.ToString());

        var createUserResponse = await client.SendAsync(createUserRequest);
        createUserResponse.EnsureSuccessStatusCode();

        using var subscribeRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/tenants/{tenant.TenantId}/subscriptions")
        {
            Content = JsonContent.Create(
                new
                {
                    billingPlanId = plan.BillingPlanId
                })
        };
        subscribeRequest.Headers.Add("X-Tenant-Id", tenant.TenantId.ToString());

        var subscribeResponse = await client.SendAsync(subscribeRequest);
        subscribeResponse.EnsureSuccessStatusCode();

        using var getSubscriptionRequest = new HttpRequestMessage(
            HttpMethod.Get,
            $"/api/tenants/{tenant.TenantId}/subscriptions/current");
        getSubscriptionRequest.Headers.Add("X-Tenant-Id", tenant.TenantId.ToString());

        var getSubscriptionResponse = await client.SendAsync(getSubscriptionRequest);
        getSubscriptionResponse.EnsureSuccessStatusCode();

        var subscription = await getSubscriptionResponse.Content.ReadFromJsonAsync<GetTenantSubscriptionResponse>();

        Assert.NotNull(subscription);
        Assert.Equal(tenant.TenantId, subscription.TenantId);
        Assert.Equal(plan.BillingPlanId, subscription.BillingPlanId);
        Assert.Equal("STARTER", subscription.PlanCode);
    }

    [Fact]
    public async Task Cross_tenant_user_creation_should_return_forbidden()
    {
        using var factory = new TenantBillingApiFactory();
        using var client = factory.CreateClient();

        var tenantA = await CreateTenantAsync(client, "Acme", "acme");
        var tenantB = await CreateTenantAsync(client, "Globex", "globex");

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/tenants/{tenantA.TenantId}/users")
        {
            Content = JsonContent.Create(
                new
                {
                    email = "owner@acme.io",
                    displayName = "Acme Owner",
                    role = "owner"
                })
        };
        request.Headers.Add("X-Tenant-Id", tenantB.TenantId.ToString());

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static async Task<CreateTenantResponse> CreateTenantAsync(
        HttpClient client,
        string name,
        string slug)
    {
        var response = await client.PostAsJsonAsync(
            "/api/tenants",
            new
            {
                name,
                slug
            });

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<CreateTenantResponse>())!;
    }

    private static async Task<CreateBillingPlanResponse> CreatePlanAsync(
        HttpClient client,
        string code,
        string name,
        decimal monthlyAmount,
        string currency)
    {
        var response = await client.PostAsJsonAsync(
            "/api/plans",
            new
            {
                code,
                name,
                monthlyAmount,
                currency
            });

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<CreateBillingPlanResponse>())!;
    }

    public sealed record CreateTenantResponse(Guid TenantId, string Name, string Slug);

    public sealed record CreateBillingPlanResponse(
        Guid BillingPlanId,
        string Code,
        string Name,
        decimal MonthlyAmount,
        string Currency);

    public sealed record GetTenantSubscriptionResponse(
        Guid SubscriptionId,
        Guid TenantId,
        Guid BillingPlanId,
        string PlanCode,
        string PlanName,
        decimal MonthlyAmount,
        string Currency,
        string Status,
        DateTimeOffset StartedUtc,
        DateTimeOffset RenewsUtc);
}
