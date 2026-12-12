using Core.Models;

namespace Application.Interfaces.Repository;

public interface ICharacteristicRepository
{
    Task<EquipmentCharacteristic?> GetEquipmentCharacteristicAsync(int id);
    Task<List<EquipmentCharacteristic>> GetEquipmentCharacteristicsAsync();
    Task<CharacteristicType?> GetCharacteristicTypeAsync(int id);
    Task<List<CharacteristicType>> GetCharacteristicsTypeAsync();
    Task<EquipmentCharacteristic> SaveEquipmentCharacteristicAsync(EquipmentCharacteristic model);
    Task<CharacteristicType> SaveCharacteristicTypeAsync(CharacteristicType model);
    Task<bool> EquipmentExistsAsync(int id);
    Task<bool> MeasureUnitExistsAsync(int id);
    Task<bool> EquipmentCharacteristicExistsAsync(int equipmentId, int characteristicTypeId);
    Task<bool> HasCharacteristicValuesAsync(int characteristicTypeId);
    Task SaveChangesAsync();
}

