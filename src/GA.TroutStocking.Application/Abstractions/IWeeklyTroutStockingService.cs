namespace GA.TroutStocking.Application.Abstractions;

public interface IWeeklyTroutStockingService
{
    Task<IReadOnlyList<WeeklyTroutStockingDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<WeeklyTroutStockingDto>> GetLatestReportAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<WeeklyTroutStockingDto>> SearchAsync(WeeklyTroutStockingQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<DateOnly>> GetDistinctDatesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetDistinctCountiesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetDistinctWaterBodiesAsync(CancellationToken cancellationToken);
}