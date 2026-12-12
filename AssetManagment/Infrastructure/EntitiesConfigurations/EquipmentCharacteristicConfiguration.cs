using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntitiesConfigurations;

public class EquipmentCharacteristicConfiguration : IEntityTypeConfiguration<EquipmentCharacteristic>
{
    public void Configure(EntityTypeBuilder<EquipmentCharacteristic> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Equipment).WithMany(x => x.EquipemntChracteristics).HasForeignKey(x => x.EquipmentId);

        builder.HasOne(x => x.CharacteristicType).WithMany(x => x.EquipmentCharacteristics).HasForeignKey(x => x.CharacteristicTypeId);

        builder.HasIndex(x => new {x.EquipmentId, x.CharacteristicTypeId}).IsUnique();
    }
}