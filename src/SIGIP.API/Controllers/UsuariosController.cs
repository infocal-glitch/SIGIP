using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Infrastructure.Identity;

namespace SIGIP.API.Controllers;

public record UsuarioDto(Guid Id, string Nombres, string Apellidos, string Email, bool Activo, IReadOnlyList<string> Roles);
public record CrearUsuarioDto(string Nombres, string Apellidos, string Email, string Password, List<string> Roles);
public record ActualizarRolesUsuarioDto(List<string> Roles);

/// <summary>CRUD de Usuarios sobre ASP.NET Identity, con asignación de Roles. Desactivar
/// un usuario usa Lockout (no se elimina la cuenta, para preservar la trazabilidad de la bitácora).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly UserManager<SigipUser> _userManager;

    public UsuariosController(UserManager<SigipUser> userManager) => _userManager = userManager;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var resultado = new List<UsuarioDto>();
        foreach (var usuario in _userManager.Users.ToList())
        {
            var roles = await _userManager.GetRolesAsync(usuario);
            resultado.Add(new UsuarioDto(usuario.Id, usuario.Nombres, usuario.Apellidos, usuario.Email!, usuario.Activo, roles.ToList()));
        }
        return Ok(resultado);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CrearUsuarioDto dto)
    {
        var usuario = new SigipUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            EmailConfirmed = true
        };

        var resultado = await _userManager.CreateAsync(usuario, dto.Password);
        if (!resultado.Succeeded)
            return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

        if (dto.Roles.Count > 0)
            await _userManager.AddToRolesAsync(usuario, dto.Roles.Distinct());

        return CreatedAtAction(nameof(GetAll), new { id = usuario.Id }, usuario.Id);
    }

    /// <summary>Reemplaza los roles asignados a un usuario.</summary>
    [HttpPut("{id:guid}/roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarRoles(Guid id, [FromBody] ActualizarRolesUsuarioDto dto)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null) return NotFound();

        var rolesActuales = await _userManager.GetRolesAsync(usuario);
        await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
        if (dto.Roles.Count > 0)
            await _userManager.AddToRolesAsync(usuario, dto.Roles.Distinct());

        return NoContent();
    }

    /// <summary>Activa o desactiva el acceso de un usuario (no elimina la cuenta).</summary>
    [HttpPost("{id:guid}/activo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarActivo(Guid id, [FromBody] bool activo)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null) return NotFound();

        usuario.Activo = activo;
        usuario.LockoutEnd = activo ? null : DateTimeOffset.MaxValue;
        await _userManager.UpdateAsync(usuario);

        return NoContent();
    }
}
