using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Common.Interfaces;

namespace SIGIP.API.Controllers;

public record RestaurarBackupRequest(string NombreArchivo, bool ConfirmoOperacionDestructiva);

/// <summary>Copias de seguridad de la base de datos completa (pg_dump/pg_restore).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BackupsController : ControllerBase
{
    private readonly IBackupService _backups;

    public BackupsController(IBackupService backups) => _backups = backups;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BackupInfoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
        => Ok(await _backups.ListarBackupsAsync(ct));

    [HttpPost]
    [ProducesResponseType(typeof(BackupInfoDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Crear(CancellationToken ct)
    {
        var backup = await _backups.CrearBackupAsync(ct);
        return CreatedAtAction(nameof(Listar), backup);
    }

    [HttpGet("{nombreArchivo}/descargar")]
    public async Task<IActionResult> Descargar(string nombreArchivo, CancellationToken ct)
    {
        var bytes = await _backups.DescargarBackupAsync(nombreArchivo, ct);
        return File(bytes, "application/octet-stream", nombreArchivo);
    }

    /// <summary>Restaura la base de datos desde un backup. Operación destructiva:
    /// requiere ConfirmoOperacionDestructiva = true explícitamente en el cuerpo.</summary>
    [HttpPost("restaurar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Restaurar([FromBody] RestaurarBackupRequest req, CancellationToken ct)
    {
        if (!req.ConfirmoOperacionDestructiva)
            return BadRequest(new { mensaje = "Debe confirmar explícitamente que entiende que esta operación sobrescribe la base de datos actual." });

        await _backups.RestaurarBackupAsync(req.NombreArchivo, ct);
        return NoContent();
    }

    [HttpDelete("{nombreArchivo}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(string nombreArchivo, CancellationToken ct)
    {
        await _backups.EliminarBackupAsync(nombreArchivo, ct);
        return NoContent();
    }
}
