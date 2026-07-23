using SIGIP.Domain.Enums;

namespace SIGIP.Application.Features.LevantamientosFisicos.Dtos;

public class LevantamientoDto
{
    public Guid Id { get; set; }
    public Guid AreaId { get; set; }
    public string ResponsableAuditor { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public EstadoLevantamiento Estado { get; set; }
    public int TotalBienes { get; set; }
    public int TotalEncontrados { get; set; }
    public int TotalNoEncontrados { get; set; }
    public int TotalDanados { get; set; }
    public int TotalEnOtraArea { get; set; }
}

public class IniciarLevantamientoDto
{
    public Guid AreaId { get; set; }
    public string ResponsableAuditor { get; set; } = string.Empty;
}

public class DetalleLevantamientoDto
{
    public Guid Id { get; set; }
    public Guid LevantamientoFisicoId { get; set; }
    public Guid BienId { get; set; }
    public string BienCodigo { get; set; } = string.Empty;
    public string BienNombre { get; set; } = string.Empty;
    public EstadoHallazgo Estado { get; set; }
    public Guid? AreaEncontradaId { get; set; }
    public string? Observaciones { get; set; }
}

public class RegistrarHallazgoDto
{
    public Guid DetalleId { get; set; }
    public EstadoHallazgo Estado { get; set; }
    public Guid? AreaEncontradaId { get; set; }
    public string? Observaciones { get; set; }
}
