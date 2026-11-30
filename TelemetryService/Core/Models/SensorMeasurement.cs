namespace Core.Models;

public class SensorMeasuremnt
{
    public int Id {get; set;}
    public DateTime ReadingDateTime {get; set;}
    public DateTime ReceiveDateTime {get; set;}
    public int SensorId {get; set;}
    public float Value {get; set;}
}