namespace Core.Models;

public class EquipmentType
{
    public int Id {get; set;}
    
    public string Name {get; set;} = string.Empty;
    public string Group {get; set;} = string.Empty;
    
    public List<Equipment> Equipments {get; set;}
}