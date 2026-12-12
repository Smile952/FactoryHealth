
using Application.DTOs.Sensor;
using Core.Models;

namespace Application.Extensions;

public static class SensorExtensions
{
    public static SensorResponse ToResponseDto(this Sensor sensor) 
        => new(sensor.Id, sensor.Name, sensor.MeasureUnitId, sensor.Activity);
    
    public static SensorMovement ToModel(this CreateSensorMovement src)
    => new SensorMovement(){ SensorId=src.SensorId, FromEquipmentId = src.FromEquipmentId, ToEquipmentId = src.ToEquipmentId, MoveDateTime = src.MoveDateTime.ToUniversalTime()};

    public static Sensor ToModel(this CreateSensor sensor)
        => new Sensor(){Name = sensor.Name, MeasureUnitId = sensor.MeasureUnitId};
}