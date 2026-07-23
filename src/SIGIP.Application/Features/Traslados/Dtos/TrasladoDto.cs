using SIGIP.Domain.Enums;

namespace SIGIP.Application.Features.Traslados.Dtos;

public class TrasladoDto
{
    public Guid Id { get; set; }
    public Guid BienId { get; set; }
    public Guid AreaOrigenId { get; set; }
    public Guid AreaDestinoId { get; set; }
    public string? Motivo { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;
    public EstadoTraslado Estado { get; set; }
    public string? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? ComentarioAprobacion { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class TrasladoCreateDto
{
    public Guid BienId { get; set; }
    public Guid AreaDestinoId { get; set; }
    public string? Motivo { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;
}

public class TrasladoAprobacionDto
{
    public Guid Id { get; set; }
    public bool Aprobar { get; set; } // true = aprobar, false = rechazar
    public string AprobadoPor { get; set; } = string.Empty;
    public string? Comentario { get; set; }
}
