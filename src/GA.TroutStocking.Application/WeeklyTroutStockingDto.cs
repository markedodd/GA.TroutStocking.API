namespace GA.TroutStocking.Application;

public sealed class WeeklyTroutStockingDto
{
    public short Id { get; init; }

    public string ReportDates { get; init; } = string.Empty;

    public DateOnly StockingDate { get; init; }

    public string County { get; init; } = string.Empty;

    public string WaterBody { get; init; } = string.Empty;

    public string? Notes { get; init; }
}