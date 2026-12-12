namespace Core.Models;

public class SensorMeasurement
{
    public int Id {get; set;}
    public DateTime ReadDateTime {get; set;}
    public DateTime ReceiveDateTime {get; set;}
    public int SensorId {get; set;}
    public float Value {get; set;}
}