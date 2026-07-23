using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Sedes.Commands;
using SIGIP.Application.Features.Sedes.Dtos;
using SIGIP.Application.Features.Sedes.Queries;

namespace SIGIP.API.Controllers;

/// <summary>
/// CRUD de Sedes. Con este módulo, las sedes dejan de estar fijas: se crean,
/// editan y eliminan desde el propio sistema. Cada Área se asocia a una Sede real.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SedesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SedesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SedeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _mediator.Send(new GetAllSedesQuery(), ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] SedeCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateSedeCommand(dto), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] SedeUpdateDto dto, CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest("El Id de la ruta no coincide con el Id del cuerpo de la petición.");
        await _mediator.Send(new UpdateSedeCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteSedeCommand(id), ct);
        return NoContent();
    }
}
