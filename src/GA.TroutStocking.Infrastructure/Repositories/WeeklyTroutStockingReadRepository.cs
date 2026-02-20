using GA.TroutStocking.Application;
using GA.TroutStocking.Application.Abstractions;
using GA.TroutStocking.Domain;
using GA.TroutStocking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GA.TroutStocking.Infrastructure.Repositories;

public sealed class WeeklyTroutStockingReadRepository(GaTroutDbContext dbContext) : IWeeklyTroutStockingReadRepository
{
    public async Task<IReadOnlyList<WeeklyTroutStocking>> GetAllAsync(CancellationToken cancellationToken)
        => await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .OrderByDescending(x => x.StockingDate)
            .ThenBy(x => x.WaterBody)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WeeklyTroutStocking>> GetByLatestReportAsync(CancellationToken cancellationToken)
    {
        var latestDate = await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .MaxAsync(x => (DateOnly?)x.StockingDate, cancellationToken);

        if (latestDate is null)
        {
            return Array.Empty<WeeklyTroutStocking>();
        }

        var latestReportDates = await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .Where(x => x.StockingDate == latestDate.Value)
            .Select(x => x.ReportDates)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(latestReportDates))
        {
            return Array.Empty<WeeklyTroutStocking>();
        }

        return await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .Where(x => x.ReportDates == latestReportDates)
            .OrderByDescending(x => x.StockingDate)
            .ThenBy(x => x.WaterBody)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WeeklyTroutStocking>> SearchAsync(WeeklyTroutStockingQuery query, CancellationToken cancellationToken)
    {
        IQueryable<WeeklyTroutStocking> q = dbContext.WeeklyTroutStockings.AsNoTracking();

        if (query.Date is not null)
        {
            q = q.Where(x => x.StockingDate == query.Date.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.County))
        {
            var county = query.County.Trim().ToUpper();
            q = q.Where(x => x.County.ToUpper() == county);
        }

        if (!string.IsNullOrWhiteSpace(query.WaterBody))
        {
            var waterBody = query.WaterBody.Trim().ToUpper();
            q = q.Where(x => x.WaterBody.ToUpper() == waterBody);
        }

        return await q
            .OrderByDescending(x => x.StockingDate)
            .ThenBy(x => x.WaterBody)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DateOnly>> GetDistinctDatesAsync(CancellationToken cancellationToken)
        => await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .Select(x => x.StockingDate)
            .Distinct()
            .OrderByDescending(x => x)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetDistinctCountiesAsync(CancellationToken cancellationToken)
        => await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .Select(x => x.County)
            .Where(x => x != null && x != string.Empty)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetDistinctWaterBodiesAsync(CancellationToken cancellationToken)
        => await dbContext.WeeklyTroutStockings
            .AsNoTracking()
            .Select(x => x.WaterBody)
            .Where(x => x != null && x != string.Empty)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);
}