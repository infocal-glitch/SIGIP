using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Bajas.Commands;
using SIGIP.Application.Features.Bajas.Dtos;
using SIGIP.Application.Features.Bajas.Queries;
using SIGIP.Domain.Enums;

namespace SIGIP.API.Controllers;

/// <summary>Bajas definitivas de bienes. Flujo: Solicitar (Pendiente) -> Resolver (Aprobada/Rechazada).
/// Al aprobarse, el bien se marca inactivo pero se conserva en el historial.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BajasController : ControllerBase
{
    private readonly IMediator _mediator;

    public BajasController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BajaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] EstadoBaja? estado, CancellationToken ct)
        => Ok(await _mediator.Send(new GetBajasQuery(estado), ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Solicitar([FromBody] BajaCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new SolicitarBajaCommand(dto), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }

    /// <summary>Aprueba o rechaza una baja pendiente.</summary>
    [HttpPost("resolver")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Resolver([FromBody] BajaResolucionDto dto, CancellationToken ct)
    {
        await _mediator.Send(new ResolverBajaCommand(dto), ct);
        return NoContent();
    }
}
