using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntitiesConfigurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasMany(m => m.Sensors)
            .WithOne(x => x.ConnectedEquipment)
            .HasForeignKey(x => x.ConnectedEquipmentId);
        
        builder.ComplexProperty(x => x.Activity);

        builder.HasMany(x => x.EquipemntChracteristics)
            .WithOne(x => x.Equipment)
            .HasForeignKey(x => x.EquipmentId);
    }
}