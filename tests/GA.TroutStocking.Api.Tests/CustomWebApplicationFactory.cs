using GA.TroutStocking.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GA.TroutStocking.Api.Tests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GaTroutDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            // Use a fixed database name per test host so all contexts resolve the same store.
            var dbName = "ApiTests-" + Guid.NewGuid();

            services.AddDbContextFactory<GaTroutDbContext>(options =>
                options.UseInMemoryDatabase(dbName));

            // Also register DbContext itself so existing code that injects GaTroutDbContext continues to work.
            services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<GaTroutDbContext>>().CreateDbContext());

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();

            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<GaTroutDbContext>>();
            using var db = factory.CreateDbContext();

            db.Database.EnsureCreated();
            Seed(db);
        });
    }

    private static void Seed(GaTroutDbContext db)
    {
        db.WeeklyTroutStockings.AddRange(
            new()
            {
                Id = 1,
                ReportDates = "01/01/2026 - 01/05/2026",
                StockingDate = new DateOnly(2026, 1, 1),
                WaterBody = "B",
                County = "Fulton",
            },
            new()
            {
                Id = 2,
                ReportDates = "01/02/2026 - 01/06/2026",
                StockingDate = new DateOnly(2026, 1, 2),
                WaterBody = "A",
                County = "Fulton",
            },
            new()
            {
                Id = 3,
                ReportDates = "01/02/2026 - 01/06/2026",
                StockingDate = new DateOnly(2026, 1, 3),
                WaterBody = "C",
                County = "Cherokee",
            },
            new()
            {
                Id = 4,
                ReportDates = "01/02/2026 - 01/06/2026",
                StockingDate = new DateOnly(2026, 1, 3),
                WaterBody = "D",
                County = "Cherokee",
            },
            new()
            {
                Id = 5,
                ReportDates = "2/16/2026 - 2/18/2026",
                StockingDate = new DateOnly(2026, 2, 16),
                WaterBody = "F",
                County = "Cherokee",
            },
            new()
            {
                Id = 6,
                ReportDates = "2/16/2026 - 2/18/2026",
                StockingDate = new DateOnly(2026, 2, 18),
                WaterBody = "E",
                County = "York",
            });
        db.SaveChanges();
    }
}