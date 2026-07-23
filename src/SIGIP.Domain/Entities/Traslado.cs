using SIGIP.Domain.Common;
using SIGIP.Domain.Enums;

namespace SIGIP.Domain.Entities;

/// <summary>
/// Cambio de área de un bien. Requiere aprobación de un responsable antes de
/// hacerse efectivo: el AreaId del Bien solo se actualiza cuando el traslado
/// pasa a estado Aprobado (ver AprobarTrasladoCommandHandler).
/// </summary>
public class Traslado : AuditableEntity
{
    public Guid BienId { get; set; }
    public Bien? Bien { get; set; }

    public Guid AreaOrigenId { get; set; }
    public Area? AreaOrigen { get; set; }

    public Guid AreaDestinoId { get; set; }
    public Area? AreaDestino { get; set; }

    public string? Motivo { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;

    public EstadoTraslado Estado { get; set; } = EstadoTraslado.PendienteAprobacion;
    public string? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? ComentarioAprobacion { get; set; }
}
