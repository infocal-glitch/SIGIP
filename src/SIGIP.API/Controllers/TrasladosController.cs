using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Traslados.Commands;
using SIGIP.Application.Features.Traslados.Dtos;
using SIGIP.Application.Features.Traslados.Queries;
using SIGIP.Domain.Enums;

namespace SIGIP.API.Controllers;

/// <summary>Traslados de bienes entre áreas. Flujo: Solicitar (Pendiente) -> Resolver (Aprobado/Rechazado).
/// El área del bien solo cambia al aprobarse.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrasladosController : ControllerBase
{
    private readonly IMediator _mediator;

    public TrasladosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TrasladoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] EstadoTraslado? estado, CancellationToken ct)
        => Ok(await _mediator.Send(new GetTrasladosQuery(estado), ct));

    /// <summary>Solicita un traslado. Queda pendiente de aprobación.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Solicitar([FromBody] TrasladoCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new SolicitarTrasladoCommand(dto), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }

    /// <summary>Aprueba o rechaza un traslado pendiente.</summary>
    [HttpPost("resolver")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Resolver([FromBody] TrasladoAprobacionDto dto, CancellationToken ct)
    {
        await _mediator.Send(new ResolverTrasladoCommand(dto), ct);
        return NoContent();
    }
}
