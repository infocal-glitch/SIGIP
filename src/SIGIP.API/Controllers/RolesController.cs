using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Common.Constants;

namespace SIGIP.API.Controllers;

public record RolDto(Guid Id, string Nombre, IReadOnlyList<string> Permisos);
public record CrearRolDto(string Nombre, List<string> Permisos);
public record ActualizarPermisosDto(List<string> Permisos);

/// <summary>
/// CRUD de Roles + asignación de permisos. Los permisos se guardan como
/// RoleClaims (tipo "permiso") en vez de una tabla propia, aprovechando
/// el esquema de Identity ya existente.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public RolesController(RoleManager<IdentityRole<Guid>> roleManager) => _roleManager = roleManager;

    /// <summary>Devuelve el catálogo completo de permisos disponibles, agrupado por módulo (para armar el formulario de asignación).</summary>
    [HttpGet("catalogo-permisos")]
    public IActionResult ObtenerCatalogo() => Ok(PermisosCatalogo.PorModulo);

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RolDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var resultado = new List<RolDto>();
        foreach (var rol in _roleManager.Roles.ToList())
        {
            var claims = await _roleManager.GetClaimsAsync(rol);
            var permisos = claims.Where(c => c.Type == PermisosCatalogo.TipoClaim).Select(c => c.Value).ToList();
            resultado.Add(new RolDto(rol.Id, rol.Name ?? "", permisos));
        }
        return Ok(resultado);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CrearRolDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new { mensaje = "El nombre del rol es obligatorio." });

        if (await _roleManager.RoleExistsAsync(dto.Nombre))
            return BadRequest(new { mensaje = "Ya existe un rol con ese nombre." });

        var rol = new IdentityRole<Guid> { Name = dto.Nombre };
        var resultado = await _roleManager.CreateAsync(rol);
        if (!resultado.Succeeded)
            return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

        foreach (var permiso in dto.Permisos.Distinct())
            await _roleManager.AddClaimAsync(rol, new Claim(PermisosCatalogo.TipoClaim, permiso));

        return CreatedAtAction(nameof(GetAll), new { id = rol.Id }, rol.Id);
    }

    /// <summary>Reemplaza por completo el conjunto de permisos de un rol.</summary>
    [HttpPut("{id:guid}/permisos")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarPermisos(Guid id, [FromBody] ActualizarPermisosDto dto)
    {
        var rol = await _roleManager.FindByIdAsync(id.ToString());
        if (rol is null) return NotFound();

        var claimsActuales = (await _roleManager.GetClaimsAsync(rol)).Where(c => c.Type == PermisosCatalogo.TipoClaim);
        foreach (var claim in claimsActuales)
            await _roleManager.RemoveClaimAsync(rol, claim);

        foreach (var permiso in dto.Permisos.Distinct())
            await _roleManager.AddClaimAsync(rol, new Claim(PermisosCatalogo.TipoClaim, permiso));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var rol = await _roleManager.FindByIdAsync(id.ToString());
        if (rol is null) return NotFound();

        await _roleManager.DeleteAsync(rol);
        return NoContent();
    }
}
