using System.ComponentModel.DataAnnotations;
using Core.ValueObjects;

namespace Core.Models;

public class Equipment
{
    public int Id {get; set;}
    [ConcurrencyCheck]
    public string Name {get; set;} = string.Empty;
    [ConcurrencyCheck]
    public int EquipmentTypeId {get; set;}
    public Activity? Activity {get; set;}

    public EquipmentType EquipmentType {get; set;}
    public List<Sensor>? Sensors {get; set;}
    public List<EquipmentCharacteristic> EquipemntChracteristics {get; set;}
}