using Application.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CharacteristicRepository(AssetManagmentContext context) : ICharacteristicRepository
{
    public Task<List<CharacteristicType>> GetCharacteristicsTypeAsync()
        => context.CharacteristicTypes.AsNoTracking().Where(x => x.IsActive).ToListAsync();

    // Single-item queries remain tracked for editing and deactivation.
    public Task<CharacteristicType?> GetCharacteristicTypeAsync(int id)
        => context.CharacteristicTypes.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

    public Task<EquipmentCharacteristic?> GetEquipmentCharacteristicAsync(int id)
        => context.EquipmentCharacteristics.FirstOrDefaultAsync(
            x => x.Id == id && x.IsActive && x.CharacteristicType.IsActive);

    public Task<List<EquipmentCharacteristic>> GetEquipmentCharacteristicsAsync()
        => context.EquipmentCharacteristics.AsNoTracking()
            .Where(x => x.IsActive && x.CharacteristicType.IsActive).ToListAsync();

    public async Task<CharacteristicType> SaveCharacteristicTypeAsync(CharacteristicType model)
    {
        context.CharacteristicTypes.Add(model);
        await context.SaveChangesAsync();
        return model;
    }

    public async Task<EquipmentCharacteristic> SaveEquipmentCharacteristicAsync(EquipmentCharacteristic model)
    {
        context.EquipmentCharacteristics.Add(model);
        await context.SaveChangesAsync();
        return model;
    }

    public Task<bool> EquipmentExistsAsync(int id)
        => context.Equipment.AnyAsync(x => x.Id == id);

    public Task<bool> MeasureUnitExistsAsync(int id)
        => context.MeasureUnits.AnyAsync(x => x.Id == id);

    // Inactive assignments also occupy the existing unique pair.
    public Task<bool> EquipmentCharacteristicExistsAsync(int equipmentId, int characteristicTypeId)
        => context.EquipmentCharacteristics.AnyAsync(
            x => x.EquipmentId == equipmentId && x.CharacteristicTypeId == characteristicTypeId);

    public Task<bool> HasCharacteristicValuesAsync(int characteristicTypeId)
        => context.EquipmentCharacteristics.AnyAsync(x => x.CharacteristicTypeId == characteristicTypeId);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}

