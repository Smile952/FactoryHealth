using Application.DTOs.EquipmentCharacteristic;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CharacteristicTypesController(ICharacteristicService service) : ControllerBase, IExceptionFilter
{
    [HttpGet]
    public async Task<ActionResult<List<CharacteristicTypeResponse>>> GetAll()
        => Ok(await service.GetCharacteristicTypesAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CharacteristicTypeResponse>> GetById(int id)
        => Ok(await service.GetCharacteristicTypeAsync(id));

    [HttpPost]
    public async Task<ActionResult<CharacteristicTypeResponse>> Create(CreateCharacteristicType request)
    {
        var result = await service.CreateCharacteristicTypeAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CharacteristicTypeResponse>> Update(int id, UpdateCharacteristicType request)
        => Ok(await service.UpdateCharacteristicTypeAsync(id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await service.MarkCharacteristicTypeAsInactiveAsync(id);
        return NoContent();
    }

    public void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            KeyNotFoundException => 404,
            ArgumentException => 400,
            InvalidOperationException => 409,
            DbUpdateConcurrencyException => 409,
            DbUpdateException { InnerException: PostgresException { SqlState: "23505" or "23503" } } => 409,
            _ => 0
        };
        if (status == 0) return;
        var title = context.Exception is DbUpdateException
            ? "The change conflicts with existing data."
            : context.Exception.Message;
        context.Result = new ObjectResult(new ProblemDetails { Status = status, Title = title })
        { StatusCode = status };
        context.ExceptionHandled = true;
    }
}

