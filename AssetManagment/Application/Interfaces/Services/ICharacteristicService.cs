using Application.DTOs.EquipmentCharacteristic;

namespace Application.Interfaces.Service;

public interface ICharacteristicService
{
    Task<List<EquipmentCharacteristicResponse>> GetEquipmentCharacteristicsAsync();
    Task<EquipmentCharacteristicResponse> GetEquipmentCharacteristicAsync(int id);
    Task<EquipmentCharacteristicResponse> CreateEquipmentCharacteristicAsync(CreateEquipmentCharacteristic dto);
    Task<EquipmentCharacteristicResponse> UpdateEquipmentCharacteristicAsync(int id, UpdateEquipmentCharacteristic dto);
    Task MarkEquipmnetCharacteristicAsUnactiveAsync(int id);
    Task<List<CharacteristicTypeResponse>> GetCharacteristicTypesAsync();
    Task<CharacteristicTypeResponse> GetCharacteristicTypeAsync(int id);
    Task<CharacteristicTypeResponse> CreateCharacteristicTypeAsync(CreateCharacteristicType dto);
    Task<CharacteristicTypeResponse> UpdateCharacteristicTypeAsync(int id, UpdateCharacteristicType dto);
    Task MarkCharacteristicTypeAsInactiveAsync(int id);
}

