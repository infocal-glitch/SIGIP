using SIGIP.Domain.Common;
using SIGIP.Domain.Enums;

namespace SIGIP.Domain.Entities;

/// <summary>Préstamo temporal de un bien a un responsable, con motivo y documento de respaldo obligatorios.</summary>
public class Prestamo : AuditableEntity
{
    public Guid BienId { get; set; }
    public Bien? Bien { get; set; }

    public Guid ResponsableId { get; set; }
    public Responsable? Responsable { get; set; }

    public string Motivo { get; set; } = string.Empty;
    public string DocumentoRespaldoUrl { get; set; } = string.Empty; // foto o PDF firmado

    public DateTime FechaPrestamo { get; set; } = DateTime.UtcNow;
    public DateTime FechaDevolucionEsperada { get; set; }
    public DateTime? FechaDevolucionReal { get; set; }

    public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Activo;
    public string? Observaciones { get; set; }
}
