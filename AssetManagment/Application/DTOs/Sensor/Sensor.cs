using System.ComponentModel.DataAnnotations;
using Core.ValueObjects;

namespace Application.DTOs.Sensor;

public sealed record SensorResponse(int Id, string Name, int MeasureUnitId, Activity Activity);

public sealed record CreateSensor(
    [Required, StringLength(200, MinimumLength = 1)]string Name, 
    int MeasureUnitId
);