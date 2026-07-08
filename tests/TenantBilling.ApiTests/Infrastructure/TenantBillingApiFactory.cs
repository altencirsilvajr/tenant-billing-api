using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TenantBilling.Infrastructure.Persistence;

namespace TenantBilling.ApiTests.Infrastructure;

public sealed class TenantBillingApiFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(
            services =>
            {
                services.RemoveAll<DbContextOptions<TenantBillingDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TenantBillingDbContext>>();
                services.RemoveAll<TenantBillingDbContext>();

                connection = new SqliteConnection("DataSource=:memory:");
                connection.Open();

                services.AddSingleton(connection);
                services.AddDbContext<TenantBillingDbContext>(
                    (serviceProvider, options) =>
                    {
                        options.UseSqlite(serviceProvider.GetRequiredService<SqliteConnection>());
                        options.UseSnakeCaseNamingConvention();
                    });

                using var scope = services.BuildServiceProvider().CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TenantBillingDbContext>();
                dbContext.Database.EnsureCreated();
            });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        connection?.Dispose();
    }
}
