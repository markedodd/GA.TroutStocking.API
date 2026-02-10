namespace GA.TroutStocking.Domain;

public sealed class WeeklyTroutStocking
{
    public short Id { get; set; }

    public string ReportDates { get; set; } = string.Empty;

    public DateOnly StockingDate { get; set; }

    public string County { get; set; } = string.Empty;

    public string WaterBody { get; set; } = string.Empty;

    public string? Notes { get; set; }
}