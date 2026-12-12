using Application.DTOs.Sensor;
using Application.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Core.Models;

namespace Application.Services;

public class SensorService(ISensorRepository _repository, IEquipmentRepository _equipmentRepository, IUnitOfWork _unitOfWork) : ISensorService
{
    public async Task<int> CreateSensorAsync(CreateSensor dto)
    {
        var isSensorExist = await _repository.IsSensorExistAsync(dto.Name);
        if(isSensorExist)
        {
            throw new Exception("Sensor already exists");
        }

        Sensor sensor = dto.ToModel();
        var newSensor = await _repository.SaveSensorAsync(sensor);
        return newSensor.Id;
    }

    public async Task<IEnumerable<SensorResponse>> GetSensorsAsync()
    {
        var sensors = await _repository.GetSensorsAsync();
        return sensors.Select(x => x.ToResponseDto());
    }
    public async Task EquipSensorToEquipmentAsync(CreateSensorMovement movement)
    {
        var sensor = await _repository.GetSensorAsync(movement.SensorId);
        if(sensor == null) 
            throw new Exception($"Sensor was not found. Id={movement.SensorId}");

        var equipment = await _equipmentRepository.GetEquipmentAsync(movement.ToEquipmentId);
        if(equipment == null) 
            throw new Exception($"Equipment was not found. Id={movement.ToEquipmentId}");

        if(sensor.ConnectedEquipmentId != null) 
            throw new Exception($"Sensor {sensor.Name} already equipted");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _repository.AddSensorMovmentAsync(movement.ToModel());
            
            sensor.ConnectedEquipmentId = equipment.Id;

            await _unitOfWork.CommitTrainsactionAsync();
        }
        catch(Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw new Exception(ex.Message);
        }
        finally
        {
            await _unitOfWork.DisposeTransactionAsync();
        }
    }
    public async Task UnequipSensorFromEquipmentAsync(CreateSensorMovement movement)
    {
        var sensor = await _repository.GetSensorAsync(movement.SensorId);
        if(sensor == null) throw new Exception($"Sensor was not found. Id={movement.SensorId}");

        var equipment = await _equipmentRepository.GetEquipmentAsync(movement.FromEquipmentId);
        if(equipment == null) throw new Exception($"Equipment was not found. Id={movement.FromEquipmentId}");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            if(sensor.ConnectedEquipmentId == null) throw new Exception($"Sensor {sensor.Name} already unequipted");
            await _repository.AddSensorMovmentAsync(movement.ToModel());
            
            sensor.ConnectedEquipment = null;
            await _unitOfWork.CommitTrainsactionAsync();
        }
        catch(Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw new Exception(ex.Message);
        }finally
        {
            await _unitOfWork.DisposeTransactionAsync();
        }
    }

    public async Task MoveSensorAsync(CreateSensorMovement movement)
    {
        var sensor = await _repository.GetSensorAsync(movement.SensorId);
        if(sensor == null) throw new Exception();
        if(sensor.ConnectedEquipmentId != movement.FromEquipmentId) 
            throw new Exception($"Sensor {sensor.Name} equipted to another Equipment");

        var fromEquipment = await _equipmentRepository.GetEquipmentAsync(movement.FromEquipmentId);
        if(fromEquipment == null) 
            throw new Exception($"Equipment was not found. Id={movement.FromEquipmentId}");
        if (!fromEquipment.Sensors!.Contains(sensor)) 
            throw new Exception($"Sensor {sensor.Name} does not equpted to Equipment {fromEquipment.Name}");

        var toEquipment = await _equipmentRepository.GetEquipmentAsync(movement.ToEquipmentId);
        if(toEquipment == null) 
            throw new Exception($"Equipment was not found. Id={movement.ToEquipmentId}");
        if(toEquipment.Sensors!.Contains(sensor)) 
            throw new Exception($"Equipment {toEquipment.Name} already contains sensor {sensor.Name} ");
    
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _repository.AddSensorMovmentAsync(movement.ToModel());

            sensor.ConnectedEquipmentId = movement.ToEquipmentId;
            if (!fromEquipment.Sensors.Remove(sensor))
            {
                throw new Exception();
            }
            await _unitOfWork.CommitTrainsactionAsync();
        }
        catch(Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw new Exception(ex.Message);
        }finally
        {
            await _unitOfWork.DisposeTransactionAsync();
        }
    }

    public async Task<SensorResponse> GetSensorAsync(int id)
    {
        try
        {
            var sensor = await _repository.GetSensorAsync(id);
            if(sensor != null)
                return sensor.ToResponseDto();
            else throw new Exception($"Sensor with id: {id} does not exists");
        }catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}