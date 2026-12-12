using System.ComponentModel.DataAnnotations;
using Core.ValueObjects;

namespace Application.DTOs.Equipment;

public sealed record EquipmentResponse(int Id, string Name, int EquipmentTypeId, Activity Activity);

public sealed record CreateEquipment(
    [Required, StringLength(200, MinimumLength = 1)]string Name, 
    int EquipmentTypeId
);