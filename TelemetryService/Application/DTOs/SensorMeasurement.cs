namespace Application.DTOs;

public record CreateSensorMeasurement(DateTime ReadDateTime, DateTime ReceiveDateTime, int SensorId, float Value);
public record SensorMeasurementResponse(int Id, DateTime ReadDateTime, DateTime ReceiveDateTime, int SensorId, float Value);