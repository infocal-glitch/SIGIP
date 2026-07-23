namespace SIGIP.Application.Common.Interfaces;

public record SugerenciaDuplicadoDto(Guid BienId, string Codigo, string Nombre, double Similitud);

/// <summary>Sugerencias generadas por IA a partir de la fotografía de un bien.
/// El usuario recibe estos campos precargados en el formulario y solo ajusta
/// lo que considere necesario antes de guardar — no se guarda nada automáticamente.</summary>
public record AnalisisFotoBienDto(
    string NombreSugerido,
    string DescripcionSugerida,
    string? CategoriaSugerida,
    string? EstadoAparente,
    string? NumeroSerieDetectado);

/// <summary>
/// Contrato del Panel de IA. La implementación (Infrastructure) llama a la API
/// de OpenAI vía HttpClient; Application no conoce el proveedor concreto,
/// permitiendo cambiarlo (Azure OpenAI, Claude, etc.) sin tocar el resto del sistema.
/// </summary>
public interface IPanelIAService
{
    /// <summary>Genera una descripción sugerida para un bien a partir de su nombre y categoría.</summary>
    Task<string> GenerarDescripcionAsync(string nombreBien, string categoria, CancellationToken ct = default);

    /// <summary>Compara el nombre de un bien nuevo contra el inventario existente y sugiere posibles duplicados.</summary>
    Task<IReadOnlyList<SugerenciaDuplicadoDto>> DetectarDuplicadosAsync(string nombreBien, CancellationToken ct = default);

    /// <summary>Resume un reporte o listado extenso en un párrafo ejecutivo.</summary>
    Task<string> ResumirReporteAsync(string contenidoReporte, CancellationToken ct = default);

    /// <summary>Sugiere la categoría más adecuada para un bien nuevo, de una lista de categorías existentes.</summary>
    Task<string> SugerirCategoriaAsync(string nombreBien, IEnumerable<string> categoriasDisponibles, CancellationToken ct = default);

    /// <summary>Responde una pregunta libre sobre el estado del inventario (chat del Panel de IA).</summary>
    Task<string> ResponderPreguntaAsync(string pregunta, string contextoInventario, CancellationToken ct = default);

    /// <summary>
    /// Analiza la fotografía de un bien (visión por IA) y sugiere nombre, descripción,
    /// categoría y estado aparente. El usuario revisa y edita antes de guardar — nunca
    /// se registra el bien automáticamente a partir de la sugerencia.
    /// </summary>
    Task<AnalisisFotoBienDto> AnalizarFotoBienAsync(byte[] imagenBytes, string extension, IEnumerable<string> categoriasDisponibles, CancellationToken ct = default);
}
