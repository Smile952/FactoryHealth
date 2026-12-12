using Application.DTOs;
using Core.Models;

namespace Application.Interfaces.Repositories;

public interface ISensorMeasurementRepository
{
    Task<IEnumerable<SensorMeasurement>> GetMeasurementsBySensorIdAsync(int sensorId);
    Task<SensorMeasurement> CreateMeasurementAsync(SensorMeasurement model);

}