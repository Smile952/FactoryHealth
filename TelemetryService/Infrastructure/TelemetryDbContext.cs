using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class TelemetryDbContext : DbContext
{
    public DbSet<SensorMeasurement> SensorMeasurements {get; set;}
    public TelemetryDbContext(DbContextOptions<TelemetryDbContext> context) : base(context){}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("ts");
        modelBuilder.Entity<SensorMeasurement>().HasKey(x => x.Id);
    }
}