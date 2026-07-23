using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.LevantamientosFisicos.Commands;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Application.Features.LevantamientosFisicos.Queries;

namespace SIGIP.API.Controllers;

/// <summary>
/// Auditoría física de inventario. Flujo: Iniciar (genera checklist de la
/// área) -> Registrar hallazgo por cada bien -> Finalizar (calcula resumen).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LevantamientosController : ControllerBase
{
    private readonly IMediator _mediator;

    public LevantamientosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LevantamientoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _mediator.Send(new GetLevantamientosQuery(), ct));

    /// <summary>Devuelve el checklist de bienes de un levantamiento específico.</summary>
    [HttpGet("{id:guid}/detalle")]
    [ProducesResponseType(typeof(IReadOnlyList<DetalleLevantamientoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetDetalleLevantamientoQuery(id), ct));

    /// <summary>Abre una jornada de levantamiento para un área y genera su checklist.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Iniciar([FromBody] IniciarLevantamientoDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new IniciarLevantamientoCommand(dto), ct);
        return CreatedAtAction(nameof(GetDetalle), new { id }, id);
    }

    /// <summary>Marca el hallazgo (Encontrado, No encontrado, Dañado, etc.) de un bien del checklist.</summary>
    [HttpPost("hallazgo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RegistrarHallazgo([FromBody] RegistrarHallazgoDto dto, CancellationToken ct)
    {
        await _mediator.Send(new RegistrarHallazgoCommand(dto), ct);
        return NoContent();
    }

    /// <summary>Cierra el levantamiento y calcula el resumen final.</summary>
    [HttpPost("{id:guid}/finalizar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Finalizar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new FinalizarLevantamientoCommand(id), ct);
        return NoContent();
    }
}
