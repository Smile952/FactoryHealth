using Application.DTOs;

namespace Application.Interfaces.Services;

public interface ISensorMeasurementService
{
    Task<IEnumerable<SensorMeasurementResponse>> GetMeasurementsBySensorIdAsync(int sensorId);

    Task<SensorMeasurementResponse> CreateMeasurementAsync(CreateSensorMeasurement dto);
}