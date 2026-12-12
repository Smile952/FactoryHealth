using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Extensions;
using Core.Models;
using Application.DTOs.Equipment;
using System.Net.Http.Headers;

namespace Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _repository;
    public EquipmentService(IEquipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> CreateEquipmentAsync(CreateEquipment dto)
    {
        try
        {
            bool isExistEquipment = await _repository.IsEquipmentExistAsync(dto.Name);
            if(isExistEquipment)
            {
                throw new Exception($"Equipment {dto.Name} already exists");
            }
            
            bool isEquipmentTypeExist = await _repository.IsEquipmentTypeExistAsync(dto.EquipmentTypeId);
            if (!isEquipmentTypeExist)
            {
                throw new Exception($"This equipment type does not exist");
            }
            
            Equipment equipment = dto.ToModel();
            var newEquipment = await _repository.SaveEquipmentAsync(equipment);
            return equipment.Id;
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<EquipmentResponse> GetEquipmentAsync(int id)
    {
        try
        {
            var equipment = await _repository.GetEquipmentAsync(id);
            if(equipment != null)
                return equipment.ToResponseDto();
            else throw new Exception($"Equipment with id: {id} does not exists");
        }catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<IEnumerable<EquipmentResponse>> GetEquipmentsAsync()
    {
        try{
            var equipment = await _repository.GetEquipmentsAsync();
            return equipment.Select(x => x.ToResponseDto());
        }catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}