using Application.DTOs.Sensor;

namespace Application.Interfaces.Service;

public interface ISensorService
{
    Task<IEnumerable<SensorResponse>> GetSensorsAsync();
    Task<SensorResponse> GetSensorAsync(int id);
    Task<int> CreateSensorAsync(CreateSensor dto); 
    Task EquipSensorToEquipmentAsync(CreateSensorMovement movement);
    Task UnequipSensorFromEquipmentAsync(CreateSensorMovement movement);
    Task MoveSensorAsync(CreateSensorMovement movement);
}