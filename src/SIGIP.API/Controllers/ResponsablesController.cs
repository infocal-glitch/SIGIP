using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Responsables.Commands;
using SIGIP.Application.Features.Responsables.Dtos;
using SIGIP.Application.Features.Responsables.Queries;

namespace SIGIP.API.Controllers;

/// <summary>
/// Gestiona los encargados (responsables) de cada Área. Regla de negocio:
/// máximo 3 encargados por área, validada en CreateResponsableCommandHandler.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResponsablesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResponsablesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Lista los encargados de un área específica.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ResponsableDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByArea([FromQuery] Guid areaId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetResponsablesByAreaQuery(areaId), ct));

    /// <summary>Agrega un encargado a un área (máximo 3 por área).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ResponsableCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateResponsableCommand(dto), ct);
        return CreatedAtAction(nameof(GetByArea), new { areaId = dto.AreaId }, id);
    }
}
