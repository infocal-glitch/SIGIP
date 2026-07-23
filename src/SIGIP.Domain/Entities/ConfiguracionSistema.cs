using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

/// <summary>
/// Configuración global del sistema (fila única, tipo singleton). Distinta de
/// Institucion: esto define cómo se ve y se comporta SIGIP como aplicación
/// (nombre en el navegador, logo por defecto, paleta), independientemente de
/// cuántas instituciones administre.
/// </summary>
public class ConfiguracionSistema : AuditableEntity
{
    public string NombreSistema { get; set; } = "SIGIP";
    public string? LogoUrl { get; set; }
    public string ColorPrimario { get; set; } = "#0EA5E9";
    public string ColorSecundario { get; set; } = "#8B5CF6";
    public string ZonaHoraria { get; set; } = "America/La_Paz";
    public Guid? InstitucionPredeterminadaId { get; set; }
    public Institucion? InstitucionPredeterminada { get; set; }
}
