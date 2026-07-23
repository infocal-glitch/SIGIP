using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Bienes.Commands;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Application.Features.Bienes.Queries;

namespace SIGIP.API.Controllers;

/// <summary>
/// CRUD del módulo de Inventario. Soporta filtrado por Área (?areaId=...) para la
/// vista "Inventario por área" del Dashboard. La fotografía se sube previamente
/// vía POST /api/archivos/foto-bien y su Url se envía en el DTO.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BienesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BienesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Lista bienes, opcionalmente filtrados por área.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BienDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? areaId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetBienesQuery(areaId), ct));

    /// <summary>Obtiene un bien por su Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BienDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetBienByIdQuery(id), ct));

    /// <summary>Registra un nuevo bien. El código patrimonial se autogenera.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] BienCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateBienCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    /// <summary>Actualiza un bien existente (incluye reemplazo de fotografía).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] BienUpdateDto dto, CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest("El Id de la ruta no coincide con el Id del cuerpo de la petición.");
        await _mediator.Send(new UpdateBienCommand(dto), ct);
        return NoContent();
    }

    /// <summary>Da de baja lógica un bien.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteBienCommand(id), ct);
        return NoContent();
    }
}
