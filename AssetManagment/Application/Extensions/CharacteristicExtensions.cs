using Application.DTOs.EquipmentCharacteristic;
using Core.Models;

namespace Application.Extensions;

public static class CharacteristicExtensions
{
    public static EquipmentCharacteristicResponse ToResponseDto(this EquipmentCharacteristic model)
        => new(model.Id, model.Value, model.EquipmentId, model.CharacteristicTypeId);

    public static CharacteristicTypeResponse ToResponseDto(this CharacteristicType model)
        => new(model.Id, model.Name, model.MeasureUnitId);
}
