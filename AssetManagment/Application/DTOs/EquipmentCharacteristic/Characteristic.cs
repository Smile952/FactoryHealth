using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EquipmentCharacteristic;

public record CreateEquipmentCharacteristic(
    float Value,
    [Range(1, int.MaxValue)] int EquipmentId,
    [Range(1, int.MaxValue)] int CharacteristicTypeId);

public record UpdateEquipmentCharacteristic(float Value);

public record EquipmentCharacteristicResponse(
    int Id, float Value, int EquipmentId, int CharacteristicTypeId);

public record CreateCharacteristicType(
    [Required, StringLength(200, MinimumLength = 1)] string Name,
    [Range(1, int.MaxValue)] int MeasureUnitId,
    bool IsActive = true);

public record UpdateCharacteristicType(
    [Required, StringLength(200, MinimumLength = 1)] string Name,
    [Range(1, int.MaxValue)] int MeasureUnitId);

public record CharacteristicTypeResponse(int Id, string Name, int MeasureUnitId);

