namespace Core.Models;

public class CharacteristicType
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public int MeasureUnitId {get; set;}
    public bool IsActive {get; set;}
    public MeasureUnit MeasureUnit {get; set;}
    public List<EquipmentCharacteristic> EquipmentCharacteristics {get; set;}
}