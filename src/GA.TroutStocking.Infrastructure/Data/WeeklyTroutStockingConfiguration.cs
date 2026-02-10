using GA.TroutStocking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GA.TroutStocking.Infrastructure.Data;

public sealed class WeeklyTroutStockingConfiguration : IEntityTypeConfiguration<WeeklyTroutStocking>
{
    public void Configure(EntityTypeBuilder<WeeklyTroutStocking> builder)
    {
        builder.ToTable("WeeklyTroutStocking", "dbo");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("ID");

        builder.Property(x => x.ReportDates)
            .HasColumnName("ReportDates")
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(x => x.StockingDate)
            .HasColumnName("StockingDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.County)
            .HasColumnName("County")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.WaterBody)
            .HasColumnName("WaterBody")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasColumnName("Notes")
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.StockingDate, x.County, x.WaterBody }).IsUnique();
    }
}