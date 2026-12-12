namespace Core.Models;

public class MeasureUnit
{
    public int Id {get; set;}
    public string Name {get; set;}
    
    public List<Sensor>? Sensors {get; set;}
    public List<CharacteristicType> CharacteristicTypes {get; set;}
}