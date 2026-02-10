namespace GA.TroutStocking.Application;

public sealed class WeeklyTroutStockingQuery
{
    public DateOnly? Date { get; init; }

    public string? County { get; init; }

    public string? WaterBody { get; init; }
}