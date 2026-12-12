namespace Application.DTOs.Sensor;

public sealed record CreateSensorMovement(int SensorId, DateTime MoveDateTime, int? FromEquipmentId, int? ToEquipmentId);