using Application.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly AssetManagmentContext _context;
    public EquipmentRepository(AssetManagmentContext context)
    {
        _context = context;
    }


    public async Task<Equipment?> GetEquipmentAsync(int? id) 
        => await _context.Equipment
            .Include(x => x.Sensors)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<List<Equipment>> GetEquipmentsAsync() => 
        await _context.Equipment
            .AsNoTracking()
            .ToListAsync();

    public async Task<Equipment> SaveEquipmentAsync(Equipment model)
    {
        await _context.Equipment.AddAsync(model);
        await _context.SaveChangesAsync();
        return model;
    }

    public async Task<bool> IsEquipmentExistAsync(string name)
        => await _context.Equipment.AnyAsync(x => x.Name == name);

    public async Task<bool> IsEquipmentTypeExistAsync(int id)
        => await _context.EquipmentTypes.AnyAsync(x => x.Id == id);

    public async Task<bool> IsEquipmentExistAsync(int id)
        => await _context.Equipment.AnyAsync(x => x.Id == id);
}