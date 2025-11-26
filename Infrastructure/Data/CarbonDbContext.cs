using Microsoft.EntityFrameworkCore;
using Carbon.API.Domain.Entities;

namespace Carbon.API.Infrastructure.Data;

public class CarbonDbContext : DbContext
{
    public CarbonDbContext(DbContextOptions<CarbonDbContext> options) : base(options) { }

    public DbSet<CarbonFootPrint> carbonFootPrints => Set<CarbonFootPrint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CarbonFootPrint>().HasData(
            new CarbonFootPrint { Id = 1, Source = "Electricity", ValueKgCo2 = 120.5, RecordedAt = DateTime.UtcNow },
            new CarbonFootPrint { Id = 2, Source = "Travel", ValueKgCo2 = 300.0, RecordedAt = DateTime.UtcNow },
            new CarbonFootPrint { Id = 3, Source = "Food", ValueKgCo2 = 50.3, RecordedAt = DateTime.UtcNow }
        );
    }
}
