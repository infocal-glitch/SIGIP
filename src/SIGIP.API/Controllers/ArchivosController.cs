using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SIGIP.API.Controllers;

public record ArchivoSubidoResponse(string Url, string NombreOriginal, long TamanoBytes);

/// <summary>
/// Maneja la carga de archivos (fotografías de bienes, logos de institución, etc.).
/// En esta fase se guarda en disco local bajo wwwroot/uploads; el mismo contrato
/// (recibe IFormFile, devuelve una Url) permite migrar a Azure Blob / S3 sin
/// tocar el resto del sistema.
/// </summary>
[ApiController]
[Route("api/archivos")]
[Authorize]
public class ArchivosController : ControllerBase
{
    private static readonly string[] ExtensionesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanoMaximoBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;

    public ArchivosController(IWebHostEnvironment env) => _env = env;

    /// <summary>Sube la fotografía de un bien y devuelve la URL pública a usar en BienCreateDto.FotoUrl.</summary>
    [HttpPost("foto-bien")]
    [ProducesResponseType(typeof(ArchivoSubidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [RequestSizeLimit(TamanoMaximoBytes)]
    public async Task<IActionResult> SubirFotoBien(IFormFile archivo, CancellationToken ct)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { mensaje = "No se recibió ningún archivo." });

        if (archivo.Length > TamanoMaximoBytes)
            return BadRequest(new { mensaje = "El archivo supera el tamaño máximo permitido (5 MB)." });

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!ExtensionesPermitidas.Contains(extension))
            return BadRequest(new { mensaje = "Formato no permitido. Use JPG, PNG o WEBP." });

        var carpeta = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "bienes");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream, ct);
        }

        var url = $"/uploads/bienes/{nombreArchivo}";
        return Ok(new ArchivoSubidoResponse(url, archivo.FileName, archivo.Length));
    }

    /// <summary>Sube el documento de respaldo (foto o PDF firmado) de un préstamo.</summary>
    [HttpPost("documento-prestamo")]
    [ProducesResponseType(typeof(ArchivoSubidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [RequestSizeLimit(TamanoMaximoBytes)]
    public async Task<IActionResult> SubirDocumentoPrestamo(IFormFile archivo, CancellationToken ct)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { mensaje = "No se recibió ningún archivo." });

        if (archivo.Length > TamanoMaximoBytes)
            return BadRequest(new { mensaje = "El archivo supera el tamaño máximo permitido (5 MB)." });

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var extensionesDocumento = ExtensionesPermitidas.Append(".pdf").ToArray();
        if (!extensionesDocumento.Contains(extension))
            return BadRequest(new { mensaje = "Formato no permitido. Use JPG, PNG, WEBP o PDF." });

        var carpeta = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "prestamos");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream, ct);
        }

        var url = $"/uploads/prestamos/{nombreArchivo}";
        return Ok(new ArchivoSubidoResponse(url, archivo.FileName, archivo.Length));
    }
}
