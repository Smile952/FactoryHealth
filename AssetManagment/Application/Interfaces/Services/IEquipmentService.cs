using Application.DTOs.Equipment;

namespace Application.Interfaces.Service;

public interface IEquipmentService
{
    public Task<IEnumerable<EquipmentResponse>> GetEquipmentsAsync();
    public Task<EquipmentResponse> GetEquipmentAsync(int id);
    public Task<int> CreateEquipmentAsync(CreateEquipment dto);
    
}