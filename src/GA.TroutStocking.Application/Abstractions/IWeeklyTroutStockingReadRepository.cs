using GA.TroutStocking.Domain;

namespace GA.TroutStocking.Application.Abstractions;

public interface IWeeklyTroutStockingReadRepository
{
    Task<IReadOnlyList<WeeklyTroutStocking>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<WeeklyTroutStocking>> GetByLatestStockingDateAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<WeeklyTroutStocking>> SearchAsync(WeeklyTroutStockingQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<DateOnly>> GetDistinctDatesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetDistinctCountiesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetDistinctWaterBodiesAsync(CancellationToken cancellationToken);
}