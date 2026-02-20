using GA.TroutStocking.Application;
using GA.TroutStocking.Application.Abstractions;
using GA.TroutStocking.Domain;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace GA.TroutStocking.Application.Tests;

public sealed class WeeklyTroutStockingServiceTests
{
    private readonly Mock<IWeeklyTroutStockingReadRepository> _repository = new(MockBehavior.Strict);
    private readonly Mock<ILogger<WeeklyTroutStockingService>> _logger = new();

    [Fact]
    public async Task GetAllAsync_SortsByDateDescThenWaterBodyAsc()
    {
        var data = new[]
        {
            new WeeklyTroutStocking { Id = 1, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "B", County = "C1" },
            new WeeklyTroutStocking { Id = 2, StockingDate = new DateOnly(2024, 1, 2), WaterBody = "C", County = "C1" },
            new WeeklyTroutStocking { Id = 3, StockingDate = new DateOnly(2024, 1, 2), WaterBody = "A", County = "C1" },
        };

        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(data.OrderByDescending(x => x.StockingDate).ThenBy(x => x.WaterBody).ToArray());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.GetAllAsync(CancellationToken.None);

        results.Select(x => x.Id).Should().ContainInOrder(3, 2, 1);
        _repository.VerifyAll();
    }

    [Fact]
    public async Task GetLatestDateAsync_ReturnsOnlyMaxDate_SortedByWaterBodyAsc()
    {
        var data = new[]
        {
            new WeeklyTroutStocking { Id = 12, ReportDates = "2/16/2026 - 2/18/2026", StockingDate = new DateOnly(2026, 2, 16), WaterBody = "C", County = "C2" },
            new WeeklyTroutStocking { Id = 13, ReportDates = "2/16/2026 - 2/18/2026", StockingDate = new DateOnly(2026, 2, 18), WaterBody = "D", County = "C3" },
        };

        _repository.Setup(r => r.GetByLatestReportAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(data.OrderBy(x => x.WaterBody).ToArray());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.GetLatestReportAsync(CancellationToken.None);

        results.Select(x => x.Id).Should().ContainInOrder(12, 13);
        results.All(x => x.StockingDate == new DateOnly(2026, 2, 16) || x.StockingDate == new DateOnly(2026, 2, 18)).Should().BeTrue();
        results.All(x => x.ReportDates == "2/16/2026 - 2/18/2026").Should().BeTrue();
        _repository.VerifyAll();
    }

    [Fact]
    public async Task SearchAsync_AllNullOrBlank_ReturnsAll()
    {
        var query = new WeeklyTroutStockingQuery { Date = null, County = "  ", WaterBody = null };
        var data = new[]
        {
            new WeeklyTroutStocking { Id = 1, StockingDate = new DateOnly(2024, 1, 1), WaterBody = "A", County = "X" },
        };

        _repository.Setup(r => r.SearchAsync(
                It.Is<WeeklyTroutStockingQuery>(q => q.Date == null && q.WaterBody == null && q.County == "  "),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(data);

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.SearchAsync(query, CancellationToken.None);

        results.Should().HaveCount(1);
        _repository.VerifyAll();
    }

    [Fact]
    public async Task SearchAsync_DateOnly()
    {
        var query = new WeeklyTroutStockingQuery { Date = new DateOnly(2024, 2, 1) };

        _repository.Setup(r => r.SearchAsync(
                It.Is<WeeklyTroutStockingQuery>(q => q.Date == new DateOnly(2024, 2, 1)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WeeklyTroutStocking>());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.SearchAsync(query, CancellationToken.None);

        results.Should().BeEmpty();
        _repository.VerifyAll();
    }

    [Fact]
    public async Task SearchAsync_WaterBodyOnly()
    {
        var query = new WeeklyTroutStockingQuery { WaterBody = "Lanier" };

        _repository.Setup(r => r.SearchAsync(
                It.Is<WeeklyTroutStockingQuery>(q => q.WaterBody == "Lanier" && q.County == null && q.Date == null),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WeeklyTroutStocking>());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.SearchAsync(query, CancellationToken.None);

        results.Should().BeEmpty();
        _repository.VerifyAll();
    }

    [Fact]
    public async Task SearchAsync_CountyOnly()
    {
        var query = new WeeklyTroutStockingQuery { County = "Fulton" };

        _repository.Setup(r => r.SearchAsync(
                It.Is<WeeklyTroutStockingQuery>(q => q.County == "Fulton" && q.WaterBody == null && q.Date == null),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WeeklyTroutStocking>());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.SearchAsync(query, CancellationToken.None);

        results.Should().BeEmpty();
        _repository.VerifyAll();
    }

    [Fact]
    public async Task SearchAsync_DateAndWaterBodyAndCounty()
    {
        var query = new WeeklyTroutStockingQuery
        {
            Date = new DateOnly(2024, 3, 1),
            WaterBody = "Chattahoochee",
            County = "Fulton",
        };

        _repository.Setup(r => r.SearchAsync(
                It.Is<WeeklyTroutStockingQuery>(q =>
                    q.Date == new DateOnly(2024, 3, 1) &&
                    q.WaterBody == "Chattahoochee" &&
                    q.County == "Fulton"),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WeeklyTroutStocking>());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.SearchAsync(query, CancellationToken.None);

        results.Should().BeEmpty();
        _repository.VerifyAll();
    }

    [Fact]
    public async Task GetDistinctDatesAsync_OrdersDesc()
    {
        var dates = new[] { new DateOnly(2024, 1, 1), new DateOnly(2024, 2, 1) };

        _repository.Setup(r => r.GetDistinctDatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(dates.OrderByDescending(x => x).ToArray());

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.GetDistinctDatesAsync(CancellationToken.None);

        results.Should().ContainInOrder(new DateOnly(2024, 2, 1), new DateOnly(2024, 1, 1));
        _repository.VerifyAll();
    }

    [Fact]
    public async Task GetDistinctCountiesAsync_OrdersAsc()
    {
        _repository.Setup(r => r.GetDistinctCountiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { "A", "B" });

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.GetDistinctCountiesAsync(CancellationToken.None);

        results.Should().ContainInOrder("A", "B");
        _repository.VerifyAll();
    }

    [Fact]
    public async Task GetDistinctWaterBodiesAsync_OrdersAsc()
    {
        _repository.Setup(r => r.GetDistinctWaterBodiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { "A", "B" });

        var sut = new WeeklyTroutStockingService(_repository.Object, _logger.Object);

        var results = await sut.GetDistinctWaterBodiesAsync(CancellationToken.None);

        results.Should().ContainInOrder("A", "B");
        _repository.VerifyAll();
    }
}