using FluentAssertions;
using GA.TroutStocking.Application;
using GA.TroutStocking.Domain;
using GA.TroutStocking.Infrastructure.Data;
using GA.TroutStocking.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GA.TroutStocking.Infrastructure.Tests;

public sealed class WeeklyTroutStockingReadRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsSorted()
    {
        await using var db = CreateDb();
        db.WeeklyTroutStockings.AddRange(
            new() { Id = 1, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "B", County = "X" },
            new() { Id = 2, StockingDate = new DateOnly(2024, 1, 2), WaterBody = "C", County = "X" },
            new() { Id = 3, StockingDate = new DateOnly(2024, 1, 2), WaterBody = "A", County = "X" });
        await db.SaveChangesAsync();

        var repo = new WeeklyTroutStockingReadRepository(db);

        var results = await repo.GetAllAsync(CancellationToken.None);

        results.Select(x => x.Id).Should().ContainInOrder(3, 2, 1);
    }

    [Fact]
    public async Task GetByLatestStockingDateAsync_ReturnsOnlyLatestSortedByWaterBody()
    {
        await using var db = CreateDb();
        db.WeeklyTroutStockings.AddRange(
            new() { Id = 1, ReportDates = "1/2/2026 - 1/6/2026", StockingDate = new DateOnly(2024, 1, 1), WaterBody = "B", County = "X" },
            new() { Id = 2, ReportDates = "1/2/2026 - 1/6/2026", StockingDate = new DateOnly(2024, 1, 2), WaterBody = "B", County = "X" },
            new() { Id = 3, ReportDates = "1/2/2026 - 1/6/2026", StockingDate = new DateOnly(2024, 1, 2), WaterBody = "A", County = "X" },

            new() { Id = 12, ReportDates = "2/16/2026 - 2/18/2026", StockingDate = new DateOnly(2026, 2, 16), WaterBody = "D", County = "C2" },
            new() { Id = 13, ReportDates = "2/16/2026 - 2/18/2026", StockingDate = new DateOnly(2026, 2, 18), WaterBody = "C", County = "C3" });

        await db.SaveChangesAsync();

        var repo = new WeeklyTroutStockingReadRepository(db);

        var results = await repo.GetByLatestReportAsync(CancellationToken.None);

        results.Should().HaveCount(2);
        results.All(x => x.StockingDate == new DateOnly(2026, 2, 16) || x.StockingDate == new DateOnly(2026, 2, 18)).Should().BeTrue();
        results.All(x => x.ReportDates == "2/16/2026 - 2/18/2026").Should().BeTrue();
        results.Select(x => x.WaterBody).Should().ContainInOrder("C", "D");
    }

    [Fact]
    public async Task SearchAsync_CaseInsensitiveFilters_WorkDeterministically()
    {
        await using var db = CreateDb();
        db.WeeklyTroutStockings.AddRange(
            new() { Id = 1, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "Lanier", County = "Fulton" },
            new() { Id = 2, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "LANIER", County = "FULTON" },
            new() { Id = 3, StockingDate = new DateOnly(2024, 1, 2), WaterBody = "Other", County = "Fulton" });
        await db.SaveChangesAsync();

        var repo = new WeeklyTroutStockingReadRepository(db);

        var results = await repo.SearchAsync(
            new WeeklyTroutStockingQuery { Date = new DateOnly(2024, 1, 1), WaterBody = "lanier", County = "fulton" },
            CancellationToken.None);

        results.Select(x => x.Id).Should().BeEquivalentTo(new short[] { 1, 2 });
    }

    [Fact]
    public async Task DistinctQueries_ReturnSorted()
    {
        await using var db = CreateDb();
        db.WeeklyTroutStockings.AddRange(
            new() { Id = 1, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "B", County = "B" },
            new() { Id = 2, StockingDate = new DateOnly(2024, 2, 1), WaterBody = "A", County = "A" },
            new() { Id = 3, StockingDate = new DateOnly(2024, 2, 1), WaterBody = "A", County = "A" });
        await db.SaveChangesAsync();

        var repo = new WeeklyTroutStockingReadRepository(db);

        var dates = await repo.GetDistinctDatesAsync(CancellationToken.None);
        dates.Should().ContainInOrder(new DateOnly(2024, 2, 1), new DateOnly(2024, 1, 1));

        var counties = await repo.GetDistinctCountiesAsync(CancellationToken.None);
        counties.Should().ContainInOrder("A", "B");

        var waterBodies = await repo.GetDistinctWaterBodiesAsync(CancellationToken.None);
        waterBodies.Should().ContainInOrder("A", "B");
    }

    private static GaTroutDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<GaTroutDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GaTroutDbContext(options);
    }
}