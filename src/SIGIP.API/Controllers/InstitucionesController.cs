using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Instituciones.Commands;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Application.Features.Instituciones.Queries;

namespace SIGIP.API.Controllers;

/// <summary>
/// CRUD completo del módulo de configuración de Instituciones.
/// Sirve como plantilla replicable para el resto de módulos (Sedes, Áreas, Categorías, etc.).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstitucionesController : ControllerBase
{
    private readonly IMediator _mediator;

    public InstitucionesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Lista todas las instituciones activas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<InstitucionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _mediator.Send(new GetAllInstitucionesQuery(), ct));

    /// <summary>Obtiene una institución por su Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(InstitucionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetInstitucionByIdQuery(id), ct));

    /// <summary>Crea una nueva institución.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] InstitucionCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateInstitucionCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    /// <summary>Actualiza una institución existente.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] InstitucionUpdateDto dto, CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest("El Id de la ruta no coincide con el Id del cuerpo de la petición.");
        await _mediator.Send(new UpdateInstitucionCommand(dto), ct);
        return NoContent();
    }

    /// <summary>Elimina (baja lógica) una institución.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteInstitucionCommand(id), ct);
        return NoContent();
    }
}
