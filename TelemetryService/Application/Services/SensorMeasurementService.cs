using Application.DTOs;
using Application.Extensions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services;

public class SensorMeasurementService : ISensorMeasurementService
{
    private readonly ISensorMeasurementRepository _repository;
    public SensorMeasurementService(ISensorMeasurementRepository repository)
    {
        this._repository = repository;
    }
    public async Task<SensorMeasurementResponse> CreateMeasurementAsync(CreateSensorMeasurement dto)
    {
        var model = await _repository.CreateMeasurementAsync(dto.ToModel());
        return model.ToDto();
    }

    public async Task<IEnumerable<SensorMeasurementResponse>> GetMeasurementsBySensorIdAsync(int sensorId)
    {
        var models = await _repository.GetMeasurementsBySensorIdAsync(sensorId);
        return models.Select(x => x.ToDto());
    }
}