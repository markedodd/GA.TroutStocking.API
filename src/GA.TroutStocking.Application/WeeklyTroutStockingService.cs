using GA.TroutStocking.Application.Abstractions;
using GA.TroutStocking.Domain;
using Microsoft.Extensions.Logging;

namespace GA.TroutStocking.Application;

public sealed class WeeklyTroutStockingService(
    IWeeklyTroutStockingReadRepository repository,
    ILogger<WeeklyTroutStockingService> logger) : IWeeklyTroutStockingService
{
    public async Task<IReadOnlyList<WeeklyTroutStockingDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Service: GetAllAsync called");
        var results = await repository.GetAllAsync(cancellationToken);

        logger.LogInformation("Service: GetAllAsync returned {Count} records", results.Count);
        return results.Select(Map).ToArray();
    }

    public async Task<IReadOnlyList<WeeklyTroutStockingDto>> GetLatestDateAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Service: GetLatestDateAsync called");
        var results = await repository.GetByLatestStockingDateAsync(cancellationToken);

        logger.LogInformation("Service: GetLatestDateAsync returned {Count} records", results.Count);
        return results.Select(Map).ToArray();
    }

    public async Task<IReadOnlyList<WeeklyTroutStockingDto>> SearchAsync(WeeklyTroutStockingQuery query, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Service: SearchAsync called with Date={Date}, County={County}, WaterBody={WaterBody}",
            query.Date,
            query.County,
            query.WaterBody);

        var results = await repository.SearchAsync(query, cancellationToken);

        logger.LogInformation("Service: SearchAsync returned {Count} records", results.Count);
        return results.Select(Map).ToArray();
    }

    public Task<IReadOnlyList<DateOnly>> GetDistinctDatesAsync(CancellationToken cancellationToken)
        => repository.GetDistinctDatesAsync(cancellationToken);

    public Task<IReadOnlyList<string>> GetDistinctCountiesAsync(CancellationToken cancellationToken)
        => repository.GetDistinctCountiesAsync(cancellationToken);

    public Task<IReadOnlyList<string>> GetDistinctWaterBodiesAsync(CancellationToken cancellationToken)
        => repository.GetDistinctWaterBodiesAsync(cancellationToken);

    private static WeeklyTroutStockingDto Map(WeeklyTroutStocking entity)
        => new()
        {
            Id = entity.Id,
            ReportDates = entity.ReportDates,
            StockingDate = entity.StockingDate,
            County = entity.County,
            WaterBody = entity.WaterBody,
            Notes = entity.Notes,
        };
}