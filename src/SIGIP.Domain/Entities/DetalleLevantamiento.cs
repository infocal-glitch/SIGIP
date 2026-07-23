using SIGIP.Domain.Common;
using SIGIP.Domain.Enums;

namespace SIGIP.Domain.Entities;

/// <summary>Fila de checklist: un bien dentro de un levantamiento, con su hallazgo.</summary>
public class DetalleLevantamiento : AuditableEntity
{
    public Guid LevantamientoFisicoId { get; set; }
    public LevantamientoFisico? LevantamientoFisico { get; set; }

    public Guid BienId { get; set; }
    public Bien? Bien { get; set; }

    public EstadoHallazgo Estado { get; set; } = EstadoHallazgo.Pendiente;

    // Solo aplica si Estado == EncontradoEnOtraArea
    public Guid? AreaEncontradaId { get; set; }
    public Area? AreaEncontrada { get; set; }

    public string? Observaciones { get; set; }
    public DateTime? FechaRegistro { get; set; }
}
