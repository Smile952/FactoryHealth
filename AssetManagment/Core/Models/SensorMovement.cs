namespace Core.Models;

public class SensorMovement
{
    public int Id {get; set;}
    public int SensorId {get; set;}
    public DateTime MoveDateTime {get; set;}
    public int? FromEquipmentId {get; set;}
    public int? ToEquipmentId {get; set;}
    
    public Sensor Sensor {get; set;}
    public Equipment? FromEquipmentTool {get; set;}
    public Equipment? ToEquipmentTool {get; set;}
}