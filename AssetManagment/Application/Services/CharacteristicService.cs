using Application.DTOs.EquipmentCharacteristic;
using Application.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Core.Models;

namespace Application.Services;

public class CharacteristicService(ICharacteristicRepository repository) : ICharacteristicService
{
    public async Task<List<EquipmentCharacteristicResponse>> GetEquipmentCharacteristicsAsync()
        => (await repository.GetEquipmentCharacteristicsAsync()).Select(x => x.ToResponseDto()).ToList();

    public async Task<EquipmentCharacteristicResponse> GetEquipmentCharacteristicAsync(int id)
        => (await GetActiveValueAsync(id)).ToResponseDto();

    public async Task<EquipmentCharacteristicResponse> CreateEquipmentCharacteristicAsync(CreateEquipmentCharacteristic dto)
    {
        ValidateValue(dto.Value);
        if (!await repository.EquipmentExistsAsync(dto.EquipmentId))
            throw new KeyNotFoundException("Equipment was not found.");
        await GetActiveTypeAsync(dto.CharacteristicTypeId);
        if (await repository.EquipmentCharacteristicExistsAsync(dto.EquipmentId, dto.CharacteristicTypeId))
            throw new InvalidOperationException("This characteristic is already assigned, possibly inactive.");

        var model = new EquipmentCharacteristic
        {
            Value = dto.Value, EquipmentId = dto.EquipmentId,
            CharacteristicTypeId = dto.CharacteristicTypeId, IsActive = true
        };
        return (await repository.SaveEquipmentCharacteristicAsync(model)).ToResponseDto();
    }

    public async Task<EquipmentCharacteristicResponse> UpdateEquipmentCharacteristicAsync(int id, UpdateEquipmentCharacteristic dto)
    {
        ValidateValue(dto.Value);
        var model = await GetActiveValueAsync(id);
        model.Value = dto.Value;
        await repository.SaveChangesAsync();
        return model.ToResponseDto();
    }

    public async Task MarkEquipmnetCharacteristicAsUnactiveAsync(int id)
    {
        var model = await GetActiveValueAsync(id);
        model.IsActive = false;
        await repository.SaveChangesAsync();
    }

    public async Task<List<CharacteristicTypeResponse>> GetCharacteristicTypesAsync()
        => (await repository.GetCharacteristicsTypeAsync()).Select(x => x.ToResponseDto()).ToList();

    public async Task<CharacteristicTypeResponse> GetCharacteristicTypeAsync(int id)
        => (await GetActiveTypeAsync(id)).ToResponseDto();

    public async Task<CharacteristicTypeResponse> CreateCharacteristicTypeAsync(CreateCharacteristicType dto)
    {
        await ValidateTypeAsync(dto.Name, dto.MeasureUnitId);
        if (!dto.IsActive)
            throw new ArgumentException("New characteristics must be active.");
        var model = new CharacteristicType
        {
            Name = dto.Name.Trim(), MeasureUnitId = dto.MeasureUnitId, IsActive = true
        };
        return (await repository.SaveCharacteristicTypeAsync(model)).ToResponseDto();
    }

    public async Task<CharacteristicTypeResponse> UpdateCharacteristicTypeAsync(int id, UpdateCharacteristicType dto)
    {
        var model = await GetActiveTypeAsync(id);
        await ValidateTypeAsync(dto.Name, dto.MeasureUnitId);
        if (model.MeasureUnitId != dto.MeasureUnitId && await repository.HasCharacteristicValuesAsync(id))
            throw new InvalidOperationException("Cannot change the unit of a characteristic with existing values.");
        model.Name = dto.Name.Trim();
        model.MeasureUnitId = dto.MeasureUnitId;
        await repository.SaveChangesAsync();
        return model.ToResponseDto();
    }

    public async Task MarkCharacteristicTypeAsInactiveAsync(int id)
    {
        var model = await GetActiveTypeAsync(id);
        model.IsActive = false;
        await repository.SaveChangesAsync();
    }

    private async Task<EquipmentCharacteristic> GetActiveValueAsync(int id)
        => await repository.GetEquipmentCharacteristicAsync(id)
            ?? throw new KeyNotFoundException("Active equipment characteristic was not found.");

    private async Task<CharacteristicType> GetActiveTypeAsync(int id)
        => await repository.GetCharacteristicTypeAsync(id)
            ?? throw new KeyNotFoundException("Active characteristic type was not found.");

    private async Task ValidateTypeAsync(string name, int measureUnitId)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200)
            throw new ArgumentException("Name must contain between 1 and 200 characters.");
        if (!await repository.MeasureUnitExistsAsync(measureUnitId))
            throw new KeyNotFoundException("Measure unit was not found.");
    }

    private static void ValidateValue(float value)
    {
        if (!float.IsFinite(value))
            throw new ArgumentException("Value must be finite.");
    }

}

