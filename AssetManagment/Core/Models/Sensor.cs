using System.ComponentModel.DataAnnotations;
using Core.ValueObjects;

namespace Core.Models;
public class Sensor
{
    public int Id {get; set;}
    [ConcurrencyCheck]
    public string Name {get; set;} = string.Empty;
    [ConcurrencyCheck]
    public int MeasureUnitId {get; set;}
    [ConcurrencyCheck]
    public int? ConnectedEquipmentId {get; set;} 
    public Activity? Activity {get; set;}

    public List<SensorMovement>? SensorMovements {get; set;}
    public Equipment? ConnectedEquipment {get; set;}
    public MeasureUnit MeasureUnit {get; set;}
}