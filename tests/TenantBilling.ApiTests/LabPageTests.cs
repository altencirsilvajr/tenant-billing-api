using TenantBilling.ApiTests.Infrastructure;

namespace TenantBilling.ApiTests;

public sealed class LabPageTests
{
    [Fact]
    public async Task Lab_page_should_render_visual_flow_entrypoint()
    {
        using var factory = new TenantBillingApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/lab");
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        Assert.Contains("Executar o fluxo do tenant billing visualmente", body);
        Assert.Contains("Rodar fluxo completo", body);
        Assert.Contains("Testar violacao entre tenants", body);
    }
}
