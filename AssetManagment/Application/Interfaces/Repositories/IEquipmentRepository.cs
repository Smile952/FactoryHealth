using Core.Models;

namespace Application.Interfaces.Repository;

public interface IEquipmentRepository
{
    Task<Equipment?> GetEquipmentAsync(int? id);
    Task<List<Equipment>> GetEquipmentsAsync();
    Task<Equipment> SaveEquipmentAsync(Equipment model);
    Task<bool> IsEquipmentExistAsync(string name);
    Task<bool> IsEquipmentExistAsync(int id);
    Task<bool> IsEquipmentTypeExistAsync(int id);
    
}