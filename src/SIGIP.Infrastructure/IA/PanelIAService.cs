using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SIGIP.Application.Common.Interfaces;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Infrastructure.IA;

/// <summary>
/// Implementación del Panel de IA usando la API de OpenAI (Chat Completions).
/// La clave se lee de appsettings.json / user-secrets ("OpenAI:ApiKey") — nunca
/// hardcodeada. Si no hay clave configurada, los métodos devuelven un aviso
/// claro en vez de fallar, para que el resto del sistema siga funcionando.
/// </summary>
public class PanelIAService : IPanelIAService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly IUnitOfWork _uow;
    private const string Modelo = "gpt-4o-mini";

    public PanelIAService(HttpClient http, IConfiguration config, IUnitOfWork uow)
    {
        _http = http;
        _config = config;
        _uow = uow;
    }

    private bool ClaveConfigurada => !string.IsNullOrWhiteSpace(_config["OpenAI:ApiKey"]);

    private async Task<string> LlamarChatAsync(string systemPrompt, string userPrompt, CancellationToken ct)
    {
        if (!ClaveConfigurada)
            return "[Panel de IA no configurado] Agregue su clave en appsettings.json → OpenAI:ApiKey para habilitar esta función.";

        _http.BaseAddress ??= new Uri("https://api.openai.com/v1/");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

        var payload = new
        {
            model = Modelo,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.4
        };

        var response = await _http.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    public Task<string> GenerarDescripcionAsync(string nombreBien, string categoria, CancellationToken ct = default)
        => LlamarChatAsync(
            "Eres un asistente de inventario patrimonial. Escribe descripciones breves (máx. 2 líneas), técnicas y neutrales para bienes institucionales.",
            $"Genera una descripción para el bien '{nombreBien}', de la categoría '{categoria}'.",
            ct);

    public async Task<IReadOnlyList<SugerenciaDuplicadoDto>> DetectarDuplicadosAsync(string nombreBien, CancellationToken ct = default)
    {
        var bienes = await _uow.Bienes.GetAllAsync(ct);

        // Similitud simple por coincidencia de palabras (sin costo de API); la IA
        // se reserva para los casos ambiguos que requieren razonamiento semántico.
        var nombreLower = nombreBien.ToLowerInvariant();
        var palabrasBusqueda = nombreLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return bienes
            .Select(b =>
            {
                var palabrasBien = b.Nombre.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var coincidencias = palabrasBusqueda.Intersect(palabrasBien).Count();
                var similitud = palabrasBusqueda.Length == 0 ? 0 : (double)coincidencias / palabrasBusqueda.Length;
                return new SugerenciaDuplicadoDto(b.Id, b.Codigo, b.Nombre, Math.Round(similitud, 2));
            })
            .Where(s => s.Similitud >= 0.5)
            .OrderByDescending(s => s.Similitud)
            .Take(5)
            .ToList();
    }

    public Task<string> ResumirReporteAsync(string contenidoReporte, CancellationToken ct = default)
        => LlamarChatAsync(
            "Eres un asistente que resume reportes de inventario patrimonial en un párrafo ejecutivo breve, en español, para directivos.",
            $"Resume el siguiente contenido:\n\n{contenidoReporte}",
            ct);

    public Task<string> SugerirCategoriaAsync(string nombreBien, IEnumerable<string> categoriasDisponibles, CancellationToken ct = default)
        => LlamarChatAsync(
            "Eres un asistente de inventario. Responde ÚNICAMENTE con el nombre exacto de la categoría más adecuada de la lista proporcionada, sin explicación adicional.",
            $"Bien: '{nombreBien}'. Categorías disponibles: {string.Join(", ", categoriasDisponibles)}.",
            ct);

    public Task<string> ResponderPreguntaAsync(string pregunta, string contextoInventario, CancellationToken ct = default)
        => LlamarChatAsync(
            "Eres el asistente del Panel de IA de SIGIP. Respondes preguntas sobre el inventario patrimonial usando solo el contexto proporcionado. Si no tienes suficiente información, dilo claramente.",
            $"Contexto del inventario:\n{contextoInventario}\n\nPregunta: {pregunta}",
            ct);

    public async Task<AnalisisFotoBienDto> AnalizarFotoBienAsync(
        byte[] imagenBytes, string extension, IEnumerable<string> categoriasDisponibles, CancellationToken ct = default)
    {
        if (!ClaveConfigurada)
            return new AnalisisFotoBienDto(
                "", "[Panel de IA no configurado] Agregue su clave en appsettings.json → OpenAI:ApiKey.", null, null, null);

        _http.BaseAddress ??= new Uri("https://api.openai.com/v1/");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

        var mimeType = extension.TrimStart('.').ToLowerInvariant() switch
        {
            "jpg" or "jpeg" => "image/jpeg",
            "png" => "image/png",
            "webp" => "image/webp",
            _ => "image/jpeg"
        };
        var base64 = Convert.ToBase64String(imagenBytes);
        var dataUri = $"data:{mimeType};base64,{base64}";

        var categoriasTexto = string.Join(", ", categoriasDisponibles);

        var systemPrompt =
            "Eres un asistente de inventario patrimonial. Analizas la fotografía de un bien institucional y " +
            "propones datos para precargar un formulario de alta. El usuario SIEMPRE revisa y edita tu sugerencia " +
            "antes de guardar, así que prioriza precisión razonable sobre certeza absoluta. " +
            "Responde ÚNICAMENTE con un JSON válido, sin texto adicional ni bloques de código, con esta forma exacta: " +
            "{\"nombreSugerido\": string, \"descripcionSugerida\": string, \"categoriaSugerida\": string|null, " +
            "\"estadoAparente\": string|null, \"numeroSerieDetectado\": string|null}. " +
            $"Si sugieres categoría, elige la más cercana de esta lista: {categoriasTexto}. " +
            "Para estadoAparente usa uno de: Nuevo, Bueno, Regular, Malo. " +
            "numeroSerieDetectado solo si es legible en la imagen (etiqueta o grabado); si no, usa null.";

        var payload = new
        {
            model = Modelo,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = "Analiza esta fotografía y sugiere los datos del bien." },
                        new { type = "image_url", image_url = new { url = dataUri } }
                    }
                }
            },
            temperature = 0.3,
            response_format = new { type = "json_object" }
        };

        var response = await _http.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        var contenidoJson = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "{}";

        using var resultado = JsonDocument.Parse(contenidoJson);
        var root = resultado.RootElement;

        string? Leer(string campo) => root.TryGetProperty(campo, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;

        return new AnalisisFotoBienDto(
            NombreSugerido: Leer("nombreSugerido") ?? "",
            DescripcionSugerida: Leer("descripcionSugerida") ?? "",
            CategoriaSugerida: Leer("categoriaSugerida"),
            EstadoAparente: Leer("estadoAparente"),
            NumeroSerieDetectado: Leer("numeroSerieDetectado"));
    }
}
