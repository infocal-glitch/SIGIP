using SIGIP.Domain.Common;
using SIGIP.Domain.Enums;

namespace SIGIP.Domain.Entities;

/// <summary>Baja definitiva de un bien. Requiere aprobación; al aprobarse, el Bien se marca inactivo.</summary>
public class Baja : AuditableEntity
{
    public Guid BienId { get; set; }
    public Bien? Bien { get; set; }

    public MotivoBaja Motivo { get; set; }
    public string? Justificacion { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;

    public EstadoBaja Estado { get; set; } = EstadoBaja.PendienteAprobacion;
    public string? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
}
