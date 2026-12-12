using Application.DTOs.Equipment;
using Core.Models;

namespace Application.Extensions;

public static class MachineToolExtensions
{
    public static EquipmentResponse ToResponseDto(this Equipment equipment) 
        => new(equipment.Id, equipment.Name, equipment.EquipmentTypeId, equipment.Activity); 

    public static Equipment ToModel(this CreateEquipment dto)
        => new Equipment{Name = dto.Name, EquipmentTypeId = dto.EquipmentTypeId};
}