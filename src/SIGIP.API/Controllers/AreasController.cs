using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Areas.Commands;
using SIGIP.Application.Features.Areas.Dtos;
using SIGIP.Application.Features.Areas.Queries;

namespace SIGIP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AreasController : ControllerBase
{
    private readonly IMediator _mediator;

    public AreasController(IMediator mediator) => _mediator = mediator;

    /// <summary>Lista todas las áreas activas (usado para poblar el selector "Área" al registrar un bien).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AreaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _mediator.Send(new GetAllAreasQuery(), ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] AreaCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateAreaCommand(dto), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }
}
