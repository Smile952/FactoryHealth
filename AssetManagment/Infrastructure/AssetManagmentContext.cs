using Core.Models;
using Infrastructure.EntitiesConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AssetManagmentContext : DbContext
{
    public DbSet<Equipment> Equipment {get; set;}
    public DbSet<EquipmentCharacteristic> EquipmentCharacteristics {get; set;}
    public DbSet<Sensor> Sensor {get; set;}
    public DbSet<SensorMovement>SensorMovements {get; set;}
    public DbSet<MeasureUnit> MeasureUnits {get; set;}
    public DbSet<EquipmentType> EquipmentTypes {get; set;}
    public DbSet<CharacteristicType> CharacteristicTypes {get; set;}
    
    public AssetManagmentContext(DbContextOptions<AssetManagmentContext> context): base(context){}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
        modelBuilder.ApplyConfiguration(new SensorConfiguration());
        modelBuilder.ApplyConfiguration(new EquipmentCharacteristicConfiguration());
    }
}