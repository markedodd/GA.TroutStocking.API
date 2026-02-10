using GA.TroutStocking.Domain;
using Microsoft.EntityFrameworkCore;

namespace GA.TroutStocking.Infrastructure.Data;

public sealed class GaTroutDbContext(DbContextOptions<GaTroutDbContext> options) : DbContext(options)
{
    public DbSet<WeeklyTroutStocking> WeeklyTroutStockings => Set<WeeklyTroutStocking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new WeeklyTroutStockingConfiguration());
    }
}