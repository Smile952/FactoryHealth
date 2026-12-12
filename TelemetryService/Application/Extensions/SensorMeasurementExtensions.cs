using Application.DTOs;
using Core.Models;

namespace Application.Extensions;

public static class SensorMeasurementExtensions
{
    public static SensorMeasurement ToModel(this CreateSensorMeasurement dto)
        => new SensorMeasurement(){ReadDateTime = dto.ReadDateTime, ReceiveDateTime = dto.ReceiveDateTime, SensorId = dto.SensorId, Value = dto.Value};
    
    public static SensorMeasurementResponse ToDto(this SensorMeasurement model)
    => new SensorMeasurementResponse(model.Id, model.ReadDateTime, model.ReceiveDateTime, model.SensorId, model.Value);
}