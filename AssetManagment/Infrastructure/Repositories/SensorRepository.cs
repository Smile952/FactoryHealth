using Application.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SensorRepository : ISensorRepository
{
    private readonly AssetManagmentContext _context;
    public SensorRepository(AssetManagmentContext context)
    {
        this._context = context;
    }
    public async Task<Sensor?> GetSensorAsync(int Id)
        => await _context.Sensor
            .FirstOrDefaultAsync(x => x.Id == Id);
        

    public async Task<List<Sensor>> GetSensorsAsync() 
        => await _context.Sensor
            .AsNoTracking()
            .ToListAsync();

    public async Task<Sensor> SaveSensorAsync(Sensor sensor)
    {
        await _context.Sensor.AddAsync(sensor);
        await _context.SaveChangesAsync();
        return sensor;
    }

    public async Task<List<SensorMovement>> GetSensorMovmentsAsync(int sensorId) 
        => await _context.SensorMovements
            .AsNoTracking()
            .Where(x => x.SensorId == sensorId)
            .ToListAsync();

    public async Task AddSensorMovmentAsync(SensorMovement sensorMovement)
    {
        await _context.SensorMovements.AddAsync(sensorMovement);
        await _context.SaveChangesAsync();
    }

    public async Task<Sensor?> GetSensorByNameAsync(string name)
        => await _context.Sensor
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name);

    public async Task<bool> IsSensorExistAsync(string name)
        => await _context.Sensor.AnyAsync(x => x.Name == name);

}