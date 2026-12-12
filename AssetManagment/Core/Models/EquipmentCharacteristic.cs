namespace Core.Models;

public class EquipmentCharacteristic
{
    public int Id {get; set;}
    public bool IsActive {get; set;} = true;
    public float Value {get; set;}
    public int EquipmentId {get; set;}
    public int CharacteristicTypeId {get; set;}
    public CharacteristicType CharacteristicType {get; set;}
    public Equipment Equipment {get; set;}
}
