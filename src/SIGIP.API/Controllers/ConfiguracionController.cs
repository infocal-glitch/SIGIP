using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Features.Configuracion.Commands;
using SIGIP.Application.Features.Configuracion.Dtos;
using SIGIP.Application.Features.Configuracion.Queries;

namespace SIGIP.API.Controllers;

/// <summary>Configuración global del sistema (nombre, logo, colores). Fila única (singleton).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConfiguracionController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConfiguracionController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(ConfiguracionDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct)
        => Ok(await _mediator.Send(new GetConfiguracionQuery(), ct));

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update([FromBody] ConfiguracionDto dto, CancellationToken ct)
    {
        await _mediator.Send(new ActualizarConfiguracionCommand(dto), ct);
        return NoContent();
    }
}
