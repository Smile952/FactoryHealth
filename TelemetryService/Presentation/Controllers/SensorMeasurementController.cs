using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorMeasurementController(ISensorMeasurementService service) : Controller
{
    [HttpGet("{sensorId}")]
    public async Task<IActionResult> GetSensorMeasurements(int sensorId)
    {
        try
        {
            var response = await service.GetMeasurementsBySensorIdAsync(sensorId);
            return Ok(response);
        }
        catch(Exception ex)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateSensorMeasurement(CreateSensorMeasurement request)
    {
        try
        {
            var model = await service.CreateMeasurementAsync(request);
            return Ok(model);
        }
        catch(Exception ex)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: ex.Message);
        }
    }
}