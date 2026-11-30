using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class TelemetryDbContext : DbContext
{
    public DbSet<SensorMeasuremnt> SensorMeasurements {get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SensorMeasuremnt>().HasKey(x => x.Id);
    }
}