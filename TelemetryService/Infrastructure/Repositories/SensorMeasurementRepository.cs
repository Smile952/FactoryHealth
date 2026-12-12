using Application.Interfaces.Repositories;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SensorMeasurementRepository : ISensorMeasurementRepository
{
    private readonly TelemetryDbContext _context;
    public SensorMeasurementRepository(TelemetryDbContext context)
    {
        this._context = context;
    }
    public async Task<IEnumerable<SensorMeasurement>> GetMeasurementsBySensorIdAsync(int sensorId)
        => await _context.SensorMeasurements.AsNoTracking().Where(x => x.SensorId == sensorId).ToListAsync();

    public async Task<SensorMeasurement> CreateMeasurementAsync(SensorMeasurement model)
    {
        await _context.SensorMeasurements.AddAsync(model);
        await _context.SaveChangesAsync();
        return model;
    }
}