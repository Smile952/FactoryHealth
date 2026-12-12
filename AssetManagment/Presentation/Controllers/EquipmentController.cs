using Application.DTOs.Equipment;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController: Controller
{
    private readonly IEquipmentService _service;
    public EquipmentController(IEquipmentService machineToolService)
    {
        this._service = machineToolService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMachineTool(int id)
    {
        try
        {
            var result = await _service.GetEquipmentAsync(id);
            return Ok(result);
        }   
        catch(Exception ex)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: ex.Message);
        }     
    }
    [HttpGet]
    public async Task<IActionResult> GetMachineTools()
    {
        try
        {
            var result = await _service.GetEquipmentsAsync();
            return Ok(result);
        }
        catch(Exception ex)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: ex.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> CreateMachineToolAsync(CreateEquipment dto)
    {
        try
        {
            var result = await _service.CreateEquipmentAsync(dto);
            return CreatedAtAction(nameof(GetMachineTool), new {id = result}, new {value = dto});
        }catch(Exception ex)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: ex.Message);
        }
    }

}