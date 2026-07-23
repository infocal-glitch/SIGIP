using SIGIP.Domain.Enums;

namespace SIGIP.Application.Features.Prestamos.Dtos;

public class PrestamoDto
{
    public Guid Id { get; set; }
    public Guid BienId { get; set; }
    public Guid ResponsableId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string DocumentoRespaldoUrl { get; set; } = string.Empty;
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaDevolucionEsperada { get; set; }
    public DateTime? FechaDevolucionReal { get; set; }
    public EstadoPrestamo Estado { get; set; }
    public string? Observaciones { get; set; }
}

/// <summary>
/// El documento de respaldo (foto o PDF firmado) se sube antes vía
/// POST /api/archivos/documento-prestamo y su Url llega aquí ya resuelta,
/// igual que la fotografía de un Bien.
/// </summary>
public class PrestamoCreateDto
{
    public Guid BienId { get; set; }
    public Guid ResponsableId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string DocumentoRespaldoUrl { get; set; } = string.Empty;
    public DateTime FechaDevolucionEsperada { get; set; }
    public string? Observaciones { get; set; }
}

public class PrestamoDevolucionDto
{
    public Guid Id { get; set; }
    public string? Observaciones { get; set; }
}
