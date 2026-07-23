using SIGIP.Domain.Common;
using SIGIP.Domain.Enums;

namespace SIGIP.Domain.Entities;

/// <summary>
/// Cabecera de una jornada de levantamiento (auditoría física) sobre un Área.
/// Al iniciarse, se genera automáticamente un DetalleLevantamiento por cada
/// bien activo registrado en esa área (ver IniciarLevantamientoCommandHandler).
/// </summary>
public class LevantamientoFisico : AuditableEntity
{
    public Guid AreaId { get; set; }
    public Area? Area { get; set; }

    public string ResponsableAuditor { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaFinalizacion { get; set; }

    public EstadoLevantamiento Estado { get; set; } = EstadoLevantamiento.EnProceso;

    // Resumen calculado al finalizar (evita recalcular en cada consulta del historial)
    public int TotalBienes { get; set; }
    public int TotalEncontrados { get; set; }
    public int TotalNoEncontrados { get; set; }
    public int TotalDanados { get; set; }
    public int TotalEnOtraArea { get; set; }

    public ICollection<DetalleLevantamiento> Detalles { get; set; } = new List<DetalleLevantamiento>();
}
