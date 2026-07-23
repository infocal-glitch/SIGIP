using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Common.Interfaces;

namespace SIGIP.API.Controllers;

public record GenerarDescripcionRequest(string NombreBien, string Categoria);
public record DetectarDuplicadosRequest(string NombreBien);
public record ResumirReporteRequest(string ContenidoReporte);
public record SugerirCategoriaRequest(string NombreBien, List<string> CategoriasDisponibles);
public record PreguntaInventarioRequest(string Pregunta, string ContextoInventario);

/// <summary>
/// Panel de IA: generación de descripciones, detección de duplicados, resumen de
/// reportes, sugerencia de categoría y preguntas libres sobre el inventario.
/// Preparado para OpenAI (ver PanelIAService); requiere OpenAI:ApiKey en config.
/// </summary>
[ApiController]
[Route("api/panel-ia")]
[Authorize]
public class PanelIAController : ControllerBase
{
    private readonly IPanelIAService _ia;
    private readonly IWebHostEnvironment _env;

    public PanelIAController(IPanelIAService ia, IWebHostEnvironment env)
    {
        _ia = ia;
        _env = env;
    }

    [HttpPost("generar-descripcion")]
    public async Task<IActionResult> GenerarDescripcion([FromBody] GenerarDescripcionRequest req, CancellationToken ct)
        => Ok(new { descripcion = await _ia.GenerarDescripcionAsync(req.NombreBien, req.Categoria, ct) });

    [HttpPost("detectar-duplicados")]
    public async Task<IActionResult> DetectarDuplicados([FromBody] DetectarDuplicadosRequest req, CancellationToken ct)
        => Ok(await _ia.DetectarDuplicadosAsync(req.NombreBien, ct));

    [HttpPost("resumir-reporte")]
    public async Task<IActionResult> ResumirReporte([FromBody] ResumirReporteRequest req, CancellationToken ct)
        => Ok(new { resumen = await _ia.ResumirReporteAsync(req.ContenidoReporte, ct) });

    [HttpPost("sugerir-categoria")]
    public async Task<IActionResult> SugerirCategoria([FromBody] SugerirCategoriaRequest req, CancellationToken ct)
        => Ok(new { categoriaSugerida = await _ia.SugerirCategoriaAsync(req.NombreBien, req.CategoriasDisponibles, ct) });

    [HttpPost("preguntar")]
    public async Task<IActionResult> Preguntar([FromBody] PreguntaInventarioRequest req, CancellationToken ct)
        => Ok(new { respuesta = await _ia.ResponderPreguntaAsync(req.Pregunta, req.ContextoInventario, ct) });

    /// <summary>
    /// Recibe la fotografía de un bien (multipart/form-data), la guarda igual que
    /// POST /api/archivos/foto-bien y además la analiza con visión por IA, devolviendo
    /// sugerencias de nombre, descripción, categoría y estado para precargar el
    /// formulario de alta. El usuario revisa y edita antes de guardar.
    /// </summary>
    [HttpPost("analizar-foto-bien")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> AnalizarFotoBien(IFormFile archivo, [FromForm] string? categoriasDisponibles, CancellationToken ct)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { mensaje = "No se recibió ningún archivo." });

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!extensionesPermitidas.Contains(extension))
            return BadRequest(new { mensaje = "Formato no permitido. Use JPG, PNG o WEBP." });

        using var ms = new MemoryStream();
        await archivo.CopyToAsync(ms, ct);
        var bytes = ms.ToArray();

        var categorias = string.IsNullOrWhiteSpace(categoriasDisponibles)
            ? Array.Empty<string>()
            : categoriasDisponibles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var analisis = await _ia.AnalizarFotoBienAsync(bytes, extension, categorias, ct);

        // Guarda el archivo físicamente (mismo destino que ArchivosController) para
        // que la Url quede lista y el formulario no tenga que subir la imagen dos veces.
        var carpeta = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "bienes");
        Directory.CreateDirectory(carpeta);
        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        await System.IO.File.WriteAllBytesAsync(Path.Combine(carpeta, nombreArchivo), bytes, ct);

        return Ok(new
        {
            fotoUrl = $"/uploads/bienes/{nombreArchivo}",
            analisis.NombreSugerido,
            analisis.DescripcionSugerida,
            analisis.CategoriaSugerida,
            analisis.EstadoAparente,
            analisis.NumeroSerieDetectado
        });
    }
}
