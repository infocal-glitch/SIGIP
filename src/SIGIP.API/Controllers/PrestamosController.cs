using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Prestamos.Commands;
using SIGIP.Application.Features.Prestamos.Dtos;
using SIGIP.Application.Features.Prestamos.Queries;
using SIGIP.Domain.Enums;

namespace SIGIP.API.Controllers;

/// <summary>Préstamos de bienes. El documento de respaldo se sube antes vía
/// POST /api/archivos/documento-prestamo y se referencia por Url.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrestamosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PrestamosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PrestamoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] EstadoPrestamo? estado, CancellationToken ct)
        => Ok(await _mediator.Send(new GetPrestamosQuery(estado), ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Crear([FromBody] PrestamoCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CrearPrestamoCommand(dto), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }

    /// <summary>Registra la devolución de un préstamo activo.</summary>
    [HttpPost("devolucion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RegistrarDevolucion([FromBody] PrestamoDevolucionDto dto, CancellationToken ct)
    {
        await _mediator.Send(new RegistrarDevolucionCommand(dto), ct);
        return NoContent();
    }
}
