namespace SIGIP.Application.Features.Configuracion.Dtos;

public class ConfiguracionDto
{
    public string NombreSistema { get; set; } = "SIGIP";
    public string? LogoUrl { get; set; }
    public string ColorPrimario { get; set; } = "#0EA5E9";
    public string ColorSecundario { get; set; } = "#8B5CF6";
    public string ZonaHoraria { get; set; } = "America/La_Paz";
    public Guid? InstitucionPredeterminadaId { get; set; }
}
